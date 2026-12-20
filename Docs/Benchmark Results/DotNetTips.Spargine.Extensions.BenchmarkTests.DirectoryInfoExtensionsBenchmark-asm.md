## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.DirectoryInfoExtensionsBenchmark.CreateTempFileThenMove()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       mov       rdx,280A9E214F0
       mov       r8,280A9E21550
       xor       r9d,r9d
       call      qword ptr [7FFD6E55EE98]; DotNetTips.Spargine.Extensions.DirectoryInfoExtensions.CreateTempFileThenMove(System.IO.DirectoryInfo, System.String, System.String, System.Text.Encoding)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFD6E5C3E18
       call      qword ptr [7FFD6E55EE68]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 95
```
```assembly
; DotNetTips.Spargine.Extensions.DirectoryInfoExtensions.CreateTempFileThenMove(System.IO.DirectoryInfo, System.String, System.String, System.Text.Encoding)
; 		directory = directory.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		destinationFileName = destinationFileName.ArgumentNotNullOrEmpty();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		content = content.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		directory.Create();
; 		^^^^^^^^^^^^^^^^^^^
; 		var destinationPath = Path.Combine(directory.FullName, destinationFileName);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		destinationFile.WriteAllTextAtomic(content, encoding);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		destinationFile.Refresh();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return destinationFile;
; 		^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       rax,280A9E215D8
       mov       [rsp+20],rax
       mov       rdx,[rbp+10]
       mov       rcx,7FFD6E5C3EB0
       xor       r8d,r8d
       mov       r9,280A9E10008
       call      qword ptr [7FFD6E29E670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+10],rax
       mov       rax,280A9E21600
       mov       [rsp+20],rax
       mov       rcx,[rbp+18]
       mov       edx,1
       xor       r8d,r8d
       mov       r9,280A9E10008
       call      qword ptr [7FFD6E344C18]; DotNetTips.Spargine.Core.Validator.ArgumentNotNullOrEmpty(System.String, Boolean, System.String, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,280A9E21640
       mov       [rsp+20],rax
       mov       rdx,[rbp+20]
       mov       rcx,7FFD6E300BA8
       xor       r8d,r8d
       mov       r9,280A9E10008
       call      qword ptr [7FFD6E29E670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E29E838]; System.IO.DirectoryInfo.Create()
       mov       rcx,offset MT_System.IO.FileInfo
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       rdx,7FFD6E767C38
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-10]
       mov       rax,[rbp-10]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFD6E55ED78]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-20],rax
       mov       rdx,[rbp-20]
       mov       rcx,[rbp-8]
       call      qword ptr [7FFD6E55ED90]; System.IO.FileInfo..ctor(System.String)
       mov       rcx,[rbp-8]
       mov       rdx,[rbp+20]
       mov       r8,[rbp+28]
       call      qword ptr [7FFD6E55EEC8]; DotNetTips.Spargine.Extensions.FileInfoExtensions.WriteAllTextAtomic(System.IO.FileInfo, System.String, System.Text.Encoding)
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E55EEE0]; System.IO.FileSystemInfo.Refresh()
       mov       rax,[rbp-8]
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 338
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFD6E5A6758
       call      qword ptr [7FFD6E127B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFD6E55F318]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E55F2D0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.DirectoryInfoExtensionsBenchmark.ReadAllTextSafe()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       mov       rdx,20968E414F0
       mov       r8,20968E30008
       xor       r9d,r9d
       call      qword ptr [7FFD6E51E7A8]; DotNetTips.Spargine.Extensions.DirectoryInfoExtensions.ReadAllTextSafe(System.IO.DirectoryInfo, System.String, System.String, System.Text.Encoding)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFD6E58F958
       call      qword ptr [7FFD6E51E778]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 95
```
```assembly
; DotNetTips.Spargine.Extensions.DirectoryInfoExtensions.ReadAllTextSafe(System.IO.DirectoryInfo, System.String, System.String, System.Text.Encoding)
; 		directory = directory.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		fileName = fileName.ArgumentNotNullOrEmpty();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var file = new FileInfo(Path.Combine(directory.FullName, fileName));
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return file.ReadAllTextSafe(fallback, encoding);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       rax,20968E41710
       mov       [rsp+20],rax
       mov       rdx,[rbp+10]
       mov       rcx,7FFD6E58F9F0
       xor       r8d,r8d
       mov       r9,20968E30008
       call      qword ptr [7FFD6E28E670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+10],rax
       mov       rax,20968E41738
       mov       [rsp+20],rax
       mov       rcx,[rbp+18]
       mov       edx,1
       xor       r8d,r8d
       mov       r9,20968E30008
       call      qword ptr [7FFD6E334C18]; DotNetTips.Spargine.Core.Validator.ArgumentNotNullOrEmpty(System.String, Boolean, System.String, System.String, System.String)
       mov       [rbp+18],rax
       mov       rcx,offset MT_System.IO.FileInfo
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       rdx,7FFD6E7576A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-10]
       mov       rax,[rbp-10]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFD6E51E4D8]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-20],rax
       mov       rdx,[rbp-20]
       mov       rcx,[rbp-8]
       call      qword ptr [7FFD6E51E820]; System.IO.FileInfo..ctor(System.String)
       mov       rcx,[rbp-8]
       mov       rdx,[rbp+20]
       mov       r8,[rbp+28]
       call      qword ptr [7FFD6E51E838]; DotNetTips.Spargine.Extensions.FileInfoExtensions.ReadAllTextSafe(System.IO.FileInfo, System.String, System.Text.Encoding)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 259
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFD6E57B3D8
       call      qword ptr [7FFD6E117B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFD6E51EE08]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E51EDC0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.DirectoryInfoExtensionsBenchmark.WriteAllTextAtomic()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-0C8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,[rsi+8]
       xor       edx,edx
       call      qword ptr [7FFD6E4CF7F8]; System.IO.FileSystem.CreateDirectory(System.String, Byte[])
       mov       byte ptr [rsi+2C],0
       mov       dword ptr [rsi+28],0FFFFFFFF
       mov       rsi,[rsi+8]
       test      rsi,rsi
       je        near ptr M00_L25
       cmp       dword ptr [rsi+8],0
       je        near ptr M00_L02
       mov       rcx,21C11B314FC
       mov       [rbp-0A8],rcx
       mov       dword ptr [rbp-0A0],0F
       lea       rcx,[rbp-0A8]
       call      qword ptr [7FFD6E4CF7B0]; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       near ptr M00_L02
       lea       rdi,[rsi+0C]
       mov       esi,[rsi+8]
       mov       r14,21C11B314FC
       lea       ecx,[rsi-1]
       movzx     ecx,word ptr [rdi+rcx*2]
       cmp       ecx,5C
       je        short M00_L01
       cmp       ecx,2F
       je        short M00_L01
       mov       rcx,21C11B281EC
       mov       [rbp-0A8],rdi
       mov       [rbp-0A0],esi
       mov       [rbp-0B8],rcx
       mov       dword ptr [rbp-0B0],1
       mov       [rbp-0C8],r14
       mov       dword ptr [rbp-0C0],0F
       lea       rcx,[rbp-0A8]
       lea       rdx,[rbp-0B8]
       lea       r8,[rbp-0C8]
       call      qword ptr [7FFD6E5470A8]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       mov       r15,rax
M00_L00:
       jmp       short M00_L03
M00_L01:
       mov       [rbp-0A8],rdi
       mov       [rbp-0A0],esi
       mov       [rbp-0B8],r14
       mov       dword ptr [rbp-0B0],0F
       lea       rcx,[rbp-0A8]
       lea       rdx,[rbp-0B8]
       call      qword ptr [7FFD6E2ADC38]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       mov       r15,rax
       jmp       short M00_L00
M00_L02:
       mov       r15,21C11B314F0
