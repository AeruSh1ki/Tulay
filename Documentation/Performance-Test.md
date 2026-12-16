# TULAY performance test

## Test machine
Windows, Ryzen 5 5600, Radeon RX 580 2048SP (Direct3D 11), 16 GB RAM.

## Method
Built a Windows x64 standalone Chapter 1 player with a temporary test harness. At 854×480 it rendered four fixed views near Bebe's house, the village road, the grandparents' home and the bridge. Each view used 35 measured off-screen renders after 5 warm-up renders. Pixel readback forced completion. The test disabled frame caps and excluded normal gameplay updates between renders. Results describe render plus readback throughput and do not predict in-game FPS.

## Results
- Low Power render/readback p95: 2.8–3.7 ms across four views.
- Balanced render/readback p95: 2.5–3.4 ms across four views.
- Windows sampled peak across both modes: 213.5 MB working set, 333.3 MB private memory. Sampling can miss short peaks.
- A 512 MB Windows process commit limit completed the test. A 256 MB limit crashed (exit 0xC0000005). This simulates a process commit ceiling, not total system RAM.
- A separate capped run reported 30 FPS in Low Power and 60 FPS in Balanced. Its window was hidden, so it is unsuitable for validating real gameplay frame rate.

## Limitations
This machine has a dedicated GPU. No integrated-only device, 4 GB system, or device without a compatible graphics API was tested. The test used the current prototype with placeholder characters. The final character meshes and content can change memory and frame times. Test a real low-end integrated-GPU PC with a normal visible player window before setting minimum specifications.
