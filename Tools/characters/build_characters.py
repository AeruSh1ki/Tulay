"""Build original, low-poly TULAY characters with Blender's Python (bpy).
Run with the output directory as the first argument.
"""
import bpy, math, os, sys
from mathutils import Vector, Quaternion
from PIL import Image, ImageFilter
import numpy as np

OUT = os.path.abspath(sys.argv[1] if len(sys.argv) > 1 else "CharacterModels")
os.makedirs(OUT, exist_ok=True)
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
scene = bpy.context.scene
bpy.context.preferences.filepaths.save_version=0
scene.render.engine = "CYCLES"
scene.cycles.samples = 12
scene.cycles.use_denoising = True
scene.render.resolution_x = 1600
scene.render.resolution_y = 1600
scene.render.resolution_percentage = 100
scene.world.color = (0.27, 0.27, 0.27)
scene.view_settings.view_transform = "AgX"

def rgb(h):
    a = [int(h[i:i+2],16)/255 for i in (0,2,4)]
    return tuple(v/12.92 if v < .04045 else ((v+.055)/1.055)**2.4 for v in a)
materials = {}
texture_dir=os.path.join(OUT,"Textures")
os.makedirs(texture_dir,exist_ok=True)
atlas=Image.open(os.path.join(os.path.dirname(__file__),"face-atlas.png")).convert("RGB")
face_names=["Mark","Lolo_Santor","Lola_Puring","Bebe","Netnet","Sho","Padang","Johann",
            "Ivan","Cynna","Daniel","David","Danica","Atan","Nine"]
for i,name in enumerate(face_names):
    x,y=i%4,i//4
    atlas.crop((round(x*atlas.width/4),round(y*atlas.height/4),
                round((x+1)*atlas.width/4),round((y+1)*atlas.height/4))).save(
                    os.path.join(texture_dir,"Face_"+name+".png"))

def color_texture(h):
    path=os.path.join(texture_dir,"Color_"+h+".png")
    if os.path.exists(path) and h not in {c[6] for c in CAST}: return path
    rng=np.random.default_rng(int(h,16))
    noise=rng.normal(0,1,(256,256))
    broad=np.asarray(Image.fromarray(np.uint8(rng.integers(0,256,(32,32))))
                     .resize((256,256),Image.Resampling.BICUBIC)
                     .filter(ImageFilter.GaussianBlur(3)),dtype=float)/255-.5
    yy,xx=np.indices((256,256))
    variation=1+noise*.025+broad*.22+np.sin(xx*math.pi/2)*np.sin(yy*math.pi/2)*.018
    if h in {c[6] for c in CAST}:
        strands=np.sin(xx*1.8+np.sin(yy*.025)*2.5)
        variation=1+noise*.025+broad*.18+strands*.12
    base=np.array([int(h[i:i+2],16) for i in (0,2,4)])
    pixels=np.clip(variation[:,:,None]*base,0,255).astype("uint8")
    Image.fromarray(pixels).save(path)
    return path

def mat(h):
    if h not in materials:
        face=h.startswith("Face_")
        m=bpy.data.materials.new(h if face else "Color_"+h)
        m.diffuse_color=(*rgb("a66e49" if face else h),1)
        m.use_nodes=True
        path=os.path.join(texture_dir,h+".png") if face else color_texture(h)
        image=bpy.data.images.load(path,check_existing=True);image.pack()
        node=m.node_tree.nodes.new("ShaderNodeTexImage");node.image=image
        m.node_tree.links.new(node.outputs["Color"],m.node_tree.nodes.get("Principled BSDF").inputs["Base Color"])
        m.node_tree.nodes.get("Principled BSDF").inputs["Roughness"].default_value=.83
        materials[h]=m
    return materials[h]