M00_L03:
       mov       rcx,offset MT_System.IO.FileInfo
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       test      r15,r15
       je        near ptr M00_L26
       mov       dword ptr [rsi+28],0FFFFFFFF
       lea       rcx,[rsi+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r15
       call      qword ptr [7FFD6E13F150]; System.IO.Path.GetFullPath(System.String)
       lea       rcx,[rsi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rsi+18],rcx
       mov       rcx,rsi
       mov       rax,1DB7CC00220
       mov       rdi,[rax]
       mov       r14,[rcx+8]
       test      r14,r14
       je        near ptr M00_L28
       lea       rcx,[r14+0C]
       mov       r15d,[r14+8]
       mov       eax,r15d
       test      eax,eax
       je        near ptr M00_L28
       xor       edx,edx
M00_L04:
       cmp       word ptr [rcx+rdx*2],20
       je        near ptr M00_L27
       lea       r13,[r14+0C]
       mov       r12d,r15d
       mov       [rbp-0A8],r13
       mov       [rbp-0A0],r12d
       lea       rcx,[rbp-0A8]
       call      qword ptr [7FFD6E4CF840]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       mov       ecx,r12d
       cmp       ecx,eax
       jle       short M00_L10
M00_L05:
       dec       ecx
       cmp       ecx,r12d
       jae       near ptr M00_L32
       mov       edx,ecx
       movzx     edx,word ptr [r13+rdx*2]
       cmp       edx,5C
       je        short M00_L06
       cmp       edx,2F
       je        short M00_L06
       cmp       ecx,eax
       jg        short M00_L05
M00_L06:
       cmp       ecx,eax
       jle       short M00_L09
M00_L07:
       lea       edx,[rcx-1]
       cmp       edx,r12d
       jae       near ptr M00_L32
       lea       edx,[rcx-1]
       movzx     edx,word ptr [r13+rdx*2]
       cmp       edx,5C
       je        short M00_L08
       cmp       edx,2F
       jne       short M00_L09
M00_L08:
       dec       ecx
       cmp       ecx,eax
       jg        short M00_L07
M00_L09:
       mov       r13d,ecx
       jmp       short M00_L11
M00_L10:
       mov       r13d,0FFFFFFFF
M00_L11:
       test      r13d,r13d
       jl        near ptr M00_L28
       cmp       r15d,r13d
       jb        near ptr M00_L18
       test      r13d,r13d
       je        short M00_L13
       cmp       r15d,r13d
       je        short M00_L12
       mov       r15d,r13d
       mov       ecx,r13d
       call      qword ptr [7FFD6DF16670]; System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       cmp       [r13],r13b
       lea       rcx,[r13+0C]
       lea       rdx,[r14+0C]
       lea       r8,[r15+r15]
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,r13
       jmp       short M00_L14
M00_L12:
       mov       rcx,r14
       jmp       short M00_L14
M00_L13:
       mov       rcx,21C11B20008
M00_L14:
       call      qword ptr [7FFD6E5472D0]; System.IO.PathInternal.NormalizeDirectorySeparators(System.String)
       mov       r14,rax
M00_L15:
       test      r14,r14
       je        near ptr M00_L29
       mov       rcx,offset MT_System.IO.DirectoryInfo
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       dword ptr [r15+28],0FFFFFFFF
       mov       rcx,r14
       call      qword ptr [7FFD6E13F150]; System.IO.Path.GetFullPath(System.String)
       mov       r13,rax
       lea       rcx,[r15+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       test      r13,r13
       cmove     r13,r14
       xor       ecx,ecx
       mov       [r15+18],rcx
       lea       rcx,[r15+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+54],1
M00_L16:
       test      r15,r15
       je        near ptr M00_L30
       mov       rcx,[r15+8]
       xor       edx,edx
       call      qword ptr [7FFD6E4CF7F8]; System.IO.FileSystem.CreateDirectory(System.String, Byte[])
       mov       byte ptr [r15+2C],0
       mov       dword ptr [r15+28],0FFFFFFFF
       mov       r14,[r15+8]
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,1DB7CC00C88
       mov       rcx,[rcx]
       mov       edx,100
       call      qword ptr [7FFD6E1CFB48]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp-58],rax
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-80],xmm0
       lea       rcx,[rbp-80]
       mov       rdx,rax
       call      qword ptr [7FFD6E736DD8]
       vmovdqu   xmm0,xmmword ptr [rbp-80]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       xor       ecx,ecx
       mov       [rbp-50],ecx
       mov       byte ptr [rbp-4C],0
       lea       rcx,[rbp-48]
       lea       rdx,[rbp-90]
       mov       r8d,[rbp-50]
       call      qword ptr [7FFD6E35D518]; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       lea       rdx,[rbp-90]
       mov       rcx,21C11B20658
       call      qword ptr [7FFD6E736DF0]
       test      eax,eax
       je        near ptr M00_L31
       mov       ecx,[rbp-50]
       inc       ecx
       mov       [rbp-50],ecx
M00_L17:
       mov       rcx,rsi
       call      qword ptr [7FFD6E57DCB0]; Precode of System.IO.FileInfo.get_Name()
       mov       rdx,rax
       lea       rcx,[rbp-60]
       call      qword ptr [7FFD6E13E4C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-60]
       mov       rdx,21C11B20658
       call      qword ptr [7FFD6E134E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-70]
       call      qword ptr [7FFD6E2AE7D8]; System.Guid.NewGuid()
       lea       rcx,[rbp-60]
       lea       rdx,[rbp-70]
       mov       r8,21C11B2B308
       call      qword ptr [7FFD6E5471E0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Guid, System.Private.CoreLib]](System.Guid, System.String)
       lea       rcx,[rbp-60]
       mov       rdx,21C11B31688
       call      qword ptr [7FFD6E134E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-60]
       call      qword ptr [7FFD6E134EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFD6E547030]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-0D0],rax
       mov       rcx,[rbp-0D0]
       mov       rdx,21C11B31550
       mov       r8,rdi
       call      qword ptr [7FFD6E547240]; System.IO.File.WriteAllText(System.String, System.String, System.Text.Encoding)
       jmp       short M00_L19
M00_L18:
       mov       ecx,0B3
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       ecx,r13d
       call      qword ptr [7FFD6E13DB00]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,0B3
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rsi,rax
       call      qword ptr [7FFD6E736DC0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,r14
       call      qword ptr [7FFD6E13DB30]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L19:
       mov       rcx,rsi
       call      qword ptr [7FFD6E57DCB8]; System.IO.FileInfo.get_Exists()
       test      eax,eax
       jne       short M00_L21
       mov       rdx,[rsi+8]
       mov       rcx,[rbp-0D0]
       xor       r8d,r8d
       call      qword ptr [7FFD6E547540]; System.IO.File.Move(System.String, System.String, Boolean)
M00_L20:
       mov       rcx,rsi
       call      qword ptr [7FFD6E5471B0]; System.IO.FileSystemInfo.Refresh()
       jmp       short M00_L22
M00_L21:
       mov       rdx,[rsi+8]
       mov       rcx,[rbp-0D0]
       xor       r8d,r8d
       mov       r9d,1
       call      qword ptr [7FFD6E547258]
       jmp       short M00_L20
M00_L22:
       mov       rcx,[rbp-0D0]
       call      qword ptr [7FFD6E13F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-0D0]
       call      qword ptr [7FFD6E547288]
M00_L23:
       mov       rcx,rsi
       call      qword ptr [7FFD6E5471B0]; System.IO.FileSystemInfo.Refresh()
       mov       [rbp-98],rsi
       mov       rcx,[rbx+90]
       lea       r8,[rbp-98]
       mov       rdx,7FFD6E57F8C8
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E5475A0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L24:
       call      qword ptr [7FFD6E4C7630]
       mov       ecx,23F
       mov       rdx,7FFD6E312430
       call      qword ptr [7FFD6E137798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFD6E1E4F28
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF17840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,0D
       mov       rdx,7FFD6E312430
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF17840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFD6E736A60]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFD6E5D4ED0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       ecx,1C47E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rcx,rax
       call      qword ptr [7FFD6E5D4480]
       int       3
M00_L26:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1C426
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E2A5B48]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L27:
       inc       edx
       cmp       edx,eax
       jl        near ptr M00_L04
M00_L28:
       xor       r14d,r14d
       jmp       near ptr M00_L15
M00_L29:
       xor       r15d,r15d
       jmp       near ptr M00_L16
M00_L30:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E547210]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L31:
       lea       rcx,[rbp-60]
       mov       rdx,21C11B20658
       call      qword ptr [7FFD6E544B88]
       jmp       near ptr M00_L17
M00_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       mov       rcx,[rbp-0D0]
       call      qword ptr [7FFD6E13F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M00_L33
       mov       rcx,[rbp-0D0]
       call      qword ptr [7FFD6E547288]
M00_L33:
       nop
       add       rsp,28
       ret
; Total bytes of code 1790
```
```assembly
; System.IO.FileSystem.CreateDirectory(System.String, Byte[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,378
       vzeroupper
       lea       rbp,[rsp+3B0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-360],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-290],xmm4
       vmovdqa   xmmword ptr [rbp+rax-280],xmm4
       vmovdqa   xmmword ptr [rbp+rax-270],xmm4
       add       rax,30
       jne       short M01_L00
       mov       rax,0A0D8E2E102C0
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-348]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-330],rcx
       mov       rcx,rbp
       mov       [rbp-320],rcx
       mov       [rbp-388],rsi
       mov       [rbp-380],rbx
       vxorps    ymm1,ymm1,ymm1
       vmovdqu   ymmword ptr [rbp-2E0],ymm1
       vmovdqu   xmmword ptr [rbp-2CC],xmm1
       xor       r14d,r14d
       test      rbx,rbx
       je        short M01_L02
       mov       r15d,[rbx+8]
       test      r15d,r15d
       je        short M01_L02
       lea       ecx,[r15-1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M01_L36
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M01_L01:
       test      ecx,ecx
       jne       near ptr M01_L37
M01_L02:
       mov       [rbp-378],rbx
M01_L03:
       xor       ecx,ecx
       mov       [rbp-2F0],rcx
       mov       [rbp-2EC],ecx
       mov       rax,7FFE4EB35DA0
       call      rax
       lea       rdx,[rbp-2EC]
       mov       ecx,1
       mov       rax,7FFE4EB3C0E0
       call      rax
       mov       ebx,eax
       mov       rax,7FFE4EB35CE0
       call      rax
       mov       ecx,eax
       call      00007FFDCDB91B60
       test      ebx,ebx
       setne     al
       movzx     eax,al
       mov       [rbp-2F0],al
       movzx     eax,byte ptr [rbp-2F0]
       mov       [rbp-34C],al
       mov       eax,[rbp-2EC]
       mov       [rbp-350],eax
       cmp       dword ptr [7FFDCDE53B10],0
       jne       near ptr M01_L38
M01_L04:
       mov       r15,[rbp-378]
       test      r15,r15
       je        short M01_L05
       mov       ecx,[r15+8]
       cmp       ecx,104
       jge       near ptr M01_L11
       test      ecx,ecx
       je        short M01_L05
       dec       ecx
       movzx     ecx,word ptr [r15+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M01_L11
       cmp       ecx,2E
       je        near ptr M01_L11
M01_L05:
       mov       [rbp-378],r15
       mov       rax,r15
M01_L06:
       test      rax,rax
       je        near ptr M01_L10
       add       rax,0C
       mov       rbx,rax
M01_L07:
       mov       [rbp-2F8],rbx
       xor       ecx,ecx
       mov       rax,7FFE4EB35DA0
       call      rax
       lea       r8,[rbp-2E0]
       mov       rcx,rbx
       xor       edx,edx
       mov       rax,7FFD6E00B230
       mov       [rbp-338],rax
       lea       rax,[M01_L08]
       mov       [rbp-328],rax
       lea       rax,[rbp-348]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFE4EB45350
       call      rax
M01_L08:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFDCDE53B10],0
       je        short M01_L09
       call      qword ptr [7FFDCDE42648]; CORINFO_HELP_STOP_FOR_GC
M01_L09:
       mov       rcx,[rbp-340]
       mov       [rdi+8],rcx
       mov       ebx,eax
       mov       rax,7FFE4EB35CE0
       call      rax
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2F8],rax
       call      00007FFDCDB91B60
       test      ebx,ebx
       jne       near ptr M01_L15
       call      00007FFDCDB91B40
       mov       r14d,eax
       mov       ecx,r14d
       call      qword ptr [7FFD6E4CF810]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M01_L15
       jmp       short M01_L12
