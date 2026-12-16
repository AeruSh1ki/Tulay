"""Render the original TULAY Chapter 1 cues. Run offline with Python 3.

Dependencies: numpy, scipy, soundfile, pyloudnorm. Unity uses the rendered
files directly. Pass individual cue names to rebuild only selected tracks.
"""
import argparse
from pathlib import Path

import numpy as np
import pyloudnorm as loudness
import soundfile as sf
from scipy import signal

SR = 32000
TAU = 2 * np.pi
OUTPUT = Path(__file__).resolve().parents[2] / "Assets/Resources/Score"
rng = np.random.default_rng(0)


def seconds(duration):
    return np.arange(round(SR * duration)) / SR


def hz(note):
    return 440 * 2 ** ((note - 69) / 12)


def rise(t, duration):
    return np.sin(np.clip(t / duration, 0, 1) * np.pi / 2) ** 2


def envelope(t, attack, release):
    return rise(t, attack) * rise(t[-1] - t, release)


def tone(f):
    return np.sin((TAU / SR) * np.cumsum(f))


def band(t, lo, hi):
    sos = signal.butter(2, [lo, hi], btype="bandpass", fs=SR, output="sos")
    x = signal.sosfilt(sos, rng.normal(size=len(t)))
    return x / max(.0001, x.std())


