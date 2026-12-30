# Third-party notices

Our C# USB protocol implementation and JieLi ENC header decoder and bounded JLFS root-metadata reader draw on the work of Andrey Grigoryev (kagaimiq), specifically jl-uboot-tool and jl-misctools. Their MIT license is reproduced below. The backup reader is downloaded separately from a pinned jl-uboot-tool commit and checked by SHA-256; it is not bundled in our release.

- https://github.com/kagaimiq/jl-uboot-tool
- https://github.com/kagaimiq/jl-misctools

GameSir's updater and firmware are user-supplied vendor components. They are not redistributed by this project and are not covered by our MIT license. The local preparation process leaves the firmware payloads unchanged.

## kagaimiq tools license
MIT License

Copyright (c) 2023 Andrey Grigoryev (kagaimiq)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