M01_L10:
       xor       ebx,ebx
       jmp       near ptr M01_L07
M01_L11:
       mov       rcx,r15
       call      qword ptr [7FFD6E4CF888]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       mov       [rbp-378],r15
       jmp       near ptr M01_L06
M01_L12:
       lea       rcx,[rbp-290]
       mov       edx,250
       call      qword ptr [7FFD6DF157E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-378]
       call      qword ptr [7FFD6E5D4FA8]
       mov       [rbp-370],rax
       mov       rcx,[rbp-370]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E0103A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M01_L13
       call      00007FFDCDB91B40
       mov       r14d,eax
       jmp       short M01_L14
M01_L13:
       xor       r14d,r14d
       lea       rcx,[rbp-2E0]
       lea       rdx,[rbp-290]
       call      qword ptr [7FFD6E5D4FC0]
       nop
M01_L14:
       mov       rcx,[rbp-370]
       mov       edx,1
       call      qword ptr [7FFD6DF1C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-370]
       call      qword ptr [7FFD6DF17AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M01_L15:
       cmp       byte ptr [rbp-34C],0
       je        short M01_L16
       xor       ecx,ecx
       mov       [rbp-300],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-300]
       mov       ecx,[rbp-350]
       call      00007FFD6DF08D08
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
M01_L16:
       test      r14d,r14d
       je        near ptr M01_L21