class Session:
    def __init__(self, duration, loop=False):
        self.loop = loop
        self.mix = np.zeros((round(duration * SR), 2))

    def add(self, at, x, level, pan=0):
        pos = round(at * SR)
        angle = (pan + 1) * np.pi / 4
        stereo = np.outer(x * level, [np.cos(angle), np.sin(angle)])
        if self.loop:
            pos %= len(self.mix)
        count = min(len(x), len(self.mix) - pos)
        self.mix[pos:pos + count] += stereo[:count]
        if self.loop and count < len(stereo):
            self.mix[:len(stereo) - count] += stereo[count:]

    def pluck(self, at, note, level=1, pan=0, decay=1, reverse=False):
        # A fingered string with a slightly sharp attack and a wooden body.
        t = seconds(4.8 * decay)
        freq = hz(note)
        p = TAU * freq * (t + .00048 * (1 - np.exp(-t * 34)))
        y = np.zeros_like(t)
        pick = rng.uniform(.14, .28)
        for k in range(1, 13):
            amp = np.sin(k * np.pi * pick) / (k ** 1.32)
            bounce = 1 + .18 * np.sin(TAU * t * (.69 + k * .03) + k)
            y += amp * np.sin(p * k * (1 + k * k * .000047)) * bounce * np.exp(
                -t * (.91 + k ** 1.46 * .19) / decay)
        y += (.032 * band(t, 750, 3900) + .065 * band(t, 158, 326)) * np.exp(-t * 39)
        y *= envelope(t, .005, .28)
        self.add(at, y[::-1] if reverse else y, level, pan)

    def bell(self, at, note, level=1, pan=0, tail=5):
        # Beating pairs of inharmonic partials give the bell a bronze edge.
        t = seconds(tail)
        y = np.zeros_like(t)
        for ratio, strength in ((.5, .38), (1, .82), (1.201, .22), (2.01, .34),
                                (2.743, .18), (3.86, .11), (5.27, .05)):
            p = TAU * hz(note) * ratio * t
            y += (np.sin(p) + .56 * np.sin(p * 1.0027)) * strength * np.exp(
                -t * (3.1 + ratio ** 1.64) / tail)
        y += .14 * band(t, 600, 3000) * np.exp(-t * 55)
        self.add(at, y * envelope(t, .009, .28), level, pan)

    def strings(self, at, note, duration, level, pan=0, slide=0, attack=1.6, voice=False):
        t = seconds(duration)
        u = t / duration
        y = np.zeros_like(t)
        f = hz(note + slide * rise(t, duration))
        for detune in (-.0034, .0026, .0001):
            phase = rng.uniform(0, TAU)
            flutter = .002 * np.sin(TAU * t * rng.uniform(4.3, 5.8) + phase)
            vibrato = .0029 * np.sin(t * 2.12 + phase)
            p = (TAU / SR) * np.cumsum(f * (1 + detune + flutter + vibrato)) + phase
            bow = .82 + .17 * np.sin(t * 1.7 + phase)
            for k in range(1, 10):
                if voice:
                    # Distant wordless vowels, no voice samples.
                    formant = hz(note) * k
                    color = .09 / k + .55 * np.exp(-((formant - 460) / 165) ** 2)
                    color += .19 * np.exp(-((formant - 1150) / 253) ** 2)
                else:
                    color = k ** -1.47
                y += color * bow * np.sin(k * p + k * .113)
        y += .062 * band(t, 570, 2900)
        shape = envelope(t, min(attack, duration * .45), duration * .4)
        self.add(at, y * shape * (.78 + .22 * np.sin(np.pi * u)), level, pan)

    def swell(self, at, duration, level, lo, hi, pan=0):
        t = seconds(duration)
        shape = np.sin(t * np.pi / duration) ** 2
        self.add(at, band(t, lo, hi) * shape, level, pan)

    def pulse(self, at, strength):
        for delay, level, root in [(0, .94, 54), (.193, .53, 73)]:
            t = seconds(.44)
            f = root + 87 * np.exp(-t * 26)
            y = tone(f) + .52 * tone(f * 2.01) + .22 * band(t, 83, 224)
            self.add(at + delay, y * rise(t, .009) * np.exp(-t * 15), strength * level)

    def room(self, tail, wet):
        # Wrap reverb back into the first bar so the loops have no dry seam.
        t = seconds(tail)
        mid = np.mean(self.mix, axis=1)
        for side in range(2):
            ir = band(t, 147, 4510) * np.exp(-6.8 * t / tail) * rise(t, .038)
            ir[:round(.016 * SR)] = 0
            ir /= np.linalg.norm(ir)
            for delay in (.029, .052, .074, .118, .166):
                ir[round(SR * (delay + rng.uniform(0, .012)))] += .27
            echo = signal.oaconvolve(mid, ir) * wet
            self.mix[:, side] += echo[:len(mid)]
            if self.loop:
                self.mix[:len(echo) - len(mid), side] += echo[len(mid):]

    def save(self, name, target, limit, room, wet):
        self.room(room, wet)
        x = self.mix
        # Remove infrasonic energy. Prime the filter with the last bar of a loop.
        sos = signal.butter(2, 36, btype="highpass", fs=SR, output="sos")
        if self.loop:
            x = np.concatenate((x[-SR:], x))
        x = signal.sosfilt(sos, x, axis=0)
        if self.loop:
            x = x[SR:]
        else:
            x *= envelope(seconds(len(x) / SR), .005, min(.22, len(x) / SR * .16))[:, None]
        meter = loudness.Meter(SR)
        x *= 10 ** ((target - meter.integrated_loudness(x)) / 20)
        x = limit * np.tanh(x / limit)
        path = OUTPUT / (name + (".ogg" if self.loop else ".wav"))
        if self.loop:
            # Bounded writes also work with the Windows libsndfile encoder.
            with sf.SoundFile(path, "w", SR, 2, subtype="VORBIS", compression_level=.22) as stream:
                for i in range(0, len(x), 4096):
                    stream.write(x[i:i + 4096])
        else:
            sf.write(path, x, SR, subtype="PCM_16")
        y, rate = sf.read(path)
        print(f"{name:14} {len(y)/rate:6.2f} s  {meter.integrated_loudness(y):5.1f} LUFS"
              f"   peak {np.max(np.abs(y)):.3f}   {path.stat().st_size//1024} KiB", flush=True)