# name, height, build, skin, shirt, bottom, hair, clothing, hair style, footwear
CAST=[
 ("Mark",1.75,.96,"a66e49","385a60","344653","241e1b","tee","tousled","shoes"),
 ("Lolo_Santor",1.65,.89,"9b6848","b5a78b","554639","77716a","collar","short","sandals"),
 ("Lola_Puring",1.50,1.12,"a57150","b09b80","b09b80","817a70","dress","bun","sandals"),
 ("Bebe",1.58,1.00,"a97050","939398","363d50","29221e","blouse","bob","flats"),
 ("Netnet",1.57,.98,"a9714d","915847","424343","28211d","blouse","pony","sandals"),
 ("Sho",1.70,1.04,"a36c48","626445","544536","27211d","polo","short","sandals"),
 ("Padang",1.68,.96,"99603f","536075","3b3c3e","241e1b","tee","short","sandals"),
 ("Johann",1.62,.92,"a96d46","754447","393b3b","28201b","tee","short","sandals"),
 ("Ivan",1.47,1.08,"ad7550","a78642","515c3f","29231c","stripe","tousled","sandals"),
 ("Cynna",1.16,.95,"ac7250","8e748c","8e748c","29211d","dress","pigtails","sandals"),
 ("Daniel",1.46,.93,"a8714d","53677a","65513f","2b221e","tee","swept","sandals"),
 ("David",1.36,1.04,"a76b45","995744","424347","28201b","tee","short","sandals"),
 ("Danica",1.16,.95,"af7753","69856d","675844","29211d","tee","bob","sandals"),
 ("Atan",1.73,.96,"a66c46","a17b3c","41494b","28211b","tee","short","sandals"),
 ("Nine",1.72,.93,"a76e4d","784448","555459","29211e","tee","swept","shoes"),
]

def collection(name):
    c=bpy.data.collections.new(name); scene.collection.children.link(c); return c