M01_L17:
       mov       rcx,offset MT_System.Collections.Generic.List<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E13DA28]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       xor       esi,esi
       mov       rdi,[rbp-380]
       mov       r15d,[rdi+8]
       mov       r14d,r15d
       cmp       r14d,2
       jl        short M01_L18
       lea       rcx,[rdi+0C]
       mov       [rbp-360],rcx
       mov       [rbp-358],r14d
       lea       rcx,[rbp-360]
       call      qword ptr [7FFD6E4CF828]; System.IO.PathInternal.EndsInDirectorySeparator(System.ReadOnlySpan`1<Char>)
       lea       ecx,[r14-1]
       test      eax,eax
       cmovne    r14d,ecx
M01_L18:
       lea       rcx,[rdi+0C]
       mov       eax,r15d
       mov       [rbp-360],rcx
       mov       [rbp-358],eax
       lea       rcx,[rbp-360]
       call      qword ptr [7FFD6E4CF840]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       mov       r13d,eax
       cmp       r14d,r13d
       jle       near ptr M01_L27
       dec       r14d
       jmp       short M01_L20
M01_L19:
       dec       r14d
M01_L20:
       cmp       r14d,r13d
       jl        near ptr M01_L27
       test      esi,esi
       jne       near ptr M01_L27
       lea       r8d,[r14+1]
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFD6E08F450]; System.String.Substring(Int32, Int32)
       mov       r12,rax
       lea       rdx,[rbp-308]
       mov       rcx,r12
       call      qword ptr [7FFD6E5D73D8]
       test      eax,eax
       jne       short M01_L25
       inc       dword ptr [rbx+14]
       mov       rcx,[rbx+8]
       mov       edx,[rbx+10]
       cmp       [rcx+8],edx
       jbe       short M01_L24
       lea       eax,[rdx+1]
       mov       [rbx+10],eax
       mov       edx,edx
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L26
M01_L21:
       cmp       dword ptr [rbp-2E0],0FFFFFFFF
       je        near ptr M01_L17
       test      byte ptr [rbp-2E0],10
       je        near ptr M01_L17
M01_L22:
       mov       r8,0A0D8E2E102C0
       cmp       [rbp-40],r8
       je        short M01_L23
       call      CORINFO_HELP_FAIL_FAST
M01_L23:
       nop
       add       rsp,378
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L24:
       mov       rcx,rbx
       mov       rdx,r12
       call      qword ptr [7FFD6E08E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       jmp       short M01_L26
M01_L25:
       mov       esi,1
M01_L26:
       cmp       r14d,r13d
       jle       near ptr M01_L19
       cmp       r14d,r15d
       jae       near ptr M01_L43
       mov       edx,r14d
       movzx     edx,word ptr [rdi+rdx*2+0C]
       cmp       edx,5C
       je        near ptr M01_L19
       cmp       edx,2F
       sete      dl
       movzx     edx,dl
       test      edx,edx
       jne       near ptr M01_L19
       dec       r14d
       jmp       short M01_L26
M01_L27:
       mov       r14d,[rbx+10]
       mov       r15d,1
       xor       r13d,r13d
       mov       r12,rdi
       mov       rdx,[rbp-388]
       mov       [rbp-298],rdx
       test      rdx,rdx
       je        short M01_L28
       cmp       dword ptr [rdx+8],0
       jne       near ptr M01_L31
M01_L28:
       xor       edx,edx
M01_L29:
       mov       dword ptr [rbp-2B0],18
       mov       [rbp-2A8],rdx
       xor       edx,edx
       mov       [rbp-2A0],edx
M01_L30:
       cmp       dword ptr [rbx+10],0
       jle       near ptr M01_L34
       mov       edx,[rbx+10]
       dec       edx
       cmp       edx,[rbx+10]
       jae       near ptr M01_L40
       mov       rcx,[rbx+8]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L43
       mov       r15,[rcx+rdx*8+10]
       mov       edx,[rbx+10]
       dec       edx
       mov       rcx,rbx
       call      qword ptr [7FFD6E003610]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].RemoveAt(Int32)
       mov       rcx,r15
       call      qword ptr [7FFD6E4CF888]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       mov       rcx,rax
       lea       rdx,[rbp-2B0]
       call      qword ptr [7FFD6E4CF8A0]; Interop+Kernel32.CreateDirectoryPrivate(System.String, SECURITY_ATTRIBUTES*)
       mov       ecx,eax
       or        ecx,r13d
       mov       [rbp-368],r15
       mov       r15d,eax
       jne       short M01_L30
       call      00007FFDCDB91B40
       mov       [rbp-2B8],eax
       cmp       dword ptr [rbp-2B8],0B7
       je        short M01_L32
       mov       r13d,[rbp-2B8]
       jmp       near ptr M01_L30
M01_L31:
       add       rdx,10
       jmp       near ptr M01_L29
M01_L32:
       mov       rcx,[rbp-368]
       call      qword ptr [7FFD6E13F228]; System.IO.FileSystem.FileExists(System.String)
       test      eax,eax
       jne       short M01_L33
       lea       rdx,[rbp-2B8]
       mov       rcx,[rbp-368]
       call      qword ptr [7FFD6E5D73D8]
       test      eax,eax
       jne       near ptr M01_L30
       jmp       near ptr M01_L39
M01_L33:
       mov       r13d,[rbp-2B8]
       mov       rcx,[rbp-368]
       mov       r12,rcx
       jmp       near ptr M01_L30
M01_L34:
       xor       ecx,ecx
       mov       [rbp-298],rcx
       or        esi,r14d
       je        short M01_L35
       test      r15d,r15d
       jne       near ptr M01_L22
       test      r13d,r13d
       je        near ptr M01_L22
       jmp       near ptr M01_L42
M01_L35:
       mov       rcx,rdi
       call      qword ptr [7FFD6E5D73F0]
       mov       rbx,rax
       lea       rdx,[rbp-310]
       mov       rcx,rbx
       call      qword ptr [7FFD6E5D73D8]
       test      eax,eax
       jne       near ptr M01_L22
       jmp       near ptr M01_L41
M01_L36:
       mov       ecx,1
       jmp       near ptr M01_L01
M01_L37:
       lea       rcx,[rbx+0C]
       mov       r13d,r15d
       mov       [rbp-360],rcx
       mov       [rbp-358],r13d
       lea       rcx,[rbp-360]
       call      qword ptr [7FFD6E4CF840]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r13d
       je        near ptr M01_L02
       lea       r8d,[r15-1]
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD6E08F450]; System.String.Substring(Int32, Int32)
       mov       r15,rax
       mov       [rbp-378],r15
       jmp       near ptr M01_L03
M01_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L39:
       mov       rcx,[rbp-368]
       cmp       dword ptr [rbp-2B8],5
       mov       [rbp-368],rcx
       jne       near ptr M01_L30
       jmp       near ptr M01_L33
M01_L40:
       call      qword ptr [7FFD6E547CF0]
       int       3
M01_L41:
       mov       rdx,rbx
       mov       ecx,3
       xor       r8d,r8d
       call      qword ptr [7FFD6E5D6D00]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L42:
       mov       ecx,r13d
       mov       rdx,r12
       xor       r8d,r8d
       call      qword ptr [7FFD6E5D6D00]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp-370],0
       je        short M01_L44
       mov       rcx,[rbp-370]
       mov       edx,1
       call      qword ptr [7FFD6DF1C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-370]
       call      qword ptr [7FFD6DF17AE0]; System.GC.SuppressFinalize(System.Object)
M01_L44:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-34C],0
       je        short M01_L45
       xor       ecx,ecx
       mov       [rbp-300],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-300]
       mov       ecx,[rbp-350]
       call      00007FFD6DF08D08
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
M01_L45:
       nop
       add       rsp,28
       ret
; Total bytes of code 1897
```
```assembly
; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       jle       short M02_L00
       movzx     ecx,word ptr [rbx]
       cmp       ecx,5C
       je        short M02_L01
       cmp       ecx,2F
       je        short M02_L01
       mov       rcx,7FFD6E61EC08
       call      CORINFO_HELP_COUNTPROFILE32
M02_L00:
       cmp       esi,2
       jl        short M02_L03
       movzx     ecx,word ptr [rbx]
       or        ecx,20
       add       ecx,0FFFFFF9F
       cmp       ecx,19
       ja        short M02_L02
       mov       rcx,7FFD6E61EC0C
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       word ptr [rbx+2],3A
       sete      al
       movzx     eax,al
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L01:
       mov       rcx,7FFD6E61EC18
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rcx,7FFD6E61EC10
       call      CORINFO_HELP_COUNTPROFILE32
M02_L03:
       mov       rcx,7FFD6E61EC14
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 162
```
```assembly
; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rbx,[r8]
       mov       esi,[r8+8]
       mov       rdi,[rdx]
       mov       ebp,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       mov       r13d,r15d
       add       r13d,ebp
       jo        near ptr M03_L02
       add       r13d,esi
       jo        near ptr M03_L02
       test      r13d,r13d
       je        near ptr M03_L00
       mov       rcx,7FFD6E61EC94
       call      CORINFO_HELP_COUNTPROFILE32
       movsxd    rdx,r13d
       mov       rcx,offset MT_System.String
       call      00007FFDCDB94D30
       mov       r13,rax
       lea       r12,[r13+0C]
       mov       eax,[r13+8]
       mov       [rsp+34],eax
       cmp       r15d,eax
       ja        near ptr M03_L01
       mov       r10d,r15d
       add       r10,r10
       mov       [rsp+28],r10
       mov       r8,r10
       mov       rcx,r12
       mov       rdx,r14
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r14,[rsp+28]
       add       r14,r12
       mov       r12d,[rsp+34]
       sub       r12d,r15d
       cmp       ebp,r12d
       ja        short M03_L01
       mov       r15d,ebp
       add       r15,r15
       mov       r8,r15
       mov       rcx,r14
       mov       rdx,rdi
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r14+r15]
       sub       r12d,ebp
       cmp       esi,r12d
       ja        short M03_L01
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r13
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L00:
       mov       rcx,7FFD6E61EC90
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,21C11B20008
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L01:
       call      qword ptr [7FFD6E35D3E0]
       int       3
M03_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 293
```
```assembly
; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,[rdx]
       mov       esi,[rdx+8]
       mov       rdi,[rcx]
       mov       ebp,[rcx+8]
       mov       ecx,ebp
       add       ecx,esi
       jo        near ptr M04_L02
       test      ecx,ecx
       je        short M04_L00
       movsxd    rcx,ecx
       call      qword ptr [7FFDCD97B9F0]; Precode of System.String.FastAllocateString(IntPtr)
       mov       r14,rax
       lea       r15,[r14+0C]
       mov       r13d,[r14+8]
       cmp       ebp,r13d
       ja        short M04_L01
       mov       r12d,ebp
       add       r12,r12
       mov       r8,r12
       mov       rcx,r15
       mov       rdx,rdi
       call      qword ptr [7FFDCD97D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r15+r12]
       sub       r13d,ebp
       cmp       esi,r13d
       ja        short M04_L01
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFDCD97D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r14
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L00:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rax,[rax]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       call      qword ptr [7FFDCD97F2C8]
       int       3
M04_L02:
       call      qword ptr [7FFDCD968FD0]
       int       3
; Total bytes of code 176
```
```assembly
; System.IO.Path.GetFullPath(System.String)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       test      rbx,rbx
       je        short M05_L02
       lea       rsi,[rbx+0C]
       mov       rcx,rsi
       mov       edi,[rbx+8]
       mov       eax,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E13F168]; System.IO.PathInternal.IsEffectivelyEmpty(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       short M05_L03
       mov       rcx,rsi
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFD6E13F198]; System.SpanHelpers.NonPackedContainsValueType[[System.Int16, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       test      eax,eax
       jne       near ptr M05_L04
       mov       [rsp+20],rsi
       mov       [rsp+28],edi
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E13F1C8]; System.IO.PathInternal.IsExtended(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       short M05_L00
       mov       rcx,rbx
       call      qword ptr [7FFD6E13F1E0]; System.IO.PathHelper.Normalize(System.String)
       jmp       short M05_L01
M05_L00:
       mov       rax,rbx
M05_L01:
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M05_L02:
       mov       ecx,1AC3E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rcx,rax
       call      qword ptr [7FFD6E5D4480]
       int       3
M05_L03:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFD6E5D67D8]
       mov       rsi,rax
       mov       ecx,1AC3E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFD6E2A6340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M05_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFD6E5D67F0]
       mov       rsi,rax
       mov       ecx,1AC3E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFD6E2A6340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
```
```assembly
; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       mov       edi,esi
       xor       ebp,ebp
       cmp       edi,4
       jl        short M06_L00
       cmp       word ptr [rbx],5C
       je        near ptr M06_L20
M06_L00:
       cmp       edi,4
       jl        short M06_L02
M06_L01:
       movzx     ecx,word ptr [rbx]
       cmp       ecx,5C
       je        near ptr M06_L08
       cmp       ecx,2F
       je        near ptr M06_L08
M06_L02:
       xor       r14d,r14d
M06_L03:
       test      r14d,r14d
       jne       near ptr M06_L24
       xor       r15d,r15d
M06_L04:
       movzx     eax,r15b
       test      r14d,r14d
       sete      cl
       movzx     ecx,cl
       or        ecx,eax
       je        short M06_L05
       test      edi,edi
       jle       short M06_L05
       movzx     ecx,word ptr [rbx]
       cmp       ecx,5C
       je        near ptr M06_L12
       cmp       ecx,2F
       je        near ptr M06_L12
M06_L05:
       test      r14d,r14d
       jne       near ptr M06_L25
       cmp       esi,2
       jl        short M06_L07
       cmp       word ptr [rbx+2],3A
       jne       short M06_L07
       movzx     eax,word ptr [rbx]
       or        eax,20
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        short M06_L07
       mov       ebp,2
       cmp       esi,2
       jle       short M06_L07
       movzx     eax,word ptr [rbx+4]
       cmp       eax,5C
       je        short M06_L06
       cmp       eax,2F
       jne       short M06_L07
M06_L06:
       inc       ebp
M06_L07:
       mov       eax,ebp
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L08:
       movzx     ecx,word ptr [rbx+2]
       cmp       ecx,5C
       je        short M06_L09
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M06_L02
M06_L09:
       cmp       word ptr [rbx+4],2E
       je        short M06_L10
       cmp       word ptr [rbx+4],3F
       jne       near ptr M06_L02
M06_L10:
       movzx     ecx,word ptr [rbx+6]
       cmp       ecx,5C
       je        near ptr M06_L22
       cmp       ecx,2F
       sete      r14b
       movzx     r14d,r14b
M06_L11:
       jmp       near ptr M06_L03
M06_L12:
       test      eax,eax
       jne       short M06_L15
       cmp       edi,1
       jle       short M06_L14
       movzx     eax,word ptr [rbx+2]
       cmp       eax,5C
       je        short M06_L13
       cmp       eax,2F
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L14
M06_L13:
       mov       eax,2
       jmp       short M06_L16
M06_L14:
       mov       ebp,1
       jmp       near ptr M06_L07
M06_L15:
       mov       eax,8
M06_L16:
       mov       ebp,eax
       mov       eax,2
       jmp       short M06_L19
M06_L17:
       dec       eax
       test      eax,eax
       jle       near ptr M06_L07
M06_L18:
       inc       ebp
M06_L19:
       cmp       ebp,esi
       jge       near ptr M06_L07
       mov       ecx,ebp
       movzx     ecx,word ptr [rbx+rcx*2]
       cmp       ecx,5C
       je        short M06_L17
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M06_L18
       jmp       short M06_L17
M06_L20:
       cmp       word ptr [rbx+2],5C
       je        short M06_L21
       cmp       word ptr [rbx+2],3F
       jne       near ptr M06_L00
M06_L21:
       cmp       word ptr [rbx+4],3F
       jne       near ptr M06_L00
       cmp       word ptr [rbx+6],5C
       je        short M06_L23
       jmp       near ptr M06_L01
M06_L22:
       mov       r14d,1
       jmp       near ptr M06_L11
M06_L23:
       mov       r14d,1
       jmp       near ptr M06_L03
M06_L24:
       mov       [rsp+28],rbx
       mov       [rsp+30],edi
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E5D7408]
       mov       r15d,eax
       jmp       near ptr M06_L04
M06_L25:
       mov       ebp,4
       jmp       short M06_L27
M06_L26:
       inc       ebp
M06_L27:
       cmp       ebp,esi
       jge       near ptr M06_L07
       mov       eax,ebp
       movzx     eax,word ptr [rbx+rax*2]
       cmp       eax,5C
       je        short M06_L28
       cmp       eax,2F
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L26
       jmp       short M06_L29
M06_L28:
       cmp       ebp,4
       jle       near ptr M06_L07
       jmp       short M06_L30
M06_L29:
       cmp       ebp,4
       jle       near ptr M06_L07
M06_L30:
       mov       eax,ebp
       movzx     eax,word ptr [rbx+rax*2]
       cmp       eax,5C
       je        near ptr M06_L06
       cmp       eax,2F
       sete      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M06_L07
       jmp       near ptr M06_L06
; Total bytes of code 575
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFDCDB94D30
; Total bytes of code 18
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M08_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M08_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M08_L02
       test      r8b,18
       jne       short M08_L01
       test      r8b,4
       jne       short M08_L00
       test      r8,r8
       je        short M08_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M08_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M08_L05
M08_L00:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M08_L05
M08_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M08_L05
M08_L02:
       cmp       r8,40
       ja        short M08_L06
M08_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M08_L09
M08_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M08_L05:
       vzeroupper
       ret
M08_L06:
       cmp       r8,800
       ja        near ptr M08_L12
       cmp       r8,100
       jae       short M08_L10
M08_L07:
       mov       r9,r8
       shr       r9,6
M08_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M08_L08
       and       r8,3F
       cmp       r8,10
       ja        short M08_L03
       jmp       short M08_L04
M08_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M08_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M08_L04
M08_L10:
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
       jmp       short M08_L07
M08_L11:
       cmp       rcx,rdx
       jne       short M08_L12
       cmp       [rdx],dl
       jmp       near ptr M08_L05
M08_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFD6DF166E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 316
```
```assembly
; System.IO.PathInternal.NormalizeDirectorySeparators(System.String)
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,58
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+10],ymm4
       mov       [rbp+30],rax
       mov       rax,0A0D8E2E102C0
       mov       [rbp],rax
       mov       rbx,rcx
       test      rbx,rbx
       je        short M09_L02
       mov       esi,[rbx+8]
       test      esi,esi
       je        short M09_L02
       xor       edx,edx
       nop
M09_L00:
       movzx     eax,word ptr [rbx+rdx*2+0C]
       cmp       eax,5C
       je        short M09_L04
       cmp       eax,2F
       je        short M09_L05
M09_L01:
       inc       edx
       cmp       esi,edx
       jg        short M09_L00
M09_L02:
       mov       rax,rbx
       mov       r8,0A0D8E2E102C0
       cmp       [rbp],r8
       je        short M09_L03
       call      CORINFO_HELP_FAIL_FAST
M09_L03:
       nop
       lea       rsp,[rbp+38]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M09_L04:
       test      edx,edx
       jle       short M09_L01
       lea       ecx,[rdx+1]
       cmp       esi,ecx
       jle       short M09_L01
       lea       ecx,[rdx+1]
       cmp       ecx,esi
       jae       near ptr M09_L17
       lea       ecx,[rdx+1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M09_L05
       cmp       ecx,2F
       jne       short M09_L01
M09_L05:
       test      [rsp],esp
       sub       rsp,210
       lea       rdx,[rsp+20]
       mov       [rbp+8],rdx
       mov       dword ptr [rbp+10],104
       lea       rdx,[rbp+8]
       lea       rcx,[rbp+18]
       call      qword ptr [7FFD6E736E08]
       xor       edi,edi
       movzx     ecx,word ptr [rbx+0C]
       cmp       ecx,5C
       je        short M09_L06
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M09_L07
M09_L06:
       mov       edi,1
       mov       ecx,[rbp+20]
       mov       rdx,[rbp+28]
       mov       eax,[rbp+30]
       cmp       ecx,eax
       jae       near ptr M09_L15
       mov       eax,ecx
       mov       word ptr [rdx+rax*2],5C
       inc       ecx
       mov       [rbp+20],ecx
M09_L07:
       cmp       esi,edi
       jg        short M09_L13
M09_L08:
       lea       rcx,[rbp+18]
       call      qword ptr [7FFD6E2A5500]; System.Text.ValueStringBuilder.ToString()
       mov       r8,0A0D8E2E102C0
       cmp       [rbp],r8
       je        short M09_L09
       call      CORINFO_HELP_FAIL_FAST
M09_L09:
       nop
       lea       rsp,[rbp+38]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M09_L10:
       mov       eax,5C
M09_L11:
       mov       ecx,[rbp+20]
       mov       rdx,[rbp+28]
       mov       r8d,[rbp+30]
       cmp       ecx,r8d
       jae       short M09_L16
       mov       r8d,ecx
       mov       [rdx+r8*2],ax
       inc       ecx
       mov       [rbp+20],ecx
M09_L12:
       inc       edi
       cmp       esi,edi
       jle       short M09_L08
M09_L13:
       mov       ecx,edi
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M09_L14
       cmp       eax,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M09_L11
M09_L14:
       lea       eax,[rdi+1]
       cmp       esi,eax
       jle       short M09_L10
       lea       ecx,[rdi+1]
       cmp       ecx,esi
       jae       short M09_L17
       lea       ecx,[rdi+1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M09_L12
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       short M09_L12
       jmp       short M09_L10
M09_L15:
       lea       rcx,[rbp+18]
       mov       edx,5C
       call      qword ptr [7FFD6E5D7FC0]
       jmp       near ptr M09_L07
M09_L16:
       lea       rcx,[rbp+18]
       mov       edx,eax
       call      qword ptr [7FFD6E5D7FC0]
       jmp       short M09_L12
M09_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 451
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       ebx,edx
       mov       rcx,1DB7CC00C90
       mov       rdi,[rcx]
       lea       ecx,[rbx-1]
       or        ecx,0F
       xor       ebp,ebp
       lzcnt     ebp,ecx
       xor       ebp,1F
       add       ebp,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       short M10_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        short M10_L02
M10_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        short M10_L04
       mov       eax,[rcx+8]
       cmp       eax,ebp
       jbe       short M10_L04
       mov       eax,ebp
       shl       rax,4
       mov       r14,[rcx+rax+10]
       test      r14,r14
       je        short M10_L04
       xor       edx,edx
       mov       [rcx+rax+10],rdx
       cmp       byte ptr [rdi+9D],0
       jne       short M10_L03
M10_L01:
       mov       rax,r14
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M10_L02:
       mov       ecx,3
       call      qword ptr [7FFD6E5D4BA0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M10_L00
M10_L03:
       mov       rcx,r14
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       ebx,eax
       mov       r15d,[r14+8]
       cmp       [rsi],sil
       mov       rcx,rsi
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       [rsp+20],ebp
       mov       edx,ebx
       mov       r8d,r15d
       mov       rcx,rdi
       call      qword ptr [7FFD6E5DC048]
       jmp       short M10_L01
M10_L04:
       mov       rcx,[rsi+10]
       cmp       [rcx+8],ebp
       jbe       near ptr M10_L16
       mov       eax,ebp
       mov       rcx,[rcx+rax*8+10]
       test      rcx,rcx
       je        near ptr M10_L15
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFD6DE5B19C],0
       je        short M10_L05
       call      qword ptr [7FFD6E5DC060]
       mov       ebx,eax
       jmp       short M10_L07
M10_L05:
       mov       ecx,0A
       call      qword ptr [7FFD6E5DC078]
       mov       ebx,[rax+10]
       mov       ecx,0A
       call      qword ptr [7FFD6E5DC078]
       lea       ecx,[rbx-1]
       mov       [rax+10],ecx
       movzx     eax,bx
       test      eax,eax
       jne       short M10_L06
       call      qword ptr [7FFD6E5DC090]
       mov       ebx,eax
       jmp       short M10_L07
M10_L06:
       sar       ebx,10
M10_L07:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,ebx
       xor       edx,edx
       div       dword ptr [7FFD6DE5B190]
       mov       ebx,edx
       xor       r15d,r15d
       jmp       short M10_L11
M10_L08:
       cmp       ebx,[r14+8]
       jae       near ptr M10_L21
       mov       ecx,ebx
       mov       r13,[r14+rcx*8+10]
       cmp       [r13],r13b
       xor       r12d,r12d
       mov       rcx,r13
       call      qword ptr [7FFD6E44E628]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r13+8]
       mov       eax,[r13+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M10_L09
       mov       edx,eax
       mov       r12,[rcx+rdx*8+10]
       mov       edx,eax
       xor       r8d,r8d
       mov       [rcx+rdx*8+10],r8
       mov       [r13+10],eax
M10_L09:
       mov       rcx,r13
       call      qword ptr [7FFD6DF16820]; System.Threading.Monitor.Exit(System.Object)
       test      r12,r12
       jne       short M10_L12
       inc       ebx
       cmp       [r14+8],ebx
       jne       short M10_L10
       xor       ebx,ebx
M10_L10:
       inc       r15d
M10_L11:
       cmp       [r14+8],r15d
       jg        short M10_L08
       jmp       short M10_L13
M10_L12:
       mov       r14,r12
       jmp       short M10_L14
M10_L13:
       xor       r14d,r14d
M10_L14:
       test      r14,r14
       je        short M10_L15
       cmp       byte ptr [rdi+9D],0
       je        near ptr M10_L01
       mov       rcx,r14
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       ebx,eax
       mov       r15d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       [rsp+20],ebp
       mov       edx,ebx
       mov       r8d,r15d
       mov       rcx,rdi
       call      qword ptr [7FFD6E5DC048]
       jmp       near ptr M10_L01
M10_L15:
       mov       ecx,10
       shlx      ebx,ecx,ebp
       jmp       short M10_L18
M10_L16:
       test      ebx,ebx
       jne       short M10_L17
       mov       rcx,offset MT_System.Array+EmptyArray<System.Char>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1DB92C00328
       mov       rax,[rax]
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M10_L17:
       mov       ecx,ebx
       mov       rdx,21C11B26F28
       call      qword ptr [7FFD6E13DB00]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
M10_L18:
       cmp       ebx,400
       jge       short M10_L19
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M10_L20
M10_L19:
       mov       ecx,ebx
       xor       edx,edx
       call      qword ptr [7FFD6E4C7738]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M10_L20:
       cmp       byte ptr [rdi+9D],0
       je        near ptr M10_L01
       cmp       [r14],r14b
       mov       rcx,r14
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       ebx,eax
       mov       r15d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,ebx
       mov       r8d,r15d
       mov       rcx,rdi
       call      qword ptr [7FFD6E5DC048]
       mov       r15d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rsi+10]
       mov       edx,1
       mov       r8d,2
       cmp       [rcx+8],ebp
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rdi
       mov       edx,ebx
       mov       r8d,r15d
       call      qword ptr [7FFD6E5DC0A8]
       jmp       near ptr M10_L01
M10_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 814
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       r8d,eax
       ja        short M11_L00
       mov       rcx,[rcx]
       mov       r10d,r8d
       lea       rcx,[rcx+r10*2]
       sub       eax,r8d
       mov       [rdx],rcx
       mov       [rdx+8],eax
       mov       rax,rdx
       add       rsp,28
       ret
M11_L00:
       call      qword ptr [7FFDCD97F2C0]
       int       3
; Total bytes of code 46
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       cmp       byte ptr [rbx+14],0
       jne       short M12_L03
       test      rsi,rsi
       je        short M12_L02
       lea       r8,[rbx+18]
       mov       edx,[rbx+10]
       mov       ecx,[r8+8]
       cmp       edx,ecx
       ja        short M12_L00
       mov       r8,[r8]
       mov       eax,edx
       lea       rax,[r8+rax*2]
       sub       ecx,edx
       mov       edi,[rsi+8]
       cmp       edi,ecx
       ja        short M12_L01
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       mov       rcx,rax
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,7FFD6E6DC238
       call      CORINFO_HELP_COUNTPROFILE32
       add       [rbx+10],edi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M12_L00:
       call      qword ptr [7FFD6E087198]
       int       3
M12_L01:
       mov       rcx,7FFD6E6DC23C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L03
M12_L02:
       mov       rcx,7FFD6E6DC240
       call      CORINFO_HELP_COUNTPROFILE32
M12_L03:
       mov       rcx,7FFD6E6DC244
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       mov       rdx,rsi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFD6E5DC468]
; Total bytes of code 175
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       lea       r8,[rbx+18]
       mov       ecx,[rbx+10]
       mov       eax,[r8+8]
       cmp       ecx,eax
       ja        short M13_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M13_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M13_L00:
       call      qword ptr [7FFD6E087198]
       int       3
M13_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFD6E544B88]
; Total bytes of code 94
```
```assembly
; System.Guid.NewGuid()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-68],rcx
       mov       rcx,rbp
       mov       [rbp-58],rcx
       lea       rcx,[rbp-48]
       mov       rax,7FFD6E504438
       mov       [rbp-70],rax
       lea       rax,[M14_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFE4DD28980
       call      rax
M14_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFDCDE53B10],0
       je        short M14_L01
       call      qword ptr [7FFDCDE42648]; CORINFO_HELP_STOP_FOR_GC
M14_L01:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       mov       esi,eax
       test      esi,esi
       jne       short M14_L02
       mov       rcx,7FFD6E6DC28C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   xmm0,[rbp-48]
       vmovups   [rbx],xmm0
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M14_L02:
       mov       rcx,7FFD6E6DC288
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,esi
       call      qword ptr [7FFD6E5DC480]
       int       3
; Total bytes of code 210
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Guid, System.Private.CoreLib]](System.Guid, System.String)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       byte ptr [rbx+14],0
       jne       near ptr M15_L04
M15_L00:
       mov       rcx,offset MT_System.Guid
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       vmovups   xmm0,[rsi]
       vmovups   [rbp+8],xmm0
       lea       rcx,[rbx+18]
       mov       edx,[rbx+10]
       mov       r14d,[rcx+8]
       cmp       edx,r14d
       ja        near ptr M15_L06
       mov       rcx,[rcx]
       mov       eax,edx
       lea       r15,[rcx+rax*2]
       sub       r14d,edx
       test      rdi,rdi
       jne       near ptr M15_L03
       xor       r13d,r13d
       xor       r12d,r12d
M15_L01:
       mov       rcx,rbp
       mov       rdx,7FFD6E6DC3C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,rbp
       mov       [rsp+40],r15
       mov       [rsp+48],r14d
       mov       [rsp+30],r13
       mov       [rsp+38],r12d
       mov       rdx,[rbx]
       mov       [rsp+20],rdx
       lea       rdx,[rsp+40]
       lea       r9,[rsp+30]
       lea       r8,[rsp+50]
       mov       r11,7FFD6DE60B90
       call      qword ptr [r11]
       test      eax,eax
       je        short M15_L05
       mov       rcx,7FFD6E6DC4C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rsp+50]
       add       [rbx+10],eax
M15_L02:
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M15_L03:
       lea       r13,[rdi+0C]
       mov       r12d,[rdi+8]
       jmp       near ptr M15_L01
M15_L04:
       mov       rcx,7FFD6E6DC3B8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFD6E5DC498]
       jmp       short M15_L02
M15_L05:
       mov       rcx,7FFD6E6DC3BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       call      qword ptr [7FFD6E4CF5B8]
       jmp       near ptr M15_L00
M15_L06:
       call      qword ptr [7FFD6E087198]
       int       3
; Total bytes of code 320
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+48],rax
       mov       rbx,rcx
       lea       rsi,[rbx+18]
       mov       rcx,rsi
       mov       eax,[rbx+10]
       cmp       eax,[rcx+8]
       ja        near ptr M16_L16
       mov       rcx,[rcx]
       mov       [rsp+48],rcx
       mov       [rsp+50],eax
       lea       rcx,[rsp+48]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rdi,rax
       mov       rbp,[rbx+8]
       xor       ecx,ecx
       mov       [rbx+8],rcx
       mov       [rsi],rcx
       mov       [rsi+8],rcx
       mov       [rbx+10],ecx
       test      rbp,rbp
       je        near ptr M16_L03
       mov       rcx,1DB7CC00C88
       mov       rbx,[rcx]
       mov       ecx,[rbp+8]
       dec       ecx
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M16_L17
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M16_L17
M16_L00:
       mov       rax,[rax+10]
       test      rax,rax
       je        near ptr M16_L18
M16_L01:
       xor       r14d,r14d
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       short M16_L02
       mov       r14d,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       [rbp+8],ecx
       jne       near ptr M16_L19
       mov       ecx,esi
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       jne       short M16_L04
M16_L02:
       mov       rcx,1DB7CC00C90
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       jne       near ptr M16_L29
M16_L03:
       mov       rax,rdi
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M16_L04:
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M16_L32
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       je        near ptr M16_L20
M16_L05:
       mov       r15,[rax+8]
       test      byte ptr [7FFD6E6D2D88],1
       je        near ptr M16_L21
M16_L06:
       cmp       byte ptr [7FFD6DE5B19C],0
       je        near ptr M16_L22
       call      qword ptr [7FFD6E5DC060]
       mov       r13d,eax
M16_L07:
       test      byte ptr [7FFD6E6D2C18],1
       je        near ptr M16_L24
M16_L08:
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFD6DE5B190]
       mov       r13d,edx
       mov       eax,[r15+8]
       mov       [rsp+44],eax
       test      eax,eax
       jle       near ptr M16_L28
       mov       [rsp+40],eax
M16_L09:
       cmp       r13d,eax
       jae       near ptr M16_L32
       mov       ecx,r13d
       mov       r8,[r15+rcx*8+10]
       mov       [rsp+38],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rsp+60],r10d
       mov       rcx,r8
       call      00007FFDCDB9DBB0
       test      eax,eax
       jne       short M16_L10
       mov       rcx,[rsp+38]
       call      qword ptr [7FFD6E5D4570]
M16_L10:
       mov       rax,[rsp+38]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+5C],r8d
       cmp       [rcx+8],r8d
       jbe       short M16_L12
       test      r8d,r8d
       je        short M16_L15
M16_L11:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+5C]
       inc       ecx
       mov       rax,[rsp+38]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+60],1
M16_L12:
       mov       rcx,rax
       call      00007FFDCDB9DAD0
       test      eax,eax
       jne       near ptr M16_L25
M16_L13:
       cmp       dword ptr [rsp+60],0
       je        near ptr M16_L26
       mov       r15d,1
M16_L14:
       jmp       near ptr M16_L02
M16_L15:
       xor       edx,edx
       mov       [rax+14],edx
       jmp       short M16_L11
M16_L16:
       call      qword ptr [7FFD6E087198]
       int       3
M16_L17:
       mov       ecx,3
       call      qword ptr [7FFD6E5D4BA0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M16_L00
M16_L18:
       mov       rcx,rbx
       call      qword ptr [7FFD6E13CE88]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       jmp       near ptr M16_L01
M16_L19:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFD6E5DC6A8]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFD6E2A6340]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M16_L20:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFD6E5DC6C0]
       jmp       near ptr M16_L05
M16_L21:
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M16_L06
M16_L22:
       mov       ecx,0A
       call      qword ptr [7FFD6E5DC078]
       mov       r13d,[rax+10]
       mov       ecx,0A
       call      qword ptr [7FFD6E5DC078]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M16_L23
       call      qword ptr [7FFD6E5DC090]
       mov       r13d,eax
       jmp       near ptr M16_L07
M16_L23:
       sar       r13d,10
       jmp       near ptr M16_L07
M16_L24:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M16_L08
M16_L25:
       mov       ecx,eax
       mov       rdx,[rsp+38]
       call      qword ptr [7FFD6E5D4498]
       jmp       near ptr M16_L13
M16_L26:
       inc       r13d
       mov       ecx,[rsp+44]
       cmp       ecx,r13d
       jne       short M16_L27
       xor       r13d,r13d
M16_L27:
       mov       edx,[rsp+40]
       dec       edx
       mov       [rsp+40],edx
       mov       eax,ecx
       jne       near ptr M16_L09
M16_L28:
       xor       r15d,r15d
       jmp       near ptr M16_L14
M16_L29:
       cmp       dword ptr [rbp+8],0
       je        near ptr M16_L03
       mov       rcx,rbp
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       eax,[rbp+8]
       mov       [rsp+64],eax
       mov       rcx,rbx
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rsp+64]
       mov       edx,3
       call      qword ptr [7FFD6E5D4E10]
       test      r15d,r14d
       jne       near ptr M16_L03
       mov       rcx,rbp
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       ebp,[rbp+8]
       mov       rcx,rbx
       call      qword ptr [7FFD6E35DA88]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r14d,r14d
       jne       short M16_L30
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M16_L31
M16_L30:
       mov       ecx,esi
       xor       edx,edx
M16_L31:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,ebp
       call      qword ptr [7FFD6E5DC6D8]
       jmp       near ptr M16_L03
M16_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1042
```
```assembly
; System.IO.Path.Combine(System.String, System.String)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       mov       [rsp+50],rax
       mov       rsi,rcx
       mov       rbx,rdx
       test      rsi,rsi
       je        near ptr M17_L06
       test      rbx,rbx
       je        near ptr M17_L07
       cmp       dword ptr [rsi+8],0
       je        near ptr M17_L04
       cmp       dword ptr [rbx+8],0
       je        near ptr M17_L03
       lea       rcx,[rbx+0C]
       mov       eax,[rbx+8]
       mov       [rsp+48],rcx
       mov       [rsp+50],eax
       lea       rcx,[rsp+48]
       call      qword ptr [7FFD6E4CF7B0]; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       near ptr M17_L04
       lea       rdi,[rsi+0C]
       mov       esi,[rsi+8]
       lea       rbp,[rbx+0C]
       mov       ebx,[rbx+8]
       lea       ecx,[rsi-1]
       movzx     ecx,word ptr [rdi+rcx*2]
       cmp       ecx,5C
       je        short M17_L02
       cmp       ecx,2F
       je        short M17_L02
       movzx     ecx,word ptr [rbp]
       cmp       ecx,5C
       je        near ptr M17_L08
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M17_L00:
       test      ecx,ecx
       jne       short M17_L02
       mov       rcx,21C11B281EC
       mov       [rsp+48],rdi
       mov       [rsp+50],esi
       mov       [rsp+38],rcx
       mov       dword ptr [rsp+40],1
       mov       [rsp+28],rbp
       mov       [rsp+30],ebx
       lea       rcx,[rsp+48]
       lea       rdx,[rsp+38]
       lea       r8,[rsp+28]
       call      qword ptr [7FFD6E5470A8]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
M17_L01:
       jmp       short M17_L05
M17_L02:
       mov       [rsp+48],rdi
       mov       [rsp+50],esi
       mov       [rsp+38],rbp
       mov       [rsp+40],ebx
       lea       rcx,[rsp+48]
       lea       rdx,[rsp+38]
       call      qword ptr [7FFD6E2ADC38]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       jmp       short M17_L01
M17_L03:
       mov       rax,rsi
       jmp       short M17_L05
M17_L04:
       mov       rax,rbx
M17_L05:
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M17_L06:
       mov       ecx,1C47E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rcx,rax
       call      qword ptr [7FFD6E5D4480]
       int       3
M17_L07:
       mov       ecx,1C48A
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rcx,rax
       call      qword ptr [7FFD6E5D4480]
       int       3
M17_L08:
       mov       ecx,1
       jmp       near ptr M17_L00
; Total bytes of code 355
```
```assembly
; System.IO.File.WriteAllText(System.String, System.String, System.Text.Encoding)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       r9,r8
       test      rbx,rbx
       je        short M18_L02
       cmp       dword ptr [rbx+8],0
       je        short M18_L02
       test      r9,r9
       je        short M18_L03
       test      rdx,rdx
       jne       short M18_L01
       xor       r8d,r8d
       xor       ecx,ecx
M18_L00:
       mov       [rsp+20],r8
       mov       [rsp+28],ecx
       lea       r8,[rsp+20]
       mov       rcx,rbx
       mov       edx,2
       call      qword ptr [7FFD6E547360]; System.IO.File.WriteToFile(System.String, System.IO.FileMode, System.ReadOnlySpan`1<Char>, System.Text.Encoding)
       nop
       add       rsp,30
       pop       rbx
       ret