def title():
    s = Session(40, loop=True)
    # A F E D recurs throughout the chapter, with the last note withheld.
    for at, root, fifth, color in [(0, 38, 45, 53), (10, 34, 41, 52),
                                    (20, 31, 38, 46), (30, 33, 40, 49)]:
        s.strings(at - 2, root, 13, .154, -.08)
        s.strings(at - 1, fifth, 12, .086, .37)
        s.strings(at, color, 9.6, .087, -.48, voice=True)
        s.swell(at, 8, .023, 305, 770, .13)
    for at, key, level in [(.67, 69, .37), (2.54, 65, .25), (3.83, 64, .28), (7.43, 62, .21),
                           (11.7, 57, .28), (13.6, 65, .22), (14.91, 64, .26), (17.39, 69, .21),
                           (21.5, 72, .23), (22.76, 70, .26), (24, 69, .32), (27, 65, .21),
                           (31, 69, .32), (32.87, 65, .24), (34.11, 64, .32), (36.61, 61, .16)]:
        s.bell(at, key, level * .64, -.22, 5.1)
        s.pluck(at + .033, key - 12, level, .17, 1.6)
    s.pluck(15.4, 62, .21, .83, .95, True)
    s.save("Tulay", -22.5, .49, 5.6, .39)


def homecoming():
    # Short answering phrases over twelve bars at 64 bpm.
    s = Session(45, loop=True)
    beat = 60 / 64
    chords = [(38, 45, 53, 57), (34, 41, 50, 57), (41, 48, 53, 57), (36, 43, 52, 55),
              (38, 45, 53, 57), (34, 41, 50, 53), (31, 43, 50, 58), (33, 45, 52, 55),
              (34, 41, 50, 57), (41, 48, 53, 57), (36, 43, 52, 55), (33, 45, 52, 57)]
    for bar, chord in enumerate(chords):
        start = bar * beat * 4
        s.strings(start - .67, chord[0] + 12, 5, .068, .16)
        s.strings(start - .43, chord[2], 5.25, .047, -.49, voice=True)
        pattern = [(0, 0, .84), (.5, 1, .47), (1.5, 2, .43), (2.5, 3, .39), (3, 2, .35)]
        if bar % 3 == 1:
            pattern = [(0, 0, .75), (.98, 2, .42), (1.04, 3, .36), (2, 1, .51), (3.5, 2, .28)]
        for pos, part, level in pattern:
            s.pluck(start + pos * beat + rng.uniform(.006, .032), chord[part], level, -.27, 1.26)
    phrases = [[(0, 69), (1.46, 65), (2, 64), (3.53, 62), (6.1, 57)],
               [(.07, 65), (1.55, 67), (2.01, 69), (4.27, 67), (5.46, 64)],
               [(0, 69), (1.49, 65), (2.02, 64), (3.53, 62), (6, 60), (6.51, 62)],
               [(0, 70), (1.47, 69), (2, 67), (3.61, 64), (5.33, 61)],
               [(0, 65), (1.47, 69), (2.08, 72), (3.48, 69), (5.56, 65)],
               [(0, 67), (1.51, 65), (2, 64), (3.48, 62), (5.49, 61)]]
    for bar, phrase in enumerate(phrases):
        for pos, note in phrase:
            at = (bar * 8 + pos) * beat + .175
            s.pluck(at, note, rng.uniform(.63, .82), .28, 1.2)
            s.pluck(at + .047, note + .058, .22, .46, 1.46)
            if pos < .1 and bar % 2 == 0:
                s.bell(at + .013, note + 12, .068, -.32, 3.3)
    s.save("PagUwi", -23.5, .46, 3.15, .235)


def rumor():
    s = Session(42, loop=True)
    for at, note in [(0, 38), (10, 34), (21, 38), (31, 33)]:
        s.strings(at - 1.8, note, 14.3, .162)
        s.strings(at - .35, note + 19, 10.1, .046, .52, -.25)
        s.strings(at + 2, 53, 8, .08, -.4, voice=True)
    for at, note in [(.73, 69), (2.76, 65), (4.18, 64), (10.36, 62), (14.58, 57),
                     (20, 69), (21.63, 65), (24, 63), (30, 57), (31.65, 61), (35, 64)]:
        s.pluck(at, note, .38, -.22, 1.76)
        s.bell(at + .063, note - 12, .128, .33, 6)
    s.strings(15.6, 64, 8, .039, .56, -1.04)
    s.pluck(33.2, 62, .31, -.43, 1.66, True)
    s.save("Bulong", -24, .44, 5, .47)


