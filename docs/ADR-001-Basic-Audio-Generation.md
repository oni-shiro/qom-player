# Audio Fundamental

# Table of Contents
1. [Resources](#resources)
2. [Theory](#theory)
3. [Practical](#practical)
4. [Related Notes](#related-notes)

# Resources
1. [PCM](https://nemorize.com/roadmaps/building-real-time-voice-agents-from-scratch/lessons/audio-fundamentals)

# Theory
Computers cannot store or process infinite-resolution data. To get audio into a digital system, you must perform two acts of deliberate, controlled approximation: sampling (discretizing time) and quantization (discretizing amplitude).

**Sampling** means measuring the waveform's value at regular time intervals, producing a sequence of discrete snapshots. **Quantization** means rounding each snapshot to the nearest representable number given a fixed set of available levels. Together, they convert the smooth analog curve into a finite sequence of integers or floating-point numbers.

**PCM — Pulse-Code Modulation** — is the name for the data layout that results from this process. It is not a file format, not a codec, and not a compression scheme. PCM is simply the uncompressed, sample-by-sample record of quantized pressure values, stored sequentially in memory. If you have one second of audio at 16,000 samples per second with 16-bit resolution, PCM is the 32,000-byte region of memory where each successive pair of bytes encodes one pressure snapshot as a signed 16-bit integer.

```
PCM buffer layout (16-bit signed integer, mono, first 8 bytes shown):

Byte:  [ 0x1A 0x04 ] [ 0xE2 0x09 ] [ 0x55 0x0F ] [ 0x99 0x14 ]
         Sample 0      Sample 1      Sample 2      Sample 3
         (little-endian int16 values representing pressure at t=0, t=1/16000s, ...)
```

## Ring Buffer

For Ring buffer we use power of 2 sizes -> 2, 4, 8, 16, 32 ...
because

n<size & mask always inside the range of 0 and size-1
where mask = size -1
see : https://stackoverflow.com/questions/10527581/why-must-a-ring-buffer-size-be-a-power-of-2

# Practical

# Related Notes