M18_L01:
       lea       r8,[rdx+0C]
       mov       ecx,[rdx+8]
       jmp       short M18_L00
M18_L02:
       mov       ecx,1AC3E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E5D7C00]
       int       3
M18_L03:
       mov       ecx,1C2B0
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rcx,rax
       call      qword ptr [7FFD6E5D4480]
       int       3
; Total bytes of code 153
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M19_L00
       add       rsp,28
       ret
M19_L00:
       call      qword ptr [7FFDCD991910]
       int       3
; Total bytes of code 20
```
```assembly
; System.IO.FileInfo.get_Exists()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,2C0
       vzeroupper
       lea       rbp,[rsp+2F0]
       xor       eax,eax
       mov       [rbp-2C8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-2C0],ymm4
       mov       [rbp-2A0],rax
       mov       rax,0A0D8E2E102C0
       mov       [rbp-38],rax
       mov       rbx,rcx
       cmp       dword ptr [rbx+28],0FFFFFFFF
       jne       near ptr M20_L15
       mov       rsi,[rbx+8]
       lea       rdi,[rbx+30]
       xor       r14d,r14d
       test      rsi,rsi
       je        short M20_L01
       cmp       dword ptr [rsi+8],0
       je        short M20_L01
       mov       r15d,[rsi+8]
       dec       r15d
       cmp       r15d,[rsi+8]
       jae       near ptr M20_L21
       mov       ecx,r15d
       movzx     ecx,word ptr [rsi+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M20_L19
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M20_L00:
       test      ecx,ecx
       jne       near ptr M20_L20
M20_L01:
       mov       r15,rsi
M20_L02:
       xor       ecx,ecx
       mov       [rbp-298],rcx
       mov       [rbp-294],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-294]
       mov       ecx,1
       call      00007FFD6DF08D08
       mov       esi,eax
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
       test      esi,esi
       setne     cl
       movzx     ecx,cl
       mov       [rbp-298],cl
       movzx     ecx,byte ptr [rbp-298]
       mov       [rbp-2B4],cl
       mov       ecx,[rbp-294]
       mov       [rbp-2B8],ecx
       test      r15,r15
       je        short M20_L03
       mov       ecx,[r15+8]
       cmp       ecx,104
       jge       near ptr M20_L07
       test      ecx,ecx
       je        short M20_L03
       dec       ecx
       movzx     ecx,word ptr [r15+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M20_L07
       cmp       ecx,2E
       je        short M20_L07
M20_L03:
       mov       rax,r15
M20_L04:
       mov       [rbp-2A0],rdi
       mov       rsi,rdi
       test      rax,rax
       je        short M20_L06
       add       rax,0C
       mov       r13,rax
M20_L05:
       mov       [rbp-2A8],r13
       xor       ecx,ecx
       call      00007FFD6DF08CF0
       mov       rcx,r13
       mov       r8,rsi
       xor       edx,edx
       call      00007FFD6DF08F48
       mov       esi,eax
       call      00007FFD6DF08D20
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2A8],rax
       mov       [rbp-2A0],rax
       call      00007FFDCDB91B60
       test      esi,esi
       jne       near ptr M20_L11
       call      00007FFDCDB91B40
       mov       r14d,eax
       mov       ecx,r14d
       call      qword ptr [7FFD6E4CF810]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M20_L11
       jmp       short M20_L08