def shadow():
    s = Session(36, loop=True)
    for at, note, slide in [(0, 38, -.5), (9, 35, -1), (18, 38, 1), (27, 33, 0)]:
        s.strings(at - 2.6, note, 14, .14, -.06, slide)
        s.strings(at, note + 12.13, 11.5, .086, .13, -slide)
        s.swell(at - .45, 6, .044, 85, 160, -.24)
    for at, note, pan in [(2, 69, .6), (7, 65, -.46), (13.45, 63, .38), (20, 57, -.54),
                          (25, 65, .49), (28.21, 64, -.19)]:
        s.strings(at, note, 6.4, .038, pan, -.62)
        s.pluck(at - 1.4, note, .195, -pan, .87, True)
    for at in [.38, 1.89, 3.5, 11.18, 12.67, 21, 22.48, 23.89, 32]:
        s.pulse(at, .38)
    s.bell(4.4, 45, .12, .21, 10)
    s.save("Anino", -24.3, .43, 6.6, .34)


def bridge():
    s = Session(7.2)
    # The return shot looks straight back at Mark at 4.27 seconds.
    s.strings(0, 38, 4.1, .37, .06, -2, .67)
    for k, note in enumerate([57, 65, 68.88, 70]):
        s.strings(k * .69, note, 4.03 - k * .69, .061, (-1) ** k * .46, -1.7 + .92 * k)
    s.pluck(.56, 69, .36, .32, .714, True)
    s.swell(2.54, 1.56, .094, 330, 910, -.51)
    s.pulse(5.28, .67)
    s.bell(5.62, 45, .21, -.29, 1.54)
    s.save("Tingin", -21.4, .5, 2.15, .18)


def sleep():
    s = Session(4.33)
    for at, note in [(.07, 69), (.97, 65), (1.4, 64), (2.69, 62)]:
        s.pluck(at, note, .42, .11, .96)
    s.strings(.45, 45, 3.67, .13, -.32, -3, .81)
    s.pluck(.308, 50, .36, -.63, .7, True)
    s.swell(2.18, 1.8, .061, 81, 230)
    s.save("Himbing", -24, .38, 2.04, .34)


def lunge():
    s = Session(1.49)
    # The rush starts with his arm. The attack lands as his face fills the frame.
    hit = .54
    t = seconds(hit)
    for i, pan in enumerate((-.66, .67)):
        air = band(t, 245, 1430) + .32 * band(t, 1700, 3800)
        scrape = tone((139 + i * 11) * np.exp(t * 3.4)) * (1 + .2 * np.sin(278 * t))
        y = (.49 * air + .63 * scrape) * (t / hit) ** 3 * rise(hit - t, .033)
        s.add(0, y, .36, pan)
    t = seconds(.98)
    for i, freq in enumerate((162, 221, 232, 308, 469, 648, 914, 973, 1389)):
        drift = np.exp(-t * (1.2 + .54 * (i % 3))) * .18
        f = freq * (.82 + drift + .013 * np.sin(TAU * t * (17 + i)))
        p = TAU * np.cumsum(f) / SR
        y = np.tanh(1.7 * np.sin(p) + .38 * np.sin(p * 2.007))
        y *= (1 + .31 * np.sin(t * 241 + i)) * np.exp(-t * (4.9 + i * .54))
        s.add(hit + i * .0017, y * rise(t, .006), .64 - i * .042, .65 * np.sin(i * 4))
    thud = tone(45 + 134 * np.exp(-t * 25)) + .27 * band(t, 83, 186)
    s.add(hit, 1.7 * thud * np.exp(-t * 8) * rise(t, .005), 1)
    s.add(hit, band(t, 405, 3700) * np.exp(-t * 23) * rise(t, .005), .88)
    s.add(hit + .047, band(t, 400, 1430) * np.exp(-t * 7) * rise(t, .009), .35, -.46)
    # Friction above the impact follows the stranger's jaw opening.
    for i in range(3):
        f = 705 + 168 * np.sin(6 * t + .1) - 177 * t + i * 42
        p = TAU * np.cumsum(f * (1 + .02 * np.sin(148 * t))) / SR
        rasp = .7 * np.sin(p) + .3 * np.sin(2.031 * p) + .14 * band(t, 1260, 2310)
        s.add(hit + .02, rasp * envelope(t, .029, .84) * np.exp(-t * 2.67), .26, .43 * (i - 1))
    s.save("Sugod", -16.8, .64, 1.58, .32)