def build(spec):
    name,height,build,skin,shirt,pants,hair,style,cut,shoe=spec
    scale=height/1.75
    child=height<1.5
    coll=collection(name)
    def place(obj):
        for c in list(obj.users_collection): c.objects.unlink(obj)
        coll.objects.link(obj)
    def point(p): return Vector(p)*scale
    parts=[]
    weights={}
    arm_weights={}
    def mesh(label,verts,faces,col,bone):
        if bone=="Head":
            # Modest facial variation, applied consistently to every head feature.
            index=[c[0] for c in CAST].index(name)
            width=1+((index*7)%9-4)*.018
            height=1+((index*3)%7-3)*.012
            verts=[(v[0]*width,v[1],1.60+(v[2]-1.60)*height) for v in verts]
        data=bpy.data.meshes.new(name+"_"+label)
        data.from_pydata([point(v) for v in verts],[],faces); data.update()
        obj=bpy.data.objects.new(label,data); coll.objects.link(obj)
        obj.data.materials.append(mat(col)); parts.append((obj,bone))
        uv=data.uv_layers.new(name="UVMap")
        if label=="Head": obj.data.materials.append(mat(skin))
        for poly in data.polygons:
            poly.use_smooth=label not in ("Collar","Woven stripe")
            if label=="Head" and poly.center.y > -.012*scale:
                poly.material_index=1
            normal=poly.normal
            for loop in poly.loop_indices:
                v=verts[data.loops[loop].vertex_index]
                if col.startswith("Face_"):
                    u=.5+v[0]/.25
                    t=(v[2]-1.48)/.24
                    uv.data[loop].uv=(max(.01,min(.99,u)),max(.01,min(.99,t)))
                else:
                    x,y,z=v
                    if abs(normal.z)>max(abs(normal.x),abs(normal.y)): u,t=x,y
                    elif abs(normal.x)>abs(normal.y): u,t=y,z
                    else: u,t=x,z
                    uv.data[loop].uv=(u*3,t*3)
        return obj
    def oval(label,center,radii,col,bone,seg=10,rings=6):
        verts=[]; faces=[]
        for j in range(rings+1):
            t=math.pi*(.001+(1-.002)*j/rings)
            for i in range(seg):
                a=2*math.pi*i/seg
                verts.append((center[0]+radii[0]*math.sin(t)*math.cos(a),
                              center[1]+radii[1]*math.sin(t)*math.sin(a),
                              center[2]+radii[2]*math.cos(t)))
        for j in range(rings):
            for i in range(seg):
                a=j*seg+i; b=j*seg+(i+1)%seg
                faces.append((a,a+seg,b+seg,b))
        return mesh(label,verts,faces,col,bone)
    def loft(label,levels,col,bone,n=10):
        # Each level is (z, x radius, y radius, x center, y center).
        verts=[]; faces=[]
        for z,rx,ry,x,y in levels:
            for i in range(n):
                a=2*math.pi*i/n
                verts.append((x+rx*math.cos(a),y+ry*math.sin(a),z))
        for j in range(len(levels)-1):
            for i in range(n):
                a=j*n+i; b=j*n+(i+1)%n
                faces.append((a,b,b+n,a+n))
        faces.extend([tuple(reversed(range(n))),tuple((len(levels)-1)*n+i for i in range(n))])
        return mesh(label,verts,faces,col,bone)
    def limb(label,a,b,ra,rb,col,bone,n=8):
        a,b=Vector(a),Vector(b); axis=(b-a).normalized()
        u=axis.cross(Vector((0,1,0))).normalized()
        v=axis.cross(u).normalized()
        verts=[]; faces=[]
        for t,r in ((0,ra),(.45,ra*.55+rb*.45),(1,rb)):
            c=a.lerp(b,t)
            for i in range(n):
                angle=2*math.pi*i/n
                verts.append(c+u*math.cos(angle)*r+v*math.sin(angle)*r*.88)
        for j in range(2):
            for i in range(n):
                k=j*n+i; l=j*n+(i+1)%n
                faces.append((k,l,l+n,k+n))
        faces.extend([tuple(reversed(range(n))),tuple(2*n+i for i in range(n))])
        return mesh(label,verts,faces,col,bone)

    w=build
    headscale=1.14 if child else 1
    # A segmented silhouette keeps clothes readable at low resolution.
    loft("Shirt",[(.91,.18*w,.12,0,0),(1.04,.167*w,.111,0,0),(1.16,.165*w,.105,0,0),
                 (1.29,.19*w,.114,0,0),(1.36,.208*w,.114,0,0),
                 (1.405,.168*w,.096,0,0),(1.42,.095*w,.080,0,0)],shirt,"Chest",16)
    if style=="dress":
        loft("Skirt",[(.48,.29*w,.21,0,0),(.72,.235*w,.16,0,0),
                      (.98,.18*w,.12,0,0)],shirt,"Hips",12)
    if style=="blouse" and name=="Bebe":
        loft("Skirt",[(.48,.24*w,.17,0,0),(.75,.20*w,.14,0,0),
                      (.94,.17*w,.11,0,0)],pants,"Hips",12)
    if style in ("collar","polo","blouse"):
        for side in (-1,1):
            mesh("Collar",[(side*.025,-.10,1.43),(side*.13,-.09,1.40),
                          (side*.065,-.124,1.32)],[(0,1,2)],"c2b39c" if style=="collar" else shirt,"Chest")
        for z in (1.12,1.21,1.30):
            oval("Button",(0,-.114,z),(.012,.009,.012),"b9aa90","Chest",6,3)
    if style=="stripe":
        for z,rx,ry in ((1.09,.169,.112),(1.21,.185,.113),(1.30,.207,.12)):
            loft("Woven stripe",[(z,rx*w,ry,0,0),(z+.022,rx*w,ry,0,0)],"b8a476","Chest")
    if name=="Lola_Puring":
        # Small floral motifs on the front of the house dress.
        for x,z,y in [(-.10,1.27,-.107),(.08,1.18,-.108),(-.11,1.04,-.10),
                       (.14,.81,-.143),(-.14,.68,-.17),(.03,.59,-.195),(.06,.87,-.15)]:
            for k in range(4):
                a=k*math.pi/2
                oval("Floral print",(x+.017*math.cos(a),y-.004,z+.017*math.sin(a)),
                     (.012,.004,.012),"866574","Chest" if z>.95 else "Hips",6,3)
    limb("Neck",(0,0,1.39),(0,0,1.50),.07,.065,skin,"Neck")
    h=headscale
    face="Face_"+name
    loft("Head",[(1.48,.056*h,.068*h,0,-.012),(1.505,.080*h,.081*h,0,-.012),
                 (1.545,.090*h,.088*h,0,-.006),(1.59,.100*h,.094*h,0,0),
                 (1.63,.098*h,.091*h,0,0),(1.68,.094*h,.088*h,0,0),
                 (1.72,.064*h,.065*h,0,0)],face,"Head",20)
    for side in (-1,1):
        oval("Ear",(side*.10*h,0,1.585),(.022*h,.032*h,.040*h),skin,"Head",8,5)
    mesh("Nose",[(-.020,-.089,1.616),(.020,-.089,1.616),(0,-.127,1.573),
                 (-.023,-.094,1.568),(.023,-.094,1.568)],
         [(0,1,2),(0,2,3),(1,4,2),(3,2,4)],face,"Head")
    # Hair cap has a lower back edge and a raised forehead.
    verts=[]; faces=[]; n=12
    for j in range(4):
        for i in range(n):
            a=2*math.pi*i/n
            front=max(0,-math.sin(a))
            z=[1.535+.132*front+.05*abs(math.cos(a)),1.688,1.729,1.743][j]
            rx=[.104*h,.105*h,.072*h,.012*h][j]
            ry=[.098*h,.098*h,.071*h,.012*h][j]
            verts.append((rx*math.cos(a),ry*math.sin(a),z))
    for j in range(3):
        for i in range(n):
            a=j*n+i;b=j*n+(i+1)%n
            faces.append((a,b,b+n,a+n))
    mesh("Hair cap",verts,faces,hair,"Head")
    if cut in ("tousled","swept","bob"):
        for i in range(4):
            x=(-.070+i*.043)*h
            oval("Hair lock",(x,-.068*h,1.672+(i%2)*.014),(.032*h,.035*h,.044*h),
                 hair,"Head",6,4)
    if cut=="bob":
        oval("Back hair",(0,.062,1.60),(.105,.059,.129),hair,"Head")
        for side in (-1,1):
            oval("Side hair",(side*.092,.012,1.59),(.028,.065,.104),hair,"Head",8,5)
    if cut in ("bun","pony","pigtails"):
        if cut=="pigtails":
            for side in (-1,1):
                oval("Pigtail",(side*.105,.045,1.56),(.041,.043,.09),hair,"Head")
        elif cut=="bun":
            oval("Hair bun",(0,.103,1.60),(.065,.063,.066),hair,"Head")
        else:
            oval("Ponytail",(0,.11,1.54),(.049,.054,.13),hair,"Head")
    skirt=style=="dress" or name=="Bebe"
    shorts=not skirt and shoe=="sandals" and name not in ("Lolo_Santor","Sho","Atan","Nine")
    if not skirt:
        # Continuous trouser surface from each ankle through the crotch to the waist.
        for side,suffix in ((-1,"R"),(1,"L")):
            verts=[]; faces=[]; n=16
            levels=([( .55,.101,.075,.075),(.60,.100,.077,.080),
                     (.70,.096,.082,.090),(.80,.094,.085,.102)]
                    if shorts else
                    [(.105,.105,.040,.042),(.23,.105,.049,.052),(.40,.104,.060,.064),
                     (.48,.103,.064,.068),(.62,.100,.073,.080),(.78,.094,.083,.095)])
            for z,c,rx,ry in levels:
                for i in range(n):
                    a=2*math.pi*i/n
                    verts.append((side*(c+rx*math.cos(a))*w,ry*math.sin(a),z))
            for i in range(n):
                a=2*math.pi*i/n; outer=max(0,math.cos(a))
                verts.append((side*outer*.177*w,.109*math.sin(a),.825+.065*(math.cos(a)+1)/2))
            for i in range(n):
                a=2*math.pi*i/n
                verts.append((side*max(0,math.cos(a))*.170*w,.106*math.sin(a),.947))
            for j in range(len(levels)+1):
                for i in range(n):
                    a=j*n+i;b=j*n+(i+1)%n
                    if j==len(levels) and math.cos(2*math.pi*(i+.5)/n)<0: continue
                    f=(a,b,b+n,a+n)
                    faces.append(f if side==1 else tuple(reversed(f)))
            obj=mesh("Tailored trousers",verts,faces,pants,"Hips")
            weights[obj.name]=[(v[2],suffix) for v in verts]
    for side,suffix in ((-1,"R"),(1,"L")):
        if skirt or shorts:
            start=.84 if skirt else .56
            verts=[]; faces=[]; n=12
            for z,rx,ry in [(.105,.036,.039),(.23,.046,.049),(.38,.054,.056),
                            (.46,.056,.058),(start,.068,.072)]:
                for i in range(n):
                    a=2*math.pi*i/n
                    verts.append((side*.103+rx*math.cos(a),ry*math.sin(a),z))
            for j in range(4):
                for i in range(n):
                    a=j*n+i;b=j*n+(i+1)%n;faces.append((a,b,b+n,a+n))
            obj=mesh("Bare leg",verts,faces,skin,"Shin_"+suffix)
            weights[obj.name]=[(v[2],suffix) for v in verts]
        loft("Foot",[(.025,.054,.115,side*.105,-.063),
                     (.055,.060,.130,side*.105,-.062),
                     (.085,.052,.105,side*.105,-.046),
                     (.108,.036,.043,side*.105,0)],
             skin if shoe=="sandals" else "3d3734","Foot_"+suffix,12)
        if shoe=="sandals":
            oval("Sandal sole",(side*.105,-.062,.028),(.068,.139,.023),"514235","Foot_"+suffix)
            limb("Sandal strap",(side*.105-.057,-.091,.088),(side*.105+.057,-.091,.088),
                 .013,.013,"655442","Foot_"+suffix,6)
        shoulder=(side*.195*w,0,1.36)
        elbow=(side*.295*w,0,1.12)
        wrist=(side*.37*w,-.012,.91)
        sleeve=Vector(shoulder).lerp(Vector(elbow),.56)
        sleeve_start=(side*.17*w,0,1.365)
        limb("Sleeve",sleeve_start,sleeve,.075*w,.070*w,shirt,"UpperArm_"+suffix,12)
        # A continuous arm surface bends at the elbow without overlapping joint caps.
        verts=[]; faces=[]; influence=[]; n=12
        a,b,c=Vector(sleeve),Vector(elbow),Vector(wrist)
        axis=(c-a).normalized()
        u=axis.cross(Vector((0,1,0))).normalized(); v=axis.cross(u).normalized()
        for t,r in ((0,.063),(.45,.059),(.82,.049),(1,.048),(1.22,.050),(1.65,.041),(2,.033)):
            center=a.lerp(b,t) if t<=1 else b.lerp(c,t-1)
            for i in range(n):
                q=2*math.pi*i/n
                verts.append(center+u*math.cos(q)*r+v*math.sin(q)*r*.90)
                influence.append((max(0,min(1,(t-.80)/.42)),suffix))
        for j in range(6):
            for i in range(n):
                k=j*n+i;l=j*n+(i+1)%n;faces.append((k,l,l+n,k+n))
        obj=mesh("Continuous arm",verts,faces,skin,"UpperArm_"+suffix)
        arm_weights[obj.name]=influence
        oval("Hand",(side*.379*w,-.012,.866),(.041,.031,.073),skin,"Hand_"+suffix,8,5)
        for f in range(4):
            x=side*(.352*w+f*.017)
            limb("Finger",(x,-.015,.853),(x,-.018,.802+(f==3)*.015),
                 .010,.0075,skin,"Hand_"+suffix,5)
        limb("Thumb",(side*.345*w,-.024,.881),(side*.326*w,-.031,.841),
             .014,.010,skin,"Hand_"+suffix,6)
        if name=="Mark" and side==-1:
            limb("Extra finger beside thumb",(-.335*w,-.002,.873),(-.314*w,-.008,.837),
                 .011,.008,skin,"Hand_"+suffix,6)

    arm=bpy.data.armatures.new(name+"_Skeleton")
    rig=bpy.data.objects.new(name+"_Rig",arm); coll.objects.link(rig)
    bpy.ops.object.select_all(action="DESELECT")
    rig.select_set(True); bpy.context.view_layer.objects.active=rig
    bpy.ops.object.mode_set(mode="EDIT")
    bones=[("Hips",(0,0,.82),(0,0,1.02),None),
           ("Spine",(0,0,1.02),(0,0,1.19),"Hips"),
           ("Chest",(0,0,1.19),(0,0,1.41),"Spine"),
           ("Neck",(0,0,1.41),(0,0,1.50),"Chest"),
           ("Head",(0,0,1.50),(0,0,1.74),"Neck")]
    for side,s in ((-1,"R"),(1,"L")):
        bones.extend([("Thigh_"+s,(side*.094,0,.85),(side*.103,-.005,.46),"Hips"),
         ("Shin_"+s,(side*.103,-.005,.46),(side*.105,0,.105),"Thigh_"+s),
         ("Foot_"+s,(side*.105,0,.105),(side*.105,-.17,.055),"Shin_"+s),
         ("UpperArm_"+s,(side*.195*w,0,1.36),(side*.295*w,0,1.12),"Chest"),
         ("Forearm_"+s,(side*.295*w,0,1.12),(side*.37*w,-.012,.91),"UpperArm_"+s),
         ("Hand_"+s,(side*.37*w,-.012,.91),(side*.38*w,-.015,.80),"Forearm_"+s)])
    for bn,head,tail,parent in bones:
        b=arm.edit_bones.new(bn);b.head=point(head);b.tail=point(tail)
        if parent: b.parent=arm.edit_bones[parent]
    bpy.ops.object.mode_set(mode="OBJECT")
    for obj,bone in parts:
        obj.parent=rig
        if obj.name in arm_weights:
            suffix=arm_weights[obj.name][0][1]
            upper=obj.vertex_groups.new(name="UpperArm_"+suffix)
            lower=obj.vertex_groups.new(name="Forearm_"+suffix)
            for i,(t,_) in enumerate(arm_weights[obj.name]):
                if t<1: upper.add([i],1-t,"REPLACE")
                if t>0: lower.add([i],t,"REPLACE")
        elif obj.name in weights:
            groups={n:obj.vertex_groups.new(name=n) for n in ("Hips","Thigh_R","Thigh_L","Shin_R","Shin_L")}
            for i,(z,suffix) in enumerate(weights[obj.name]):
                hip=max(0,min(1,(z-.78)/.13))
                shin=max(0,min(1,(.50-z)/.08))
                for n,value in (("Hips",hip),("Thigh_"+suffix,(1-hip)*(1-shin)),
                                ("Shin_"+suffix,(1-hip)*shin)):
                    if value>0: groups[n].add([i],value,"REPLACE")
        else:
            group=obj.vertex_groups.new(name=bone)
            group.add(list(range(len(obj.data.vertices))),1,"REPLACE")
        mod=obj.modifiers.new("Skeleton","ARMATURE");mod.object=rig
    # One skinned mesh per character keeps renderer counts low in Unity.
    bpy.ops.object.select_all(action="DESELECT")
    for obj,bone in parts: obj.select_set(True)
    bpy.context.view_layer.objects.active=parts[0][0]
    bpy.ops.object.join()
    body=bpy.context.object
    body.name=name+"_Body"
    # Two small reusable actions, stored as NLA strips for FBX export.
    rig.animation_data_create()
    for action_name in ("Idle","Walk"):
        act=bpy.data.actions.new(name+"_"+action_name)
        rig.animation_data.action=act
        for frame in range(1,50,4):
            phase=(frame-1)/48*2*math.pi
            for bn in ("Chest","Head","Thigh_R","Thigh_L","Shin_R","Shin_L","UpperArm_R","UpperArm_L"):
                pb=rig.pose.bones[bn]; angle=0
                if action_name=="Idle":
                    if bn=="Chest": angle=.018*math.sin(phase)
                    if bn=="Head": angle=.025*math.sin(phase)
                else:
                    if bn.startswith("Thigh"): angle=.46*math.sin(phase)*(1 if bn.endswith("R") else -1)
                    if bn.startswith("Shin"): angle=-.22*max(0,math.sin(phase)*(1 if bn.endswith("R") else -1))
                    if bn.startswith("UpperArm"): angle=-.32*math.sin(phase)*(1 if bn.endswith("R") else -1)
                axis=arm.bones[bn].matrix_local.to_3x3().inverted()@Vector((1,0,0))
                pb.rotation_mode="QUATERNION";pb.rotation_quaternion=Quaternion(axis,angle)
                pb.keyframe_insert(data_path="rotation_quaternion",frame=frame,group=bn)
        rig.animation_data.action=None
        track=rig.animation_data.nla_tracks.new();track.name=action_name
        track.strips.new(action_name,1,act)
        track.mute=False
    scene.frame_set(1)
    # Export only this character at the origin, in its rest pose.
    bpy.ops.object.select_all(action="DESELECT")
    for obj in coll.objects: obj.select_set(True)
    bpy.context.view_layer.objects.active=rig
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,name+".fbx"),use_selection=True,
        object_types={"ARMATURE","MESH"},add_leaf_bones=False,apply_unit_scale=True,
        bake_anim=True,bake_anim_use_all_actions=False,bake_anim_use_nla_strips=True,
        bake_anim_simplify_factor=1.0,axis_forward="-Z",axis_up="Y")
    for track in rig.animation_data.nla_tracks: track.mute=True
    return coll,rig