M20_L06:
       xor       r13d,r13d
       jmp       short M20_L05
M20_L07:
       mov       rcx,r15
       call      qword ptr [7FFD6E4CF888]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       jmp       near ptr M20_L04
M20_L08:
       lea       rcx,[rbp-288]
       mov       edx,250
       call      qword ptr [7FFD6DF157E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-288]
       mov       rcx,r15
       call      qword ptr [7FFD6E5D4FA8]
       mov       [rbp-2D0],rax
       mov       rcx,[rbp-2D0]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E0103A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M20_L09
       call      00007FFDCDB91B40
       mov       r14d,eax
       jmp       short M20_L10
M20_L09:
       xor       r14d,r14d
       lea       rdx,[rbp-288]
       mov       rcx,rdi
       call      qword ptr [7FFD6E5D4FC0]
       nop
M20_L10:
       mov       rcx,[rbp-2D0]
       mov       edx,1
       call      qword ptr [7FFD6DF1C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-2D0]
       call      qword ptr [7FFD6DF17AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M20_L11:
       cmp       byte ptr [rbp-2B4],0
       je        short M20_L12
       xor       ecx,ecx
       mov       [rbp-2B0],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-2B0]
       mov       ecx,[rbp-2B8]
       call      00007FFD6DF08D08
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
M20_L12:
       test      r14d,r14d
       jne       short M20_L17