def pull():
    s = Session(3.08)
    for i, at in enumerate([.005, .76, 1.45, 2.1, 2.73]):
        s.pulse(at, .72)
        t = seconds(.44)
        # Planks straining in time with the camera's sway.
        creak = tone((345 - i * 19) * (1 + .09 * np.sin(t * 14) + .01 * np.sin(t * 191)))
        y = .42 * creak * (.18 + np.abs(np.sin(74 * t))) + .79 * band(t, 90, 530)
        s.add(at + .05, y * envelope(t, .18, .31), .19, (-1) ** i * .68)
    s.swell(.01, 3.03, .078, 280, 910)
    s.strings(0, 34, 3.06, .13, -.1, 3.9, .67)
    s.save("Hila", -21.8, .43, 1.04, .22)


def ship():
    s = Session(6.74)
    # A wide choir answers a ship's bell. Cut off under the fade to black.
    for at, note, gain, pan in [(0, 38, .23, 0), (.18, 45, .127, .32), (.44, 50, .134, -.32),
                                (.57, 53, .185, -.57), (.95, 64, .093, .64), (2, 69, .064, .27)]:
        s.strings(at, note, 6.68 - at, gain, pan, .025, 1.44, note >= 50)
    s.bell(.2, 50, .41, -.3, 6.38)
    for at, note in [(.93, 69), (2.42, 65), (2.98, 64), (4.65, 62)]:
        s.bell(at, note, .16, .45, 4.4)
    s.strings(3.83, 63.12, 2.83, .064, -.6, -.58)
    s.swell(0, 6.68, .038, 83, 270)
    s.save("Ginto", -20.4, .51, 4.2, .46)


def wake():
    s = Session(3.22)
    t = seconds(.71)
    breath = band(t, 260, 990) + .22 * band(t, 1500, 3800)
    s.add(0, breath * envelope(t, .095, .53), .124, -.055)
    s.pulse(.044, .7)
    s.pulse(.8, .49)
    s.pulse(1.63, .29)
    s.pulse(2.59, .138)
    s.save("Gising", -23, .44, 1.03, .18)


def insects():
    s = Session(24, loop=True)
    for k in range(7):
        pitch = rng.uniform(2410, 4450)
        pan = rng.uniform(-.92, .92)
        for start in rng.uniform(0, 24, 10):
            for i in range(rng.integers(2, 6)):
                t = seconds(.084)
                chirp = tone(pitch * (1 + .041 * np.sin(48 * t) + .008 * np.sin(334 * t)))
                y = (chirp + .18 * band(t, 2500, 4500)) * envelope(t, .027, .06)
                s.add(start + i * .092, y, rng.uniform(.056, .159), pan)
    for at in (2, 9.1, 11, 17.2):
        for i in range(3):
            t = seconds(.185)
            y = tone((640 - 28 * i) + 111 * np.sin(19 * t))
            s.add(at + .21 * i, y * envelope(t, .042, .114), .128, -.67)
    s.save("Kuliglig", -37, .12, 1.46, .4)


CUES = {"Tulay": title, "PagUwi": homecoming, "Bulong": rumor, "Anino": shadow,
        "Tingin": bridge, "Himbing": sleep, "Sugod": lunge, "Hila": pull,
        "Ginto": ship, "Gising": wake, "Kuliglig": insects}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("tracks", nargs="*", help="Cue names, default all")
    args = parser.parse_args()
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for name in args.tracks or CUES:
        if name not in CUES:
            parser.error("Unrecognized cue " + name)
        rng = np.random.default_rng(2026 + sum(map(ord, name)))
        CUES[name]()