characters=[]
for spec in CAST:
    print("BUILD",spec[0],flush=True)
    characters.append(build(spec))

# Arrange the source scene for viewing after individual exports.
for i,(coll,rig) in enumerate(characters):
    row,col=divmod(i,5)
    rig.location=((col-2)*1.12,0,(2-row)*2.05)

def area(name,loc,power,size,target):
    data=bpy.data.lights.new(name,"AREA");data.energy=power;data.shape="DISK";data.size=size
    obj=bpy.data.objects.new(name,data);scene.collection.objects.link(obj);obj.location=loc
    obj.rotation_euler=(Vector(target)-obj.location).to_track_quat("-Z","Y").to_euler()
area("Key",(0,-5,8),1500,7,(0,0,0))
area("Fill",(-5,1,5),900,5,(0,0,0))
camdata=bpy.data.cameras.new("Preview");cam=bpy.data.objects.new("Preview",camdata)
scene.collection.objects.link(cam);scene.camera=cam
cam.location=(0,-16,3)
cam.rotation_euler=(Vector((0,0,2.9))-cam.location).to_track_quat("-Z","Y").to_euler()
camdata.type="ORTHO";camdata.ortho_scale=7.3
scene.render.image_settings.file_format="PNG"
scene.render.filepath=os.path.join(OUT,"Lineup.png")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,"TULAY-Characters.blend"))
bpy.ops.render.render(write_still=True)