M20_L13:
       mov       eax,r14d
M20_L14:
       mov       [rbx+28],eax
M20_L15:
       cmp       dword ptr [rbx+28],0
       jne       near ptr M20_L23
       mov       eax,[rbx+30]
       cmp       eax,0FFFFFFFF
       je        near ptr M20_L23
       test      al,10
       sete      al
       movzx     eax,al
M20_L16:
       mov       [rbp-28C],eax
       jmp       short M20_L24
M20_L17:
       lea       eax,[r14-2]
       cmp       eax,1
       ja        short M20_L22
M20_L18:
       mov       dword ptr [rdi],0FFFFFFFF
       xor       eax,eax
       jmp       short M20_L14
M20_L19:
       mov       ecx,1
       jmp       near ptr M20_L00
M20_L20:
       lea       rcx,[rsi+0C]
       mov       r13d,[rsi+8]
       mov       [rbp-2C8],rcx
       mov       [rbp-2C0],r13d
       lea       rcx,[rbp-2C8]
       call      qword ptr [7FFD6E4CF840]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r13d
       je        near ptr M20_L01
       mov       r8d,r15d
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD6E08F450]; System.String.Substring(Int32, Int32)
       mov       r15,rax
       jmp       near ptr M20_L02
M20_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M20_L22:
       cmp       r14d,15
       jne       near ptr M20_L13
       jmp       short M20_L18
M20_L23:
       xor       eax,eax
       jmp       short M20_L16
M20_L24:
       mov       eax,[rbp-28C]
       mov       r8,0A0D8E2E102C0
       cmp       [rbp-38],r8
       je        short M20_L25
       call      CORINFO_HELP_FAIL_FAST
M20_L25:
       nop
       add       rsp,2C0
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp-2D0],0
       je        short M20_L26
       mov       rcx,[rbp-2D0]
       mov       edx,1
       call      qword ptr [7FFD6DF1C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-2D0]
       call      qword ptr [7FFD6DF17AE0]; System.GC.SuppressFinalize(System.Object)
M20_L26:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-2B4],0
       je        short M20_L27
       xor       ecx,ecx
       mov       [rbp-2B0],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-2B0]
       mov       ecx,[rbp-2B8]
       call      00007FFD6DF08D08
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
M20_L27:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       xor       eax,eax
       mov       [rbp-28C],eax
       lea       rax,[M20_L24]
       add       rsp,28
       ret
; Total bytes of code 964
```
```assembly
; System.IO.File.Move(System.String, System.String, Boolean)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,r8d
       test      rbx,rbx
       je        short M21_L00
       cmp       dword ptr [rbx+8],0
       je        short M21_L00
       test      rsi,rsi
       je        short M21_L01
       cmp       dword ptr [rsi+8],0
       je        short M21_L01
       mov       rcx,rbx
       call      qword ptr [7FFD6E13F150]; System.IO.Path.GetFullPath(System.String)
       mov       rbx,rax
       mov       rcx,rsi
       call      qword ptr [7FFD6E13F150]; System.IO.Path.GetFullPath(System.String)
       mov       rsi,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E13F228]; System.IO.FileSystem.FileExists(System.String)
       test      eax,eax
       je        short M21_L02
       movzx     r8d,dil
       mov       rcx,rbx
       mov       rdx,rsi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFD6E547558]; System.IO.FileSystem.MoveFile(System.String, System.String, Boolean)
M21_L00:
       mov       ecx,1C39E
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E5D7C00]
       int       3
M21_L01:
       mov       ecx,1C3BC
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFD6E5D7C00]
       int       3
M21_L02:
       mov       rcx,offset MT_System.IO.FileNotFoundException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFD6E5DCC60]
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [7FFD6E5DC828]
       mov       rdx,rax
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFD6E5DCC78]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 226
```
```assembly
; System.IO.FileSystemInfo.Refresh()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,318
       vzeroupper
       lea       rbp,[rsp+350]
       xor       eax,eax
       mov       [rbp-308],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-300],ymm4
       vmovdqu   ymmword ptr [rbp-2E0],ymm4
       vmovdqu   ymmword ptr [rbp-2C0],ymm4
       mov       rax,0A0D8E2E102C0
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-2F0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-2D8],rcx
       mov       rcx,rbp
       mov       [rbp-2C8],rcx
       mov       [rbp-328],rbx
       mov       byte ptr [rbx+2C],0
       mov       rdi,[rbx+8]
       lea       r14,[rbx+30]
       mov       [rbp-310],r14
       xor       r15d,r15d
       test      rdi,rdi
       je        short M22_L01
       cmp       dword ptr [rdi+8],0
       je        short M22_L01
       mov       r13d,[rdi+8]
       dec       r13d
       cmp       r13d,[rdi+8]
       jae       near ptr M22_L25
       mov       ecx,r13d
       movzx     ecx,word ptr [rdi+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M22_L21
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M22_L00:
       test      ecx,ecx
       jne       near ptr M22_L22
M22_L01:
       mov       [rbp-320],rdi
M22_L02:
       xor       ecx,ecx
       mov       [rbp-2A0],rcx
       mov       [rbp-29C],ecx
       mov       rax,7FFE4EB35DA0
       call      rax
       lea       rdx,[rbp-29C]
       mov       ecx,1
       mov       rax,7FFE4EB3C0E0
       call      rax
       mov       ebx,eax
       mov       rax,7FFE4EB35CE0
       call      rax
       mov       ecx,eax
       call      00007FFDCDB91B60
       test      ebx,ebx
       setne     al
       movzx     eax,al
       mov       [rbp-2A0],al
       movzx     eax,byte ptr [rbp-2A0]
       mov       [rbp-2F4],al
       mov       eax,[rbp-29C]
       mov       [rbp-2F8],eax
       cmp       dword ptr [7FFDCDE53B10],0
       jne       near ptr M22_L23
M22_L03:
       mov       r13,[rbp-320]
       test      r13,r13
       je        short M22_L04
       mov       ecx,[r13+8]
       cmp       ecx,104
       jge       near ptr M22_L10
       test      ecx,ecx
       je        short M22_L04
       dec       ecx
       movzx     ecx,word ptr [r13+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M22_L10
       cmp       ecx,2E
       je        near ptr M22_L10
M22_L04:
       mov       [rbp-320],r13
       mov       rax,r13
M22_L05:
       mov       r14,[rbp-310]
       mov       [rbp-2A8],r14
       mov       rbx,r14
       test      rax,rax
       je        near ptr M22_L09
       add       rax,0C
       mov       rdi,rax
M22_L06:
       mov       [rbp-2B0],rdi
       xor       ecx,ecx
       mov       rax,7FFE4EB35DA0
       call      rax
       mov       rcx,rdi
       mov       r8,rbx
       xor       edx,edx
       mov       rax,7FFD6E00B230
       mov       [rbp-2E0],rax
       lea       rax,[M22_L07]
       mov       [rbp-2D0],rax
       lea       rax,[rbp-2F0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFE4EB45350
       call      rax
M22_L07:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFDCDE53B10],0
       je        short M22_L08
       call      qword ptr [7FFDCDE42648]; CORINFO_HELP_STOP_FOR_GC
M22_L08:
       mov       rcx,[rbp-2E8]
       mov       [rsi+8],rcx
       mov       ebx,eax
       mov       rax,7FFE4EB35CE0
       call      rax
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2B0],rax
       mov       [rbp-2A8],rax
       call      00007FFDCDB91B60
       test      ebx,ebx
       jne       near ptr M22_L14
       call      00007FFDCDB91B40
       mov       r15d,eax
       mov       ecx,r15d
       call      qword ptr [7FFD6E4CF810]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M22_L14
       jmp       short M22_L11
M22_L09:
       xor       edi,edi
       jmp       near ptr M22_L06
M22_L10:
       mov       rcx,r13
       call      qword ptr [7FFD6E4CF888]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       mov       [rbp-320],r13
       jmp       near ptr M22_L05
M22_L11:
       lea       rcx,[rbp-290]
       mov       edx,250
       call      qword ptr [7FFD6DF157E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-320]
       call      qword ptr [7FFD6E5D4FA8]
       mov       [rbp-318],rax
       mov       rcx,[rbp-318]
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E0103A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M22_L12
       call      00007FFDCDB91B40
       mov       r15d,eax
       jmp       short M22_L13
M22_L12:
       xor       r15d,r15d
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-310]
       call      qword ptr [7FFD6E5D4FC0]
       nop
M22_L13:
       mov       rcx,[rbp-318]
       mov       edx,1
       call      qword ptr [7FFD6DF1C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-318]
       call      qword ptr [7FFD6DF17AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M22_L14:
       cmp       byte ptr [rbp-2F4],0
       je        short M22_L15
       xor       ecx,ecx
       mov       [rbp-2B8],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-2B8]
       mov       ecx,[rbp-2F8]
       call      00007FFD6DF08D08
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
M22_L15:
       test      r15d,r15d
       jne       short M22_L19
M22_L16:
       mov       eax,r15d
M22_L17:
       mov       rbx,[rbp-328]
       mov       [rbx+28],eax
       mov       r8,0A0D8E2E102C0
       cmp       [rbp-40],r8
       je        short M22_L18
       call      CORINFO_HELP_FAIL_FAST
M22_L18:
       nop
       add       rsp,318
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M22_L19:
       lea       eax,[r15-2]
       cmp       eax,1
       ja        short M22_L24
M22_L20:
       mov       r14,[rbp-310]
       mov       dword ptr [r14],0FFFFFFFF
       xor       eax,eax
       jmp       short M22_L17
M22_L21:
       mov       ecx,1
       jmp       near ptr M22_L00
M22_L22:
       lea       rcx,[rdi+0C]
       mov       r12d,[rdi+8]
       mov       [rbp-308],rcx
       mov       [rbp-300],r12d
       lea       rcx,[rbp-308]
       call      qword ptr [7FFD6E4CF840]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r12d
       je        near ptr M22_L01
       mov       r8d,r13d
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFD6E08F450]; System.String.Substring(Int32, Int32)
       mov       r13,rax
       mov       [rbp-320],r13
       jmp       near ptr M22_L02
M22_L23:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M22_L03
M22_L24:
       cmp       r15d,15
       jne       near ptr M22_L16
       jmp       short M22_L20
M22_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp-318],0
       je        short M22_L26
       mov       rcx,[rbp-318]
       mov       edx,1
       call      qword ptr [7FFD6DF1C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-318]
       call      qword ptr [7FFD6DF17AE0]; System.GC.SuppressFinalize(System.Object)
M22_L26:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-2F4],0
       je        short M22_L27
       xor       ecx,ecx
       mov       [rbp-2B8],ecx
       call      00007FFD6DF08CF0
       lea       rdx,[rbp-2B8]
       mov       ecx,[rbp-2F8]
       call      00007FFD6DF08D08
       call      00007FFD6DF08D20
       mov       ecx,eax
       call      00007FFDCDB91B60
M22_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 1158
```
```assembly
; System.IO.File.Exists(System.String)
       push      rbp
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+50]
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M23_L04
       cmp       dword ptr [rbx+8],0
       je        near ptr M23_L06
       mov       rcx,rbx
       call      qword ptr [7FFD6E13F150]; System.IO.Path.GetFullPath(System.String)
       mov       rbx,rax
       mov       ecx,[rbx+8]
       test      ecx,ecx
       jle       short M23_L00
       dec       ecx
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M23_L03
       cmp       ecx,2F
       je        short M23_L03
       mov       rcx,7FFD6E6FADC0
       call      CORINFO_HELP_COUNTPROFILE32
M23_L00:
       mov       rcx,7FFD6E6FADC4
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-30],ymm0
       vmovdqu   xmmword ptr [rbp-1C],xmm0
       lea       rdx,[rbp-30]
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFD6E13F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       je        short M23_L05
M23_L01:
       xor       ebx,ebx
M23_L02:
       jmp       short M23_L07
M23_L03:
       mov       rcx,7FFD6E6FADBC
       call      CORINFO_HELP_COUNTPROFILE32
M23_L04:
       xor       ebx,ebx
       jmp       short M23_L07
M23_L05:
       mov       ecx,[rbp-30]
       cmp       ecx,0FFFFFFFF
       je        short M23_L01
       test      cl,10
       sete      bl
       movzx     ebx,bl
       jmp       short M23_L02
M23_L06:
       mov       rcx,7FFD6E6FADB8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M23_L04
M23_L07:
       mov       rcx,7FFD6E6FADD4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       add       rsp,48
       pop       rbx
       pop       rbp
       ret
M23_L08:
       mov       rcx,7FFD6E6FADD0
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       add       rsp,48
       pop       rbx
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,7FFD6E6FADC8
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rax,[M23_L08]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rcx,7FFD6E6FADCC
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rax,[M23_L08]
       add       rsp,28
       ret
       sub       rsp,28
       lea       rax,[M23_L08]
       add       rsp,28
       ret
; Total bytes of code 321
```
```assembly
; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       xor       eax,eax
       mov       [rbp-10],rax
       cmp       qword ptr [rbp-10],0
       jne       short M24_L00
       mov       rcx,7FFD6E6FAE08
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       rdx,[rax]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFD6E547660]; BenchmarkDotNet.Engines.Consumer.Consume(System.Object)
       nop
       add       rsp,40
       pop       rbp
       ret
M24_L00:
       mov       rcx,7FFD6E6FAE0C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M24_L01
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M24_L02
M24_L01:
       mov       rcx,[rbp+18]
       mov       rdx,7FFD6E56AF00
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M24_L02:
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+20]
       call      qword ptr [7FFD6E547618]
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 177
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M25_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M25_L01
       test      rsi,rsi
       je        short M25_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M25_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M25_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFDCDB94D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M25_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M25_L01:
       test      rsi,rsi
       je        short M25_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M25_L03
M25_L02:
       mov       rax,21C11B20008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M25_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M25_L04:
       call      qword ptr [7FFD6E5D4E40]
       int       3
; Total bytes of code 244
```

