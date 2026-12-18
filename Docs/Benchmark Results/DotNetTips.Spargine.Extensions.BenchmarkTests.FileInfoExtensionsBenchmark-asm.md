## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.ReadAllTextSafeAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFAB582E730]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB582E718]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<ReadAllTextSafeAsync>d__10, DotNetTips.Spargine.Extensions.BenchmarkTests]](<ReadAllTextSafeAsync>d__10 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB582E748]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult(System.Threading.Tasks.Task)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB5826D90]; System.Threading.Tasks.Task.GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFAB5826DA8]; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<ReadAllTextSafeAsync>d__10, DotNetTips.Spargine.Extensions.BenchmarkTests]](<ReadAllTextSafeAsync>d__10 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFAB582E760]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<ReadAllTextSafeAsync>d__10, DotNetTips.Spargine.Extensions.BenchmarkTests]](<ReadAllTextSafeAsync>d__10 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFAB5AC1338
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFAB5AC133C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFAB5AC1338
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB5AA49D8]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task.GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       mov       rcx,[rcx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L00
       ret
M06_L00:
       xor       edx,edx
       jmp       qword ptr [7FFAB58D5AD0]; System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(System.Threading.Tasks.Task, System.Threading.Tasks.ConfigureAwaitOptions)
; Total bytes of code 29
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.CreateTempFileThenMove()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0E8
       lea       rbp,[rsp+120]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0D0],ymm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L43
       mov       rcx,1D163000220
       mov       rdi,[rcx]
       mov       r14,[rsi+8]
       test      r14,r14
       je        near ptr M00_L45
       lea       rcx,[r14+0C]
       mov       r15d,[r14+8]
       mov       eax,r15d
       test      eax,eax
       je        near ptr M00_L45
       xor       edx,edx
M00_L00:
       cmp       word ptr [rcx+rdx*2],20
       je        near ptr M00_L44
       lea       r13,[r14+0C]
       mov       r12d,r15d
       mov       rax,r13
       mov       [rbp-0F0],rax
       mov       edx,r12d
       mov       [rbp-0BC],edx
       xor       r8d,r8d
       mov       [rbp-74],r8d
       cmp       edx,4
       jl        short M00_L01
       cmp       word ptr [rax],5C
       je        near ptr M00_L46
M00_L01:
       cmp       edx,4
       jl        short M00_L03
M00_L02:
       movzx     r10d,word ptr [rax]
       cmp       r10d,5C
       je        near ptr M00_L09
       cmp       r10d,2F
       je        near ptr M00_L09
M00_L03:
       xor       r10d,r10d
M00_L04:
       mov       [rbp-78],r10d
       test      r10d,r10d
       jne       near ptr M00_L50
       xor       r9d,r9d
M00_L05:
       movzx     ecx,r9b
       mov       r10d,[rbp-78]
       test      r10d,r10d
       sete      r9b
       movzx     r9d,r9b
       or        r9d,ecx
       je        short M00_L06
       test      edx,edx
       jle       short M00_L06
       movzx     r9d,word ptr [rax]
       cmp       r9d,5C
       je        near ptr M00_L13
       cmp       r9d,2F
       je        near ptr M00_L13
M00_L06:
       test      r10d,r10d
       jne       near ptr M00_L51
       cmp       r12d,2
       jl        short M00_L08
       cmp       r12d,1
       jbe       near ptr M00_L81
       cmp       word ptr [r13+2],3A
       jne       short M00_L08
       movzx     edx,word ptr [r13]
       or        edx,20
       add       edx,0FFFFFF9F
       cmp       edx,19
       ja        short M00_L08
       mov       r8d,2
       cmp       r12d,2
       jle       near ptr M00_L60
       cmp       r12d,2
       jbe       near ptr M00_L81
       movzx     ecx,word ptr [r13+4]
       cmp       ecx,5C
       je        short M00_L07
       cmp       ecx,2F
       jne       near ptr M00_L59
M00_L07:
       inc       r8d
       mov       [rbp-74],r8d
M00_L08:
       mov       r8d,[rbp-74]
       mov       ecx,r8d
       mov       eax,r12d
       cmp       eax,ecx
       jg        near ptr M00_L22
       mov       r13d,0FFFFFFFF
       jmp       near ptr M00_L27
M00_L09:
       movzx     ecx,word ptr [rax+2]
       cmp       ecx,5C
       je        short M00_L10
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L03
M00_L10:
       cmp       word ptr [rax+4],2E
       je        short M00_L11
       cmp       word ptr [rax+4],3F
       jne       near ptr M00_L03
M00_L11:
       movzx     ecx,word ptr [rax+6]
       cmp       ecx,5C
       je        near ptr M00_L48
       cmp       ecx,2F
       sete      r10b
       movzx     r10d,r10b
M00_L12:
       jmp       near ptr M00_L04
M00_L13:
       test      ecx,ecx
       jne       short M00_L16
       cmp       edx,1
       jle       short M00_L15
       movzx     r8d,word ptr [rax+2]
       cmp       r8d,5C
       je        short M00_L14
       cmp       r8d,2F
       sete      r10b
       movzx     r10d,r10b
       test      r10d,r10d
       je        short M00_L15
M00_L14:
       mov       r8d,2
       jmp       short M00_L17
M00_L15:
       mov       r8d,1
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L16:
       mov       r8d,8
M00_L17:
       mov       ecx,r8d
       mov       eax,2
       jmp       short M00_L19
M00_L18:
       inc       ecx
M00_L19:
       cmp       ecx,edx
       jge       short M00_L21
       mov       r8d,ecx
       movzx     r8d,word ptr [r13+r8*2]
       cmp       r8d,5C
       je        short M00_L20
       cmp       r8d,2F
       sete      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        short M00_L18
M00_L20:
       dec       eax
       test      eax,eax
       jg        short M00_L18
       mov       [rbp-74],ecx
       jmp       near ptr M00_L08
M00_L21:
       mov       [rbp-74],ecx
       jmp       near ptr M00_L08
M00_L22:
       dec       eax
       cmp       eax,r12d
       jae       near ptr M00_L81
       mov       edx,eax
       movzx     edx,word ptr [r13+rdx*2]
       cmp       edx,5C
       je        short M00_L23
       cmp       edx,2F
       je        short M00_L23
       cmp       eax,ecx
       jg        short M00_L22
M00_L23:
       cmp       eax,ecx
       jle       short M00_L26
M00_L24:
       lea       edx,[rax-1]
       cmp       edx,r12d
       jae       near ptr M00_L81
       lea       edx,[rax-1]
       movzx     edx,word ptr [r13+rdx*2]
       cmp       edx,5C
       je        short M00_L25
       cmp       edx,2F
       jne       short M00_L26
M00_L25:
       dec       eax
       cmp       eax,ecx
       jg        short M00_L24
M00_L26:
       mov       r13d,eax
M00_L27:
       test      r13d,r13d
       jl        near ptr M00_L45
       cmp       r15d,r13d
       jb        near ptr M00_L37
       test      r13d,r13d
       je        short M00_L29
       cmp       r15d,r13d
       je        short M00_L28
       mov       r15d,r13d
       movsxd    rcx,r13d
       call      qword ptr [7FFAB51E6670]; System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       cmp       [r13],r13b
       lea       rcx,[r13+0C]
       lea       rdx,[r14+0C]
       lea       r8,[r15+r15]
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,r13
       jmp       short M00_L30
M00_L28:
       mov       rcx,r14
       jmp       short M00_L30
M00_L29:
       mov       rcx,211F7FE0008
M00_L30:
       call      qword ptr [7FFAB58072A0]; System.IO.PathInternal.NormalizeDirectorySeparators(System.String)
       mov       r14,rax
M00_L31:
       test      r14,r14
       je        near ptr M00_L61
       mov       rcx,offset MT_System.IO.DirectoryInfo
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       dword ptr [r15+28],0FFFFFFFF
       mov       rcx,r14
       call      qword ptr [7FFAB540F150]; System.IO.Path.GetFullPath(System.String)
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
M00_L32:
       test      r15,r15
       je        near ptr M00_L62
       mov       rcx,[r15+8]
       xor       edx,edx
       call      qword ptr [7FFAB578F888]; System.IO.FileSystem.CreateDirectory(System.String, Byte[])
       mov       byte ptr [r15+2C],0
       mov       dword ptr [r15+28],0FFFFFFFF
       mov       r14,[r15+8]
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,1D163000C88
       mov       r15,[rcx]
       mov       rcx,1D163000C90
       mov       r13,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L63
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L63
M00_L33:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L65
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L65
       cmp       eax,4
       jbe       near ptr M00_L81
       mov       r12,[rcx+50]
       test      r12,r12
       je        near ptr M00_L65
       cmp       eax,4
       jbe       near ptr M00_L81
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L64
M00_L34:
       mov       [rbp-58],r12
       test      r12,r12
       je        near ptr M00_L79
       lea       rcx,[r12+10]
       mov       edx,[r12+8]
M00_L35:
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       xor       ecx,ecx
       mov       [rbp-50],ecx
       mov       byte ptr [rbp-4C],0
       lea       rcx,[rbp-48]
       lea       rdx,[rbp-0B0]
       mov       r8d,[rbp-50]
       call      qword ptr [7FFAB561D590]; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       lea       rdx,[rbp-0B0]
       mov       rcx,211F7FE0658
       call      qword ptr [7FFAB59E69E8]
       test      eax,eax
       je        near ptr M00_L80
       mov       ecx,[rbp-50]
       inc       ecx
       mov       [rbp-50],ecx
M00_L36:
       mov       rcx,rsi
       call      qword ptr [7FFAB55D1FE0]; Precode of System.IO.FileInfo.get_Name()
       mov       rdx,rax
       lea       rcx,[rbp-60]
       call      qword ptr [7FFAB540E4C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-60]
       mov       rdx,211F7FE0658
       call      qword ptr [7FFAB5404E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-70]
       call      qword ptr [7FFAB556E820]; System.Guid.NewGuid()
       lea       rcx,[rbp-60]
       lea       rdx,[rbp-70]
       mov       r8,211F7FEB300
       call      qword ptr [7FFAB5807198]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Guid, System.Private.CoreLib]](System.Guid, System.String)
       lea       rcx,[rbp-60]
       mov       rdx,211F7FF1620
       call      qword ptr [7FFAB5404E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-60]
       call      qword ptr [7FFAB5404EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFAB556E898]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       rdx,211F7FF1570
       mov       r8,rdi
       call      qword ptr [7FFAB58071F8]; System.IO.File.WriteAllText(System.String, System.String, System.Text.Encoding)
       jmp       short M00_L38
M00_L37:
       mov       ecx,0B3
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rdx,rax
       mov       ecx,r13d
       call      qword ptr [7FFAB540DB00]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,0B3
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rsi,rax
       call      qword ptr [7FFAB59E69D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,r14
       call      qword ptr [7FFAB540DB30]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L38:
       mov       rcx,rsi
       call      qword ptr [7FFAB55D1FE8]; System.IO.FileInfo.get_Exists()
       test      eax,eax
       jne       short M00_L40
       mov       rdx,[rsi+8]
       mov       rcx,[rbp-0D8]
       xor       r8d,r8d
       call      qword ptr [7FFAB5807510]; System.IO.File.Move(System.String, System.String, Boolean)
M00_L39:
       mov       rcx,rsi
       call      qword ptr [7FFAB5807240]; System.IO.FileSystemInfo.Refresh()
       jmp       short M00_L41
M00_L40:
       mov       rdx,[rsi+8]
       mov       rcx,[rbp-0D8]
       xor       r8d,r8d
       mov       r9d,1
       call      qword ptr [7FFAB5807210]
       jmp       short M00_L39
M00_L41:
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB540F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M00_L42
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB5807258]
M00_L42:
       mov       rcx,[rbx+1B0]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB5807168]; System.IO.FileInfo.get_Length()
       mov       [rbp-0B8],rax
       mov       rcx,[rbx+90]
       lea       rdx,[rbp-0B8]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB58075A0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int64, System.Private.CoreLib]](Int64 ByRef)
       nop
       add       rsp,0E8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L43:
       call      qword ptr [7FFAB57876A8]
       mov       ecx,437
       mov       rdx,7FFAB55D2900
       call      qword ptr [7FFAB5407798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFAB54B4F28
       call      qword ptr [7FFAB5407798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFAB55D2900
       call      qword ptr [7FFAB5407798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFAB59E66D0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFAB5884EB8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L44:
       inc       edx
       cmp       edx,eax
       jl        near ptr M00_L00
M00_L45:
       xor       r14d,r14d
       jmp       near ptr M00_L31
M00_L46:
       cmp       word ptr [rax+2],5C
       je        short M00_L47
       cmp       word ptr [rax+2],3F
       jne       near ptr M00_L01
M00_L47:
       cmp       word ptr [rax+4],3F
       jne       near ptr M00_L01
       cmp       word ptr [rax+6],5C
       je        short M00_L49
       jmp       near ptr M00_L02
M00_L48:
       mov       r10d,1
       jmp       near ptr M00_L12
M00_L49:
       mov       r10d,1
       jmp       near ptr M00_L04
M00_L50:
       mov       [rbp-0D0],rax
       mov       [rbp-0C8],edx
       lea       rcx,[rbp-0D0]
       call      qword ptr [7FFAB5887F78]
       mov       r9d,eax
       mov       rax,[rbp-0F0]
       mov       edx,[rbp-0BC]
       jmp       near ptr M00_L05
M00_L51:
       mov       r8d,4
       jmp       short M00_L53
M00_L52:
       inc       r8d
M00_L53:
       cmp       r8d,edx
       jge       short M00_L54
       mov       ecx,r8d
       movzx     ecx,word ptr [r13+rcx*2]
       cmp       ecx,5C
       je        short M00_L55
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M00_L52
       jmp       short M00_L56
M00_L54:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L55:
       cmp       r8d,4
       jg        short M00_L57
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L56:
       cmp       r8d,4
       jle       short M00_L58
M00_L57:
       mov       ecx,r8d
       movzx     ecx,word ptr [r13+rcx*2]
       cmp       ecx,5C
       je        near ptr M00_L07
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M00_L07
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L58:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L59:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L60:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L61:
       xor       r15d,r15d
       jmp       near ptr M00_L32
M00_L62:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB58071C8]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L63:
       mov       ecx,3
       call      qword ptr [7FFAB5884BA0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L33
M00_L64:
       mov       rcx,r12
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp-88],eax
       mov       edx,[r12+8]
       mov       [rbp-8C],edx
       mov       rcx,r15
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,[rbp-88]
       mov       r8d,[rbp-8C]
       mov       rcx,r13
       call      qword ptr [7FFAB588C090]
       jmp       near ptr M00_L34
M00_L65:
       mov       rcx,[r15+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L77
       cmp       dword ptr [rcx+8],4
       jbe       near ptr M00_L81
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L76
       mov       r12,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFAB512B19C],0
       je        short M00_L66
       call      qword ptr [7FFAB588C0A8]
       mov       edx,eax
       mov       [rbp-98],edx
       jmp       short M00_L68
M00_L66:
       mov       ecx,0A
       call      qword ptr [7FFAB588C0C0]
       mov       eax,[rax+10]
       mov       [rbp-9C],eax
       mov       ecx,0A
       call      qword ptr [7FFAB588C0C0]
       mov       edx,[rbp-9C]
       lea       ecx,[rdx-1]
       mov       [rax+10],ecx
       movzx     eax,dx
       test      eax,eax
       jne       short M00_L67
       call      qword ptr [7FFAB588C0D8]
       mov       edx,eax
       mov       [rbp-98],edx
       jmp       short M00_L68
M00_L67:
       sar       edx,10
       mov       [rbp-98],edx
M00_L68:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,[rbp-98]
       xor       edx,edx
       div       dword ptr [7FFAB512B190]
       mov       eax,edx
       xor       edx,edx
       jmp       near ptr M00_L72
M00_L69:
       cmp       eax,[r12+8]
       jae       near ptr M00_L81
       mov       [rbp-90],eax
       mov       ecx,eax
       mov       r8,[r12+rcx*8+10]
       mov       [rbp-0E8],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rbp-0E0],r10
       mov       rcx,r8
       call      qword ptr [7FFAB570E6A0]; System.Threading.Monitor.Enter(System.Object)
       mov       r8,[rbp-0E8]
       mov       rcx,[r8+8]
       mov       eax,[r8+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L70
       cmp       eax,[rcx+8]
       jae       near ptr M00_L81
       mov       edx,eax
       mov       r10,[rcx+rdx*8+10]
       mov       [rbp-0E0],r10
       cmp       eax,[rcx+8]
       jae       near ptr M00_L81
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [r8+10],eax
M00_L70:
       mov       rcx,r8
       call      qword ptr [7FFAB51E6820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-0E0]
       test      rcx,rcx
       jne       short M00_L73
       mov       eax,[rbp-90]
       inc       eax
       mov       ecx,eax
       cmp       [r12+8],ecx
       jne       short M00_L71
       xor       ecx,ecx
M00_L71:
       mov       edx,[rbp-94]
       inc       edx
       mov       eax,ecx
M00_L72:
       mov       [rbp-94],edx
       cmp       [r12+8],edx
       jg        near ptr M00_L69
       jmp       short M00_L74
M00_L73:
       mov       r12,rcx
       jmp       short M00_L75
M00_L74:
       xor       r12d,r12d
M00_L75:
       test      r12,r12
       je        short M00_L76
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L34
       mov       rcx,r12
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp-80],eax
       mov       edx,[r12+8]
       mov       [rbp-84],edx
       mov       rcx,r15
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,[rbp-80]
       mov       r8d,[rbp-84]
       mov       rcx,r13
       call      qword ptr [7FFAB588C090]
       jmp       near ptr M00_L34
M00_L76:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L34
       jmp       short M00_L78
M00_L77:
       mov       ecx,100
       mov       rdx,211F7FE6F28
       call      qword ptr [7FFAB540DB00]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L76
M00_L78:
       mov       rcx,r12
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp-7C],eax
       mov       rcx,r15
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,[rbp-7C]
       mov       r8d,100
       mov       rcx,r13
       call      qword ptr [7FFAB588C090]
       mov       rcx,r15
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,[rbp-7C]
       mov       r8d,100
       call      qword ptr [7FFAB588C0F0]
       jmp       near ptr M00_L34
M00_L79:
       xor       ecx,ecx
       xor       edx,edx
       jmp       near ptr M00_L35
M00_L80:
       lea       rcx,[rbp-60]
       mov       rdx,211F7FE0658
       call      qword ptr [7FFAB5804C78]
       jmp       near ptr M00_L36
M00_L81:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,38
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB540F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M00_L82
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB5807258]
M00_L82:
       nop
       add       rsp,38
       ret
; Total bytes of code 2909
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFB14E94D30
; Total bytes of code 18
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M02_L02
       test      r8b,18
       jne       short M02_L01
       test      r8b,4
       jne       short M02_L00
       test      r8,r8
       je        short M02_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L05
M02_L00:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L05
M02_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L05
M02_L02:
       cmp       r8,40
       ja        short M02_L06
M02_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L09
M02_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L05:
       vzeroupper
       ret
M02_L06:
       cmp       r8,800
       ja        near ptr M02_L12
       cmp       r8,100
       jae       short M02_L10
M02_L07:
       mov       r9,r8
       shr       r9,6
M02_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L08
       and       r8,3F
       cmp       r8,10
       ja        short M02_L03
       jmp       short M02_L04
M02_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L04
M02_L10:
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
       jmp       short M02_L07
M02_L11:
       cmp       rcx,rdx
       jne       short M02_L12
       cmp       [rdx],dl
       jmp       near ptr M02_L05
M02_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFAB51E66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,0E162565437F8
       mov       [rbp],rax
       mov       rbx,rcx
       test      rbx,rbx
       je        short M03_L02
       mov       esi,[rbx+8]
       test      esi,esi
       je        short M03_L02
       xor       edx,edx
       nop
M03_L00:
       movzx     eax,word ptr [rbx+rdx*2+0C]
       cmp       eax,5C
       je        short M03_L04
       cmp       eax,2F
       je        short M03_L05
M03_L01:
       inc       edx
       cmp       esi,edx
       jg        short M03_L00
M03_L02:
       mov       rax,rbx
       mov       r8,0E162565437F8
       cmp       [rbp],r8
       je        short M03_L03
       call      CORINFO_HELP_FAIL_FAST
M03_L03:
       nop
       lea       rsp,[rbp+38]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M03_L04:
       test      edx,edx
       jle       short M03_L01
       lea       ecx,[rdx+1]
       cmp       esi,ecx
       jle       short M03_L01
       lea       ecx,[rdx+1]
       cmp       ecx,esi
       jae       near ptr M03_L17
       lea       ecx,[rdx+1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M03_L05
       cmp       ecx,2F
       jne       short M03_L01
M03_L05:
       test      [rsp],esp
       sub       rsp,210
       lea       rdx,[rsp+20]
       mov       [rbp+8],rdx
       mov       dword ptr [rbp+10],104
       lea       rdx,[rbp+8]
       lea       rcx,[rbp+18]
       call      qword ptr [7FFAB59E6A00]
       xor       edi,edi
       movzx     ecx,word ptr [rbx+0C]
       cmp       ecx,5C
       je        short M03_L06
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M03_L07
M03_L06:
       mov       edi,1
       mov       ecx,[rbp+20]
       mov       rdx,[rbp+28]
       mov       eax,[rbp+30]
       cmp       ecx,eax
       jae       near ptr M03_L15
       mov       eax,ecx
       mov       word ptr [rdx+rax*2],5C
       inc       ecx
       mov       [rbp+20],ecx
M03_L07:
       cmp       esi,edi
       jg        short M03_L13
M03_L08:
       lea       rcx,[rbp+18]
       call      qword ptr [7FFAB5565500]; System.Text.ValueStringBuilder.ToString()
       mov       r8,0E162565437F8
       cmp       [rbp],r8
       je        short M03_L09
       call      CORINFO_HELP_FAIL_FAST
M03_L09:
       nop
       lea       rsp,[rbp+38]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M03_L10:
       mov       eax,5C
M03_L11:
       mov       ecx,[rbp+20]
       mov       rdx,[rbp+28]
       mov       r8d,[rbp+30]
       cmp       ecx,r8d
       jae       short M03_L16
       mov       r8d,ecx
       mov       [rdx+r8*2],ax
       inc       ecx
       mov       [rbp+20],ecx
M03_L12:
       inc       edi
       cmp       esi,edi
       jle       short M03_L08
M03_L13:
       mov       ecx,edi
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M03_L14
       cmp       eax,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M03_L11
M03_L14:
       lea       eax,[rdi+1]
       cmp       esi,eax
       jle       short M03_L10
       lea       ecx,[rdi+1]
       cmp       ecx,esi
       jae       short M03_L17
       lea       ecx,[rdi+1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M03_L12
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       short M03_L12
       jmp       short M03_L10
M03_L15:
       lea       rcx,[rbp+18]
       mov       edx,5C
       call      qword ptr [7FFAB5887F90]
       jmp       near ptr M03_L07
M03_L16:
       lea       rcx,[rbp+18]
       mov       edx,eax
       call      qword ptr [7FFAB5887F90]
       jmp       short M03_L12
M03_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 451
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
       je        short M04_L02
       lea       rsi,[rbx+0C]
       mov       rcx,rsi
       mov       edi,[rbx+8]
       mov       eax,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      qword ptr [7FFAB540F168]; System.IO.PathInternal.IsEffectivelyEmpty(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       short M04_L03
       mov       rcx,rsi
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFAB540F198]; System.SpanHelpers.NonPackedContainsValueType[[System.Int16, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       test      eax,eax
       jne       near ptr M04_L04
       mov       [rsp+20],rsi
       mov       [rsp+28],edi
       lea       rcx,[rsp+20]
       call      qword ptr [7FFAB540F1C8]; System.IO.PathInternal.IsExtended(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       short M04_L00
       mov       rcx,rbx
       call      qword ptr [7FFAB540F1E0]; System.IO.PathHelper.Normalize(System.String)
       jmp       short M04_L01
M04_L00:
       mov       rax,rbx
M04_L01:
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L02:
       mov       ecx,1AC3E
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rcx,rax
       call      qword ptr [7FFAB58843F0]
       int       3
M04_L03:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFAB5886C58]
       mov       rsi,rax
       mov       ecx,1AC3E
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFAB5566340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFAB5886C70]
       mov       rsi,rax
       mov       ecx,1AC3E
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFAB5566340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       sub       rsp,128
       vzeroupper
       lea       rbp,[rsp+160]
       xor       eax,eax
       mov       [rbp-118],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M05_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M05_L00
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-108]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-0F0],rdx
       mov       rdx,rbp
       mov       [rbp-0E0],rdx
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-90],ymm0
       vmovdqu   xmmword ptr [rbp-7C],xmm0
       lea       rdx,[rbp-90]
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFAB540F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       je        near ptr M05_L04
M05_L01:
       mov       rcx,offset MT_System.Collections.Generic.List<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,1D163000230
       mov       rdx,[rcx]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp-120],r14
       xor       r15d,r15d
       mov       r13d,[rbx+8]
       cmp       r13d,2
       jl        short M05_L02
       lea       rcx,[rbx+0C]
       mov       eax,[rbx+8]
       mov       [rbp-118],rcx
       mov       [rbp-110],r13d
       lea       rcx,[rbp-118]
       call      qword ptr [7FFAB578F8B8]; System.IO.PathInternal.EndsInDirectorySeparator(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       near ptr M05_L06
       mov       rcx,7FFAB59026D8
       call      CORINFO_HELP_COUNTPROFILE32
M05_L02:
       lea       rcx,[rbx+0C]
       mov       eax,[rbx+8]
       mov       [rbp-118],rcx
       mov       [rbp-110],eax
       lea       rcx,[rbp-118]
       call      qword ptr [7FFAB578F8D0]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       mov       r12d,eax
       cmp       r13d,r12d
       jle       near ptr M05_L21
       dec       r13d
M05_L03:
       cmp       r13d,r12d
       jl        near ptr M05_L34
       test      r15d,r15d
       jne       near ptr M05_L20
       lea       r8d,[r13+1]
       cmp       [rbx+8],r8d
       jae       short M05_L07
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFAB5887F60]
       int       3
M05_L04:
       mov       ecx,[rbp-90]
       cmp       ecx,0FFFFFFFF
       je        near ptr M05_L01
       test      cl,10
       je        near ptr M05_L01
       mov       rcx,7FFAB59026D0
       call      CORINFO_HELP_COUNTPROFILE32
M05_L05:
       nop
       add       rsp,128
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L06:
       mov       rcx,7FFAB59026D4
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       jmp       near ptr M05_L02
M05_L07:
       test      r8d,r8d
       je        short M05_L09
       cmp       [rbx+8],r8d
       je        short M05_L08
       mov       eax,r8d
       mov       [rbp-98],rax
       movsxd    rcx,r8d
       call      qword ptr [7FFAB51E6670]; System.String.FastAllocateString(IntPtr)
       mov       [rbp-140],rax
       cmp       [rax],al
       lea       rcx,[rax+0C]
       lea       rdx,[rbx+0C]
       mov       r8,[rbp-98]
       add       r8,r8
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,[rbp-140]
       jmp       short M05_L10
M05_L08:
       mov       rax,rbx
       jmp       short M05_L10
M05_L09:
       mov       rax,211F7FE0008
M05_L10:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-0C0],ymm0
       vmovdqu   xmmword ptr [rbp-0AC],xmm0
       lea       rdx,[rbp-0C0]
       mov       [rbp-138],rax
       mov       rcx,rax
       mov       r8d,1
       call      qword ptr [7FFAB540F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       jne       short M05_L11
       cmp       dword ptr [rbp-0C0],0FFFFFFFF
       je        short M05_L11
       test      byte ptr [rbp-0C0],10
       jne       short M05_L14
M05_L11:
       inc       dword ptr [r14+14]
       mov       rcx,[r14+8]
       mov       edx,[r14+10]
       mov       eax,[rcx+8]
       cmp       eax,edx
       jbe       short M05_L15
       lea       eax,[rdx+1]
       mov       [r14+10],eax
       mov       edx,edx
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,[rbp-138]
       call      CORINFO_HELP_ASSIGN_REF
M05_L12:
       cmp       r13d,r12d
       jle       near ptr M05_L19
       mov       ecx,r13d
       or        ecx,r12d
       jl        short M05_L17
       cmp       [rbx+8],r13d
       jle       short M05_L17
M05_L13:
       mov       ecx,r13d
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M05_L18
       cmp       eax,2F
       je        short M05_L18
       mov       rcx,7FFAB59026E0
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       cmp       r13d,r12d
       jle       short M05_L19
       jmp       short M05_L13
M05_L14:
       mov       rcx,7FFAB59026DC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r15d,1
       jmp       short M05_L12
M05_L15:
       mov       rcx,r14
       mov       rdx,[rbp-138]
       call      qword ptr [7FFAB535E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       jmp       short M05_L12
M05_L16:
       mov       rcx,7FFAB59026E0
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       cmp       r13d,r12d
       jle       short M05_L19
M05_L17:
       cmp       r13d,[rbx+8]
       jae       near ptr M05_L47
       mov       ecx,r13d
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M05_L18
       cmp       eax,2F
       jne       short M05_L16
M05_L18:
       mov       rcx,7FFAB59026E4
       call      CORINFO_HELP_COUNTPROFILE32
M05_L19:
       mov       rcx,7FFAB59026E8
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       jmp       near ptr M05_L03
M05_L20:
       mov       rcx,7FFAB59026EC
       call      CORINFO_HELP_COUNTPROFILE32
M05_L21:
       mov       r13d,[r14+10]
       mov       r12d,1
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       [rbp+10],rbx
       mov       [rbp-128],rbx
       mov       [rbp-48],rsi
       test      rsi,rsi
       jne       near ptr M05_L33
M05_L22:
       xor       r8d,r8d
M05_L23:
       mov       dword ptr [rbp-60],18
       mov       [rbp-58],r8
       xor       ecx,ecx
       mov       [rbp-50],ecx
M05_L24:
       mov       ecx,[r14+10]
       test      ecx,ecx
       jle       near ptr M05_L30
       lea       r8d,[rcx-1]
       mov       r10d,r8d
       cmp       r10d,ecx
       jae       near ptr M05_L41
       mov       rcx,[r14+8]
       cmp       r10d,[rcx+8]
       jae       near ptr M05_L47
       mov       rsi,[rcx+r10*8+10]
       mov       [rbp-130],rsi
       mov       [r14+10],r8d
       mov       rcx,[r14+8]
       movsxd    r8,dword ptr [r14+10]
       mov       r10d,[rcx+8]
       cmp       r8,r10
       jae       near ptr M05_L47
       xor       r10d,r10d
       mov       [rcx+r8*8+10],r10
       inc       dword ptr [r14+14]
       mov       rcx,rsi
       call      qword ptr [7FFAB578F918]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       test      rax,rax
       je        near ptr M05_L28
       add       rax,0C
       mov       r12,rax
M05_L25:
       mov       [rbp-0C8],r12
       xor       ecx,ecx
       mov       rax,7FFB35285DA0
       call      rax
       lea       rdx,[rbp-60]
       mov       rcx,r12
       mov       rax,7FFAB52DADB0
       mov       [rbp-0F8],rax
       lea       rax,[M05_L26]
       mov       [rbp-0E8],rax
       lea       rax,[rbp-108]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFB35295130
       call      rax
M05_L26:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFB15153B10],0
       je        short M05_L27
       call      qword ptr [7FFB15142648]; CORINFO_HELP_STOP_FOR_GC
M05_L27:
       mov       rcx,[rbp-100]
       mov       [rdi+8],rcx
       mov       ebx,eax
       mov       rax,7FFB35285CE0
       call      rax
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-0C8],rax
       call      00007FFB14E91B60
       test      ebx,ebx
       setne     r12b
       movzx     r12d,r12b
       test      ebx,ebx
       je        short M05_L29
       mov       rcx,7FFAB5902704
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L28:
       xor       r12d,r12d
       jmp       near ptr M05_L25
M05_L29:
       mov       ebx,[rbp-3C]
       test      ebx,ebx
       jne       near ptr M05_L37
       call      00007FFB14E91B40
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0B7
       jne       near ptr M05_L36
       mov       rcx,[rbp-130]
       call      qword ptr [7FFAB540F228]; System.IO.FileSystem.FileExists(System.String)
       test      eax,eax
       jne       near ptr M05_L39
       lea       rdx,[rbp-68]
       mov       rcx,[rbp-130]
       call      qword ptr [7FFAB588C000]
       test      eax,eax
       je        near ptr M05_L38
       mov       rcx,7FFAB5902718
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L30:
       mov       rbx,[rbp+10]
       xor       ecx,ecx
       mov       [rbp-48],rcx
       test      r13d,r13d
       je        near ptr M05_L42
M05_L31:
       test      r12d,r12d
       je        near ptr M05_L45
M05_L32:
       mov       rcx,7FFAB5902724
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L05
M05_L33:
       cmp       dword ptr [rsi+8],0
       jne       short M05_L35
       mov       rcx,7FFAB59026F0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L22
M05_L34:
       mov       rcx,7FFAB59026F4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L21
M05_L35:
       mov       rcx,7FFAB59026F8
       call      CORINFO_HELP_COUNTPROFILE32
       add       rsi,10
       mov       r8,rsi
       jmp       near ptr M05_L23
M05_L36:
       mov       rcx,7FFAB59026FC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ebx,[rbp-68]
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L37:
       mov       rcx,7FFAB5902700
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L38:
       cmp       dword ptr [rbp-68],5
       jne       short M05_L40
       mov       rcx,7FFAB5902708
       call      CORINFO_HELP_COUNTPROFILE32
M05_L39:
       mov       rcx,7FFAB590270C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ebx,[rbp-68]
       mov       rsi,[rbp-130]
       mov       [rbp-3C],ebx
       mov       [rbp-128],rsi
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L40:
       mov       rcx,7FFAB5902714
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L41:
       call      qword ptr [7FFAB580F6D8]
       int       3
M05_L42:
       test      r15d,r15d
       jne       short M05_L43
       mov       rcx,rbx
       call      qword ptr [7FFAB588C018]
       mov       r12,rax
       lea       rdx,[rbp-0D0]
       mov       rcx,r12
       call      qword ptr [7FFAB588C000]
       test      eax,eax
       jne       short M05_L44
       mov       rdx,r12
       mov       ecx,3
       xor       r8d,r8d
       call      qword ptr [7FFAB5886A78]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M05_L43:
       mov       rcx,7FFAB5902710
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L31
M05_L44:
       mov       rcx,7FFAB590271C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L05
M05_L45:
       mov       eax,[rbp-3C]
       test      eax,eax
       je        short M05_L46
       mov       ecx,eax
       mov       rdx,[rbp-128]
       xor       r8d,r8d
       call      qword ptr [7FFAB5886A78]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M05_L46:
       mov       rcx,7FFAB5902720
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L32
M05_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1804
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       r8d,eax
       ja        short M06_L00
       mov       rcx,[rcx]
       mov       r10d,r8d
       lea       rcx,[rcx+r10*2]
       sub       eax,r8d
       mov       [rdx],rcx
       mov       [rdx+8],eax
       mov       rax,rdx
       add       rsp,28
       ret
M06_L00:
       call      qword ptr [7FFAED3FF2C0]
       int       3
; Total bytes of code 46
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       byte ptr [rbx+14],0
       jne       short M07_L01
       test      rdx,rdx
       je        short M07_L01
       lea       r8,[rbx+18]
       mov       ecx,[rbx+10]
       mov       eax,[r8+8]
       cmp       ecx,eax
       ja        short M07_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M07_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFAB5357198]
       int       3
M07_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB588C108]
; Total bytes of code 105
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
       ja        short M08_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M08_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFAB5357198]
       int       3
M08_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB5804C78]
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
       mov       rax,7FFAB57C4438
       mov       [rbp-70],rax
       lea       rax,[M09_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFB34DF8980
       call      rax
M09_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFB15153B10],0
       je        short M09_L01
       call      qword ptr [7FFB15142648]; CORINFO_HELP_STOP_FOR_GC
M09_L01:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       mov       esi,eax
       test      esi,esi
       jne       short M09_L02
       mov       rcx,7FFAB59035B4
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
M09_L02:
       mov       rcx,7FFAB59035B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,esi
       call      qword ptr [7FFAB588C120]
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
       jne       near ptr M10_L04
M10_L00:
       mov       rcx,offset MT_System.Guid
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       vmovups   xmm0,[rsi]
       vmovups   [rbp+8],xmm0
       lea       rcx,[rbx+18]
       mov       edx,[rbx+10]
       mov       r14d,[rcx+8]
       cmp       edx,r14d
       ja        near ptr M10_L06
       mov       rcx,[rcx]
       mov       eax,edx
       lea       r15,[rcx+rax*2]
       sub       r14d,edx
       test      rdi,rdi
       jne       near ptr M10_L03
       xor       r13d,r13d
       xor       r12d,r12d
M10_L01:
       mov       rcx,rbp
       mov       rdx,7FFAB59036E8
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
       mov       r11,7FFAB5130BA0
       call      qword ptr [r11]
       test      eax,eax
       je        short M10_L05
       mov       rcx,7FFAB59037F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rsp+50]
       add       [rbx+10],eax
M10_L02:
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
M10_L03:
       lea       r13,[rdi+0C]
       mov       r12d,[rdi+8]
       jmp       near ptr M10_L01
M10_L04:
       mov       rcx,7FFAB59036E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFAB588C138]
       jmp       short M10_L02
M10_L05:
       mov       rcx,7FFAB59036E4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       call      qword ptr [7FFAB578F648]
       jmp       near ptr M10_L00
M10_L06:
       call      qword ptr [7FFAB5357198]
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
       ja        near ptr M11_L16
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
       je        near ptr M11_L03
       mov       rcx,1D163000C88
       mov       rbx,[rcx]
       mov       ecx,[rbp+8]
       dec       ecx
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M11_L17
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M11_L17
M11_L00:
       mov       rax,[rax+10]
       test      rax,rax
       je        near ptr M11_L18
M11_L01:
       xor       r14d,r14d
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       short M11_L02
       mov       r14d,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       [rbp+8],ecx
       jne       near ptr M11_L19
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
       jne       short M11_L04
M11_L02:
       mov       rcx,1D163000C90
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       jne       near ptr M11_L29
M11_L03:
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
M11_L04:
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M11_L32
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       je        near ptr M11_L20
M11_L05:
       mov       r15,[rax+8]
       test      byte ptr [7FFAB5903260],1
       je        near ptr M11_L21
M11_L06:
       cmp       byte ptr [7FFAB512B19C],0
       je        near ptr M11_L22
       call      qword ptr [7FFAB588C0A8]
       mov       r13d,eax
M11_L07:
       test      byte ptr [7FFAB59030F0],1
       je        near ptr M11_L24
M11_L08:
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFAB512B190]
       mov       r13d,edx
       mov       eax,[r15+8]
       mov       [rsp+44],eax
       test      eax,eax
       jle       near ptr M11_L28
       mov       [rsp+40],eax
M11_L09:
       cmp       r13d,eax
       jae       near ptr M11_L32
       mov       ecx,r13d
       mov       r8,[r15+rcx*8+10]
       mov       [rsp+38],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rsp+60],r10d
       mov       rcx,r8
       call      00007FFB14E9DBB0
       test      eax,eax
       jne       short M11_L10
       mov       rcx,[rsp+38]
       call      qword ptr [7FFAB5884630]
M11_L10:
       mov       rax,[rsp+38]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+5C],r8d
       cmp       [rcx+8],r8d
       jbe       short M11_L12
       test      r8d,r8d
       je        short M11_L15
M11_L11:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+5C]
       inc       ecx
       mov       rax,[rsp+38]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+60],1
M11_L12:
       mov       rcx,rax
       call      00007FFB14E9DAD0
       test      eax,eax
       jne       near ptr M11_L25
M11_L13:
       cmp       dword ptr [rsp+60],0
       je        near ptr M11_L26
       mov       r15d,1
M11_L14:
       jmp       near ptr M11_L02
M11_L15:
       xor       edx,edx
       mov       [rax+14],edx
       jmp       short M11_L11
M11_L16:
       call      qword ptr [7FFAB5357198]
       int       3
M11_L17:
       mov       ecx,3
       call      qword ptr [7FFAB5884BA0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M11_L00
M11_L18:
       mov       rcx,rbx
       call      qword ptr [7FFAB540CE88]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       jmp       near ptr M11_L01
M11_L19:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFAB588C348]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFAB5566340]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M11_L20:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFAB588C360]
       jmp       near ptr M11_L05
M11_L21:
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M11_L06
M11_L22:
       mov       ecx,0A
       call      qword ptr [7FFAB588C0C0]
       mov       r13d,[rax+10]
       mov       ecx,0A
       call      qword ptr [7FFAB588C0C0]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M11_L23
       call      qword ptr [7FFAB588C0D8]
       mov       r13d,eax
       jmp       near ptr M11_L07
M11_L23:
       sar       r13d,10
       jmp       near ptr M11_L07
M11_L24:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M11_L08
M11_L25:
       mov       ecx,eax
       mov       rdx,[rsp+38]
       call      qword ptr [7FFAB5884408]
       jmp       near ptr M11_L13
M11_L26:
       inc       r13d
       mov       ecx,[rsp+44]
       cmp       ecx,r13d
       jne       short M11_L27
       xor       r13d,r13d
M11_L27:
       mov       edx,[rsp+40]
       dec       edx
       mov       [rsp+40],edx
       mov       eax,ecx
       jne       near ptr M11_L09
M11_L28:
       xor       r15d,r15d
       jmp       near ptr M11_L14
M11_L29:
       cmp       dword ptr [rbp+8],0
       je        near ptr M11_L03
       mov       rcx,rbp
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       eax,[rbp+8]
       mov       [rsp+64],eax
       mov       rcx,rbx
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rsp+64]
       mov       edx,3
       call      qword ptr [7FFAB5884E28]
       test      r15d,r14d
       jne       near ptr M11_L03
       mov       rcx,rbp
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       ebp,[rbp+8]
       mov       rcx,rbx
       call      qword ptr [7FFAB561DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r14d,r14d
       jne       short M11_L30
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M11_L31
M11_L30:
       mov       ecx,esi
       xor       edx,edx
M11_L31:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,ebp
       call      qword ptr [7FFAB588C378]
       jmp       near ptr M11_L03
M11_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1042
```
```assembly
; System.IO.Path.Combine(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       test      rcx,rcx
       je        near ptr M12_L08
       test      rdx,rdx
       je        near ptr M12_L09
       cmp       dword ptr [rcx+8],0
       je        near ptr M12_L07
       mov       ebx,[rdx+8]
       test      ebx,ebx
       je        near ptr M12_L06
       lea       rax,[rdx+0C]
       mov       r8d,ebx
       movzx     r10d,word ptr [rax]
       cmp       r10d,5C
       je        near ptr M12_L07
       cmp       r10d,2F
       je        near ptr M12_L07
       cmp       r8d,2
       jl        short M12_L00
       movzx     r8d,word ptr [rax]
       or        r8d,20
       add       r8d,0FFFFFF9F
       cmp       r8d,19
       ja        short M12_L00
       cmp       word ptr [rax+2],3A
       je        near ptr M12_L07
M12_L00:
       lea       rsi,[rcx+0C]
       mov       edi,[rcx+8]
       lea       rbp,[rdx+0C]
       lea       edx,[rdi-1]
       movzx     edx,word ptr [rsi+rdx*2]
       cmp       edx,5C
       je        near ptr M12_L05
       cmp       edx,2F
       je        near ptr M12_L05
       movzx     edx,word ptr [rbp]
       cmp       edx,5C
       je        near ptr M12_L04
       cmp       edx,2F
       sete      dl
       movzx     edx,dl
M12_L01:
       test      edx,edx
       jne       near ptr M12_L05
       mov       edx,edi
       add       edx,1
       jo        near ptr M12_L12
       add       edx,ebx
       jo        near ptr M12_L12
       test      edx,edx
       je        near ptr M12_L10
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFB14E94D30
       mov       r14,rax
       lea       r15,[r14+0C]
       mov       r13d,[r14+8]
       cmp       edi,r13d
       ja        near ptr M12_L11
       mov       r12d,edi
       add       r12,r12
       mov       r8,r12
       mov       rcx,r15
       mov       rdx,rsi
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       r15,r12
       sub       r13d,edi
       je        near ptr M12_L11
       mov       word ptr [r15],5C
       lea       rcx,[r15+2]
       dec       r13d
       cmp       ebx,r13d
       ja        near ptr M12_L11
       mov       r8d,ebx
       add       r8,r8
       mov       rdx,rbp
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M12_L02:
       mov       rax,r14
M12_L03:
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M12_L04:
       mov       edx,1
       jmp       near ptr M12_L01
M12_L05:
       mov       [rsp+38],rsi
       mov       [rsp+40],edi
       mov       [rsp+28],rbp
       mov       [rsp+30],ebx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       call      qword ptr [7FFAB556DC38]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       jmp       short M12_L03
M12_L06:
       mov       rax,rcx
       jmp       short M12_L03
M12_L07:
       mov       rax,rdx
       jmp       short M12_L03
M12_L08:
       mov       ecx,1C47E
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rcx,rax
       call      qword ptr [7FFAB58843F0]
       int       3
M12_L09:
       mov       ecx,1C48A
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rcx,rax
       call      qword ptr [7FFAB58843F0]
       int       3
M12_L10:
       mov       r14,211F7FE0008
       jmp       near ptr M12_L02
M12_L11:
       call      qword ptr [7FFAB561D458]
       int       3
M12_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 510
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
       je        short M13_L02
       cmp       dword ptr [rbx+8],0
       je        short M13_L02
       test      r9,r9
       je        short M13_L03
       test      rdx,rdx
       jne       short M13_L01
       xor       r8d,r8d
       xor       ecx,ecx
M13_L00:
       mov       [rsp+20],r8
       mov       [rsp+28],ecx
       lea       r8,[rsp+20]
       mov       rcx,rbx
       mov       edx,2
       call      qword ptr [7FFAB5807330]; System.IO.File.WriteToFile(System.String, System.IO.FileMode, System.ReadOnlySpan`1<Char>, System.Text.Encoding)
       nop
       add       rsp,30
       pop       rbx
       ret
M13_L01:
       lea       r8,[rdx+0C]
       mov       ecx,[rdx+8]
       jmp       short M13_L00
M13_L02:
       mov       ecx,1AC3E
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB5887BA0]
       int       3
M13_L03:
       mov       ecx,1C2B0
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rcx,rax
       call      qword ptr [7FFAB58843F0]
       int       3
; Total bytes of code 153
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M14_L00
       add       rsp,28
       ret
M14_L00:
       call      qword ptr [7FFAED411910]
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
       mov       rax,0E162565437F8
       mov       [rbp-38],rax
       mov       rbx,rcx
       cmp       dword ptr [rbx+28],0FFFFFFFF
       jne       near ptr M15_L15
       mov       rsi,[rbx+8]
       lea       rdi,[rbx+30]
       xor       r14d,r14d
       test      rsi,rsi
       je        short M15_L01
       cmp       dword ptr [rsi+8],0
       je        short M15_L01
       mov       r15d,[rsi+8]
       dec       r15d
       cmp       r15d,[rsi+8]
       jae       near ptr M15_L21
       mov       ecx,r15d
       movzx     ecx,word ptr [rsi+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M15_L19
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M15_L00:
       test      ecx,ecx
       jne       near ptr M15_L20
M15_L01:
       mov       r15,rsi
M15_L02:
       xor       ecx,ecx
       mov       [rbp-298],rcx
       mov       [rbp-294],ecx
       call      00007FFAB51D8D20
       lea       rdx,[rbp-294]
       mov       ecx,1
       call      00007FFAB51D8D38
       mov       esi,eax
       call      00007FFAB51D8D50
       mov       ecx,eax
       call      00007FFB14E91B60
       test      esi,esi
       setne     cl
       movzx     ecx,cl
       mov       [rbp-298],cl
       movzx     ecx,byte ptr [rbp-298]
       mov       [rbp-2B4],cl
       mov       ecx,[rbp-294]
       mov       [rbp-2B8],ecx
       test      r15,r15
       je        short M15_L03
       mov       ecx,[r15+8]
       cmp       ecx,104
       jge       near ptr M15_L07
       test      ecx,ecx
       je        short M15_L03
       dec       ecx
       movzx     ecx,word ptr [r15+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M15_L07
       cmp       ecx,2E
       je        short M15_L07
M15_L03:
       mov       rax,r15
M15_L04:
       mov       [rbp-2A0],rdi
       mov       rsi,rdi
       test      rax,rax
       je        short M15_L06
       add       rax,0C
       mov       r13,rax
M15_L05:
       mov       [rbp-2A8],r13
       xor       ecx,ecx
       call      00007FFAB51D8D20
       mov       rcx,r13
       mov       r8,rsi
       xor       edx,edx
       call      00007FFAB51D8F90
       mov       esi,eax
       call      00007FFAB51D8D50
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2A8],rax
       mov       [rbp-2A0],rax
       call      00007FFB14E91B60
       test      esi,esi
       jne       near ptr M15_L11
       call      00007FFB14E91B40
       mov       r14d,eax
       mov       ecx,r14d
       call      qword ptr [7FFAB578F8A0]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M15_L11
       jmp       short M15_L08
M15_L06:
       xor       r13d,r13d
       jmp       short M15_L05
M15_L07:
       mov       rcx,r15
       call      qword ptr [7FFAB578F918]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       jmp       near ptr M15_L04
M15_L08:
       lea       rcx,[rbp-288]
       mov       edx,250
       call      qword ptr [7FFAB51E57E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-288]
       mov       rcx,r15
       call      qword ptr [7FFAB5887390]
       mov       [rbp-2D0],rax
       mov       rcx,[rbp-2D0]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB52E03A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M15_L09
       call      00007FFB14E91B40
       mov       r14d,eax
       jmp       short M15_L10
M15_L09:
       xor       r14d,r14d
       lea       rdx,[rbp-288]
       mov       rcx,rdi
       call      qword ptr [7FFAB58873A8]
       nop
M15_L10:
       mov       rcx,[rbp-2D0]
       mov       edx,1
       call      qword ptr [7FFAB51EC768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-2D0]
       call      qword ptr [7FFAB51E7AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M15_L11:
       cmp       byte ptr [rbp-2B4],0
       je        short M15_L12
       xor       ecx,ecx
       mov       [rbp-2B0],ecx
       call      00007FFAB51D8D20
       lea       rdx,[rbp-2B0]
       mov       ecx,[rbp-2B8]
       call      00007FFAB51D8D38
       call      00007FFAB51D8D50
       mov       ecx,eax
       call      00007FFB14E91B60
M15_L12:
       test      r14d,r14d
       jne       short M15_L17
M15_L13:
       mov       eax,r14d
M15_L14:
       mov       [rbx+28],eax
M15_L15:
       cmp       dword ptr [rbx+28],0
       jne       near ptr M15_L23
       mov       eax,[rbx+30]
       cmp       eax,0FFFFFFFF
       je        near ptr M15_L23
       test      al,10
       sete      al
       movzx     eax,al
M15_L16:
       mov       [rbp-28C],eax
       jmp       short M15_L24
M15_L17:
       lea       eax,[r14-2]
       cmp       eax,1
       ja        short M15_L22
M15_L18:
       mov       dword ptr [rdi],0FFFFFFFF
       xor       eax,eax
       jmp       short M15_L14
M15_L19:
       mov       ecx,1
       jmp       near ptr M15_L00
M15_L20:
       lea       rcx,[rsi+0C]
       mov       r13d,[rsi+8]
       mov       [rbp-2C8],rcx
       mov       [rbp-2C0],r13d
       lea       rcx,[rbp-2C8]
       call      qword ptr [7FFAB578F8D0]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r13d
       je        near ptr M15_L01
       mov       r8d,r15d
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFAB535F450]; System.String.Substring(Int32, Int32)
       mov       r15,rax
       jmp       near ptr M15_L02
M15_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M15_L22:
       cmp       r14d,15
       jne       near ptr M15_L13
       jmp       short M15_L18
M15_L23:
       xor       eax,eax
       jmp       short M15_L16
M15_L24:
       mov       eax,[rbp-28C]
       mov       r8,0E162565437F8
       cmp       [rbp-38],r8
       je        short M15_L25
       call      CORINFO_HELP_FAIL_FAST
M15_L25:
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
       je        short M15_L26
       mov       rcx,[rbp-2D0]
       mov       edx,1
       call      qword ptr [7FFAB51EC768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-2D0]
       call      qword ptr [7FFAB51E7AE0]; System.GC.SuppressFinalize(System.Object)
M15_L26:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-2B4],0
       je        short M15_L27
       xor       ecx,ecx
       mov       [rbp-2B0],ecx
       call      00007FFAB51D8D20
       lea       rdx,[rbp-2B0]
       mov       ecx,[rbp-2B8]
       call      00007FFAB51D8D38
       call      00007FFAB51D8D50
       mov       ecx,eax
       call      00007FFB14E91B60
M15_L27:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       xor       eax,eax
       mov       [rbp-28C],eax
       lea       rax,[M15_L24]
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
       je        short M16_L01
       cmp       dword ptr [rbx+8],0
       je        short M16_L01
       test      rsi,rsi
       je        short M16_L00
       cmp       dword ptr [rsi+8],0
       je        short M16_L00
       mov       rcx,rbx
       call      qword ptr [7FFAB540F150]; System.IO.Path.GetFullPath(System.String)
       mov       rbx,rax
       mov       rcx,rsi
       call      qword ptr [7FFAB540F150]; System.IO.Path.GetFullPath(System.String)
       mov       rsi,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB540F228]; System.IO.FileSystem.FileExists(System.String)
       test      eax,eax
       je        short M16_L02
       movzx     r8d,dil
       mov       rcx,rbx
       mov       rdx,rsi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFAB5807528]; System.IO.FileSystem.MoveFile(System.String, System.String, Boolean)
M16_L00:
       mov       ecx,1C3BC
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFAB5887BA0]
       int       3
M16_L01:
       mov       ecx,1C39E
       mov       rdx,7FFAB5124000
       call      qword ptr [7FFAB5407798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB5887BA0]
       int       3
M16_L02:
       mov       rcx,offset MT_System.IO.FileNotFoundException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFAB588C900]
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [7FFAB588C4C8]
       mov       rdx,rax
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFAB588C918]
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
       mov       rax,0E162565437F8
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
       je        short M17_L01
       cmp       dword ptr [rdi+8],0
       je        short M17_L01
       mov       r13d,[rdi+8]
       dec       r13d
       cmp       r13d,[rdi+8]
       jae       near ptr M17_L30
       mov       ecx,r13d
       movzx     ecx,word ptr [rdi+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M17_L03
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M17_L00:
       test      ecx,ecx
       je        short M17_L01
       lea       rcx,[rdi+0C]
       mov       r12d,[rdi+8]
       mov       [rbp-308],rcx
       mov       [rbp-300],r12d
       lea       rcx,[rbp-308]
       call      qword ptr [7FFAB578F8D0]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r12d
       jne       near ptr M17_L04
M17_L01:
       mov       [rbp-320],rdi
M17_L02:
       xor       ecx,ecx
       mov       [rbp-2A0],rcx
       mov       [rbp-29C],ecx
       mov       rax,7FFB35285DA0
       call      rax
       lea       rdx,[rbp-29C]
       mov       ecx,1
       mov       rax,7FFB3528C0E0
       call      rax
       mov       ebx,eax
       mov       rax,7FFB35285CE0
       call      rax
       mov       ecx,eax
       call      00007FFB14E91B60
       test      ebx,ebx
       setne     al
       movzx     eax,al
       mov       [rbp-2A0],al
       movzx     eax,byte ptr [rbp-2A0]
       mov       [rbp-2F4],al
       mov       eax,[rbp-29C]
       mov       [rbp-2F8],eax
       cmp       dword ptr [7FFB15153B10],0
       je        short M17_L08
       jmp       near ptr M17_L28
M17_L03:
       mov       ecx,1
       jmp       near ptr M17_L00
M17_L04:
       mov       r8d,r13d
       cmp       [rdi+8],r8d
       jb        short M17_L07
       test      r8d,r8d
       je        short M17_L05
       cmp       [rdi+8],r8d
       jne       near ptr M17_L27
       jmp       near ptr M17_L26
M17_L05:
       mov       r12,211F7FE0008
M17_L06:
       mov       [rbp-320],r12
       jmp       near ptr M17_L02
M17_L07:
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFAB5887F60]
       int       3
M17_L08:
       mov       r12,[rbp-320]
       test      r12,r12
       je        short M17_L09
       mov       ecx,[r12+8]
       cmp       ecx,104
       jge       near ptr M17_L15
       test      ecx,ecx
       je        short M17_L09
       dec       ecx
       movzx     ecx,word ptr [r12+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M17_L15
       cmp       ecx,2E
       je        near ptr M17_L15
M17_L09:
       mov       [rbp-320],r12
       mov       rax,r12
M17_L10:
       mov       r14,[rbp-310]
       mov       [rbp-2A8],r14
       mov       rbx,r14
       test      rax,rax
       je        near ptr M17_L14
       add       rax,0C
       mov       rdi,rax
M17_L11:
       mov       [rbp-2B0],rdi
       xor       ecx,ecx
       mov       rax,7FFB35285DA0
       call      rax
       mov       rcx,rdi
       mov       r8,rbx
       xor       edx,edx
       mov       rax,7FFAB52DB230
       mov       [rbp-2E0],rax
       lea       rax,[M17_L12]
       mov       [rbp-2D0],rax
       lea       rax,[rbp-2F0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFB35295350
       call      rax
M17_L12:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFB15153B10],0
       je        short M17_L13
       call      qword ptr [7FFB15142648]; CORINFO_HELP_STOP_FOR_GC
M17_L13:
       mov       rcx,[rbp-2E8]
       mov       [rsi+8],rcx
       mov       ebx,eax
       mov       rax,7FFB35285CE0
       call      rax
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2B0],rax
       mov       [rbp-2A8],rax
       call      00007FFB14E91B60
       test      ebx,ebx
       jne       near ptr M17_L19
       call      00007FFB14E91B40
       mov       r15d,eax
       mov       ecx,r15d
       call      qword ptr [7FFAB578F8A0]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M17_L19
       jmp       short M17_L16
M17_L14:
       xor       edi,edi
       jmp       near ptr M17_L11
M17_L15:
       mov       rcx,r12
       call      qword ptr [7FFAB578F918]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       mov       [rbp-320],r12
       jmp       near ptr M17_L10
M17_L16:
       lea       rcx,[rbp-290]
       mov       edx,250
       call      qword ptr [7FFAB51E57E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-320]
       call      qword ptr [7FFAB5887390]
       mov       [rbp-318],rax
       mov       rcx,[rbp-318]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB52E03A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M17_L17
       call      00007FFB14E91B40
       mov       r15d,eax
       jmp       short M17_L18
M17_L17:
       xor       r15d,r15d
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-310]
       call      qword ptr [7FFAB58873A8]
       nop
M17_L18:
       mov       rcx,[rbp-318]
       mov       edx,1
       call      qword ptr [7FFAB51EC768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-318]
       call      qword ptr [7FFAB51E7AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M17_L19:
       cmp       byte ptr [rbp-2F4],0
       je        short M17_L20
       xor       ecx,ecx
       mov       [rbp-2B8],ecx
       call      00007FFAB51D8D20
       lea       rdx,[rbp-2B8]
       mov       ecx,[rbp-2F8]
       call      00007FFAB51D8D38
       call      00007FFAB51D8D50
       mov       ecx,eax
       call      00007FFB14E91B60
M17_L20:
       test      r15d,r15d
       jne       short M17_L24
M17_L21:
       mov       eax,r15d
M17_L22:
       mov       rbx,[rbp-328]
       mov       [rbx+28],eax
       mov       r8,0E162565437F8
       cmp       [rbp-40],r8
       je        short M17_L23
       call      CORINFO_HELP_FAIL_FAST
M17_L23:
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
M17_L24:
       lea       eax,[r15-2]
       cmp       eax,1
       ja        short M17_L29
M17_L25:
       mov       r14,[rbp-310]
       mov       dword ptr [r14],0FFFFFFFF
       xor       eax,eax
       jmp       short M17_L22
M17_L26:
       mov       r12,rdi
       jmp       near ptr M17_L06
M17_L27:
       mov       r13d,r8d
       mov       ecx,r8d
       call      qword ptr [7FFAB51E6670]; System.String.FastAllocateString(IntPtr)
       mov       r12,rax
       cmp       [r12],r12b
       lea       rcx,[r12+0C]
       lea       rdx,[rdi+0C]
       lea       r8,[r13+r13]
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M17_L06
M17_L28:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M17_L08
M17_L29:
       cmp       r15d,15
       jne       near ptr M17_L21
       jmp       short M17_L25
M17_L30:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp-318],0
       je        short M17_L31
       mov       rcx,[rbp-318]
       mov       edx,1
       call      qword ptr [7FFAB51EC768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-318]
       call      qword ptr [7FFAB51E7AE0]; System.GC.SuppressFinalize(System.Object)
M17_L31:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-2F4],0
       je        short M17_L32
       xor       ecx,ecx
       mov       [rbp-2B8],ecx
       call      00007FFAB51D8D20
       lea       rdx,[rbp-2B8]
       mov       ecx,[rbp-2F8]
       call      00007FFAB51D8D38
       call      00007FFAB51D8D50
       mov       ecx,eax
       call      00007FFB14E91B60
M17_L32:
       nop
       add       rsp,28
       ret
; Total bytes of code 1242
```
```assembly
; System.IO.File.Exists(System.String)
       push      rbp
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+50]
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M18_L04
       cmp       dword ptr [rbx+8],0
       je        near ptr M18_L06
       mov       rcx,rbx
       call      qword ptr [7FFAB540F150]; System.IO.Path.GetFullPath(System.String)
       mov       rbx,rax
       mov       ecx,[rbx+8]
       test      ecx,ecx
       jle       short M18_L00
       dec       ecx
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M18_L03
       cmp       ecx,2F
       je        short M18_L03
       mov       rcx,7FFAB59B1BA8
       call      CORINFO_HELP_COUNTPROFILE32
M18_L00:
       mov       rcx,7FFAB59B1BAC
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-30],ymm0
       vmovdqu   xmmword ptr [rbp-1C],xmm0
       lea       rdx,[rbp-30]
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFAB540F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       je        short M18_L05
M18_L01:
       xor       ebx,ebx
M18_L02:
       jmp       short M18_L07
M18_L03:
       mov       rcx,7FFAB59B1BA4
       call      CORINFO_HELP_COUNTPROFILE32
M18_L04:
       xor       ebx,ebx
       jmp       short M18_L07
M18_L05:
       mov       ecx,[rbp-30]
       cmp       ecx,0FFFFFFFF
       je        short M18_L01
       test      cl,10
       sete      bl
       movzx     ebx,bl
       jmp       short M18_L02
M18_L06:
       mov       rcx,7FFAB59B1BA0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M18_L04
M18_L07:
       mov       rcx,7FFAB59B1BBC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       add       rsp,48
       pop       rbx
       pop       rbp
       ret
M18_L08:
       mov       rcx,7FFAB59B1BB8
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       add       rsp,48
       pop       rbx
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,7FFAB59B1BB0
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rax,[M18_L08]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rcx,7FFAB59B1BB4
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rax,[M18_L08]
       add       rsp,28
       ret
       sub       rsp,28
       lea       rax,[M18_L08]
       add       rsp,28
       ret
; Total bytes of code 321
```
```assembly
; System.IO.FileInfo.get_Length()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFAB5807570]; System.IO.FileSystemInfo.EnsureDataInitialized()
       test      byte ptr [rbx+30],10
       jne       short M19_L00
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB5807588]; System.IO.FileSystemInfo.get_LengthCore()
M19_L00:
       mov       rcx,offset MT_System.IO.FileNotFoundException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFAB588C900]
       mov       rcx,rax
       mov       rdx,[rbx+8]
       call      qword ptr [7FFAB588C4C8]
       mov       rdx,rax
       mov       r8,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFAB588C918]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 101
```
```assembly
; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int64, System.Private.CoreLib]](Int64 ByRef)
       push      rbp
       sub       rsp,10
       lea       rbp,[rsp+10]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rax,[rbp+18]
       mov       rax,[rax]
       mov       rcx,[rbp+10]
       mov       [rcx+18],rax
       add       rsp,10
       pop       rbp
       ret
; Total bytes of code 45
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
       je        near ptr M21_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M21_L01
       test      rsi,rsi
       je        short M21_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M21_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M21_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFB14E94D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M21_L00:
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
M21_L01:
       test      rsi,rsi
       je        short M21_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M21_L03
M21_L02:
       mov       rax,211F7FE0008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M21_L03:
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
M21_L04:
       call      qword ptr [7FFAB5884CF0]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFAED401D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M22_L01
       cmp       [rax],ecx
       jle       short M22_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M22_L03
M22_L00:
       add       rsp,20
       pop       rbx
       ret
M22_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M22_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M22_L00
M22_L02:
       cmp       [rax+4],edx
       jle       short M22_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M22_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M22_L03
       jmp       short M22_L00
M22_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFAED404DD0]
       test      eax,eax
       je        short M23_L00
       add       rsp,20
       pop       rbx
       ret
M23_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 45
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M24_L00
       ret
M24_L00:
       jmp       qword ptr [7FFAB540E250]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M25_L01
       mov       rcx,rbx
       call      qword ptr [7FFAED401BE0]
       test      eax,eax
       je        short M25_L00
       add       rsp,20
       pop       rbx
       ret
M25_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M25_L01:
       xor       ecx,ecx
       call      qword ptr [7FFAED3FC210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M26_L00
       mov       rcx,rbx
       call      00007FFB14E9DAD0
       test      eax,eax
       jne       short M26_L01
       add       rsp,20
       pop       rbx
       ret
M26_L00:
       xor       ecx,ecx
       call      qword ptr [7FFAB58843F0]
       int       3
M26_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFAB5884408]
; Total bytes of code 56
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.WriteAllTextAtomic()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0E8
       lea       rbp,[rsp+120]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0D0],ymm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L43
       mov       rcx,23B41400220
       mov       rdi,[rcx]
       mov       r14,[rsi+8]
       test      r14,r14
       je        near ptr M00_L45
       lea       rcx,[r14+0C]
       mov       r15d,[r14+8]
       mov       eax,r15d
       test      eax,eax
       je        near ptr M00_L45
       xor       edx,edx
M00_L00:
       cmp       word ptr [rcx+rdx*2],20
       je        near ptr M00_L44
       lea       r13,[r14+0C]
       mov       r12d,r15d
       mov       rax,r13
       mov       [rbp-0F0],rax
       mov       edx,r12d
       mov       [rbp-0BC],edx
       xor       r8d,r8d
       mov       [rbp-74],r8d
       cmp       edx,4
       jl        short M00_L01
       cmp       word ptr [rax],5C
       je        near ptr M00_L46
M00_L01:
       cmp       edx,4
       jl        short M00_L03
M00_L02:
       movzx     r10d,word ptr [rax]
       cmp       r10d,5C
       je        near ptr M00_L09
       cmp       r10d,2F
       je        near ptr M00_L09
M00_L03:
       xor       r10d,r10d
M00_L04:
       mov       [rbp-78],r10d
       test      r10d,r10d
       jne       near ptr M00_L50
       xor       r9d,r9d
M00_L05:
       movzx     ecx,r9b
       mov       r10d,[rbp-78]
       test      r10d,r10d
       sete      r9b
       movzx     r9d,r9b
       or        r9d,ecx
       je        short M00_L06
       test      edx,edx
       jle       short M00_L06
       movzx     r9d,word ptr [rax]
       cmp       r9d,5C
       je        near ptr M00_L13
       cmp       r9d,2F
       je        near ptr M00_L13
M00_L06:
       test      r10d,r10d
       jne       near ptr M00_L51
       cmp       r12d,2
       jl        short M00_L08
       cmp       r12d,1
       jbe       near ptr M00_L81
       cmp       word ptr [r13+2],3A
       jne       short M00_L08
       movzx     edx,word ptr [r13]
       or        edx,20
       add       edx,0FFFFFF9F
       cmp       edx,19
       ja        short M00_L08
       mov       r8d,2
       cmp       r12d,2
       jle       near ptr M00_L60
       cmp       r12d,2
       jbe       near ptr M00_L81
       movzx     ecx,word ptr [r13+4]
       cmp       ecx,5C
       je        short M00_L07
       cmp       ecx,2F
       jne       near ptr M00_L59
M00_L07:
       inc       r8d
       mov       [rbp-74],r8d
M00_L08:
       mov       r8d,[rbp-74]
       mov       ecx,r8d
       mov       eax,r12d
       cmp       eax,ecx
       jg        near ptr M00_L22
       mov       r13d,0FFFFFFFF
       jmp       near ptr M00_L27
M00_L09:
       movzx     ecx,word ptr [rax+2]
       cmp       ecx,5C
       je        short M00_L10
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L03
M00_L10:
       cmp       word ptr [rax+4],2E
       je        short M00_L11
       cmp       word ptr [rax+4],3F
       jne       near ptr M00_L03
M00_L11:
       movzx     ecx,word ptr [rax+6]
       cmp       ecx,5C
       je        near ptr M00_L48
       cmp       ecx,2F
       sete      r10b
       movzx     r10d,r10b
M00_L12:
       jmp       near ptr M00_L04
M00_L13:
       test      ecx,ecx
       jne       short M00_L16
       cmp       edx,1
       jle       short M00_L15
       movzx     r8d,word ptr [rax+2]
       cmp       r8d,5C
       je        short M00_L14
       cmp       r8d,2F
       sete      r10b
       movzx     r10d,r10b
       test      r10d,r10d
       je        short M00_L15
M00_L14:
       mov       r8d,2
       jmp       short M00_L17
M00_L15:
       mov       r8d,1
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L16:
       mov       r8d,8
M00_L17:
       mov       ecx,r8d
       mov       eax,2
       jmp       short M00_L19
M00_L18:
       inc       ecx
M00_L19:
       cmp       ecx,edx
       jge       short M00_L21
       mov       r8d,ecx
       movzx     r8d,word ptr [r13+r8*2]
       cmp       r8d,5C
       je        short M00_L20
       cmp       r8d,2F
       sete      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        short M00_L18
M00_L20:
       dec       eax
       test      eax,eax
       jg        short M00_L18
       mov       [rbp-74],ecx
       jmp       near ptr M00_L08
M00_L21:
       mov       [rbp-74],ecx
       jmp       near ptr M00_L08
M00_L22:
       dec       eax
       cmp       eax,r12d
       jae       near ptr M00_L81
       mov       edx,eax
       movzx     edx,word ptr [r13+rdx*2]
       cmp       edx,5C
       je        short M00_L23
       cmp       edx,2F
       je        short M00_L23
       cmp       eax,ecx
       jg        short M00_L22
M00_L23:
       cmp       eax,ecx
       jle       short M00_L26
M00_L24:
       lea       edx,[rax-1]
       cmp       edx,r12d
       jae       near ptr M00_L81
       lea       edx,[rax-1]
       movzx     edx,word ptr [r13+rdx*2]
       cmp       edx,5C
       je        short M00_L25
       cmp       edx,2F
       jne       short M00_L26
M00_L25:
       dec       eax
       cmp       eax,ecx
       jg        short M00_L24
M00_L26:
       mov       r13d,eax
M00_L27:
       test      r13d,r13d
       jl        near ptr M00_L45
       cmp       r15d,r13d
       jb        near ptr M00_L37
       test      r13d,r13d
       je        short M00_L29
       cmp       r15d,r13d
       je        short M00_L28
       mov       r15d,r13d
       movsxd    rcx,r13d
       call      qword ptr [7FFAB5226670]; System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       cmp       [r13],r13b
       lea       rcx,[r13+0C]
       lea       rdx,[r14+0C]
       lea       r8,[r15+r15]
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,r13
       jmp       short M00_L30
M00_L28:
       mov       rcx,r14
       jmp       short M00_L30
M00_L29:
       mov       rcx,27BD61D0008
M00_L30:
       call      qword ptr [7FFAB5847378]; System.IO.PathInternal.NormalizeDirectorySeparators(System.String)
       mov       r14,rax
M00_L31:
       test      r14,r14
       je        near ptr M00_L61
       mov       rcx,offset MT_System.IO.DirectoryInfo
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       dword ptr [r15+28],0FFFFFFFF
       mov       rcx,r14
       call      qword ptr [7FFAB544F150]; System.IO.Path.GetFullPath(System.String)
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
M00_L32:
       test      r15,r15
       je        near ptr M00_L62
       mov       rcx,[r15+8]
       xor       edx,edx
       call      qword ptr [7FFAB57CF870]; System.IO.FileSystem.CreateDirectory(System.String, Byte[])
       mov       byte ptr [r15+2C],0
       mov       dword ptr [r15+28],0FFFFFFFF
       mov       r14,[r15+8]
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,23B41400C88
       mov       r15,[rcx]
       mov       rcx,23B41400C90
       mov       r13,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+38]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L63
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L63
M00_L33:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L65
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L65
       cmp       eax,4
       jbe       near ptr M00_L81
       mov       r12,[rcx+50]
       test      r12,r12
       je        near ptr M00_L65
       cmp       eax,4
       jbe       near ptr M00_L81
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [r13+9D],0
       jne       near ptr M00_L64
M00_L34:
       mov       [rbp-58],r12
       test      r12,r12
       je        near ptr M00_L79
       lea       rcx,[r12+10]
       mov       edx,[r12+8]
M00_L35:
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       xor       ecx,ecx
       mov       [rbp-50],ecx
       mov       byte ptr [rbp-4C],0
       lea       rcx,[rbp-48]
       lea       rdx,[rbp-0B0]
       mov       r8d,[rbp-50]
       call      qword ptr [7FFAB565D590]; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       lea       rdx,[rbp-0B0]
       mov       rcx,27BD61D0658
       call      qword ptr [7FFAB5A269D0]
       test      eax,eax
       je        near ptr M00_L80
       mov       ecx,[rbp-50]
       inc       ecx
       mov       [rbp-50],ecx
M00_L36:
       mov       rcx,rsi
       call      qword ptr [7FFAB5611FE0]; Precode of System.IO.FileInfo.get_Name()
       mov       rdx,rax
       lea       rcx,[rbp-60]
       call      qword ptr [7FFAB544E4C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-60]
       mov       rdx,27BD61D0658
       call      qword ptr [7FFAB5444E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-70]
       call      qword ptr [7FFAB55AE820]; System.Guid.NewGuid()
       lea       rcx,[rbp-60]
       lea       rdx,[rbp-70]
       mov       r8,27BD61DB300
       call      qword ptr [7FFAB5847270]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Guid, System.Private.CoreLib]](System.Guid, System.String)
       lea       rcx,[rbp-60]
       mov       rdx,27BD61E1620
       call      qword ptr [7FFAB5444E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-60]
       call      qword ptr [7FFAB5444EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFAB55AE898]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       rdx,27BD61E1570
       mov       r8,rdi
       call      qword ptr [7FFAB58472D0]; System.IO.File.WriteAllText(System.String, System.String, System.Text.Encoding)
       jmp       short M00_L38
M00_L37:
       mov       ecx,0B3
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rdx,rax
       mov       ecx,r13d
       call      qword ptr [7FFAB544DB00]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,0B3
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rsi,rax
       call      qword ptr [7FFAB5A269B8]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,r14
       call      qword ptr [7FFAB544DB30]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L38:
       mov       rcx,rsi
       call      qword ptr [7FFAB5611FE8]; System.IO.FileInfo.get_Exists()
       test      eax,eax
       jne       short M00_L40
       mov       rdx,[rsi+8]
       mov       rcx,[rbp-0D8]
       xor       r8d,r8d
       call      qword ptr [7FFAB58475E8]; System.IO.File.Move(System.String, System.String, Boolean)
M00_L39:
       mov       rcx,rsi
       call      qword ptr [7FFAB5847318]; System.IO.FileSystemInfo.Refresh()
       jmp       short M00_L41
M00_L40:
       mov       rdx,[rsi+8]
       mov       rcx,[rbp-0D8]
       xor       r8d,r8d
       mov       r9d,1
       call      qword ptr [7FFAB58472E8]
       jmp       short M00_L39
M00_L41:
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB544F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M00_L42
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB5847330]
M00_L42:
       mov       rcx,[rbx+1B0]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB5847240]; System.IO.FileInfo.get_Length()
       mov       [rbp-0B8],rax
       mov       rcx,[rbx+90]
       lea       rdx,[rbp-0B8]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB5847678]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int64, System.Private.CoreLib]](Int64 ByRef)
       nop
       add       rsp,0E8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L43:
       call      qword ptr [7FFAB57C76A8]
       mov       ecx,437
       mov       rdx,7FFAB5612900
       call      qword ptr [7FFAB5447798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFAB54F4F28
       call      qword ptr [7FFAB5447798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB5227840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFAB5612900
       call      qword ptr [7FFAB5447798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB5227840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFAB5A26700]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFAB58C58F0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L44:
       inc       edx
       cmp       edx,eax
       jl        near ptr M00_L00
M00_L45:
       xor       r14d,r14d
       jmp       near ptr M00_L31
M00_L46:
       cmp       word ptr [rax+2],5C
       je        short M00_L47
       cmp       word ptr [rax+2],3F
       jne       near ptr M00_L01
M00_L47:
       cmp       word ptr [rax+4],3F
       jne       near ptr M00_L01
       cmp       word ptr [rax+6],5C
       je        short M00_L49
       jmp       near ptr M00_L02
M00_L48:
       mov       r10d,1
       jmp       near ptr M00_L12
M00_L49:
       mov       r10d,1
       jmp       near ptr M00_L04
M00_L50:
       mov       [rbp-0D0],rax
       mov       [rbp-0C8],edx
       lea       rcx,[rbp-0D0]
       call      qword ptr [7FFAB58C7F60]
       mov       r9d,eax
       mov       rax,[rbp-0F0]
       mov       edx,[rbp-0BC]
       jmp       near ptr M00_L05
M00_L51:
       mov       r8d,4
       jmp       short M00_L53
M00_L52:
       inc       r8d
M00_L53:
       cmp       r8d,edx
       jge       short M00_L54
       mov       ecx,r8d
       movzx     ecx,word ptr [r13+rcx*2]
       cmp       ecx,5C
       je        short M00_L55
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M00_L52
       jmp       short M00_L56
M00_L54:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L55:
       cmp       r8d,4
       jg        short M00_L57
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L56:
       cmp       r8d,4
       jle       short M00_L58
M00_L57:
       mov       ecx,r8d
       movzx     ecx,word ptr [r13+rcx*2]
       cmp       ecx,5C
       je        near ptr M00_L07
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M00_L07
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L58:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L59:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L60:
       mov       [rbp-74],r8d
       jmp       near ptr M00_L08
M00_L61:
       xor       r15d,r15d
       jmp       near ptr M00_L32
M00_L62:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB58472A0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L63:
       mov       ecx,3
       call      qword ptr [7FFAB58C4B10]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L33
M00_L64:
       mov       rcx,r12
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp-88],eax
       mov       edx,[r12+8]
       mov       [rbp-8C],edx
       mov       rcx,r15
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,[rbp-88]
       mov       r8d,[rbp-8C]
       mov       rcx,r13
       call      qword ptr [7FFAB58CC078]
       jmp       near ptr M00_L34
M00_L65:
       mov       rcx,[r15+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L77
       cmp       dword ptr [rcx+8],4
       jbe       near ptr M00_L81
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L76
       mov       r12,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFAB516B19C],0
       je        short M00_L66
       call      qword ptr [7FFAB58CC090]
       mov       edx,eax
       mov       [rbp-98],edx
       jmp       short M00_L68
M00_L66:
       mov       ecx,0A
       call      qword ptr [7FFAB58CC0A8]
       mov       eax,[rax+10]
       mov       [rbp-9C],eax
       mov       ecx,0A
       call      qword ptr [7FFAB58CC0A8]
       mov       edx,[rbp-9C]
       lea       ecx,[rdx-1]
       mov       [rax+10],ecx
       movzx     eax,dx
       test      eax,eax
       jne       short M00_L67
       call      qword ptr [7FFAB58CC0C0]
       mov       edx,eax
       mov       [rbp-98],edx
       jmp       short M00_L68
M00_L67:
       sar       edx,10
       mov       [rbp-98],edx
M00_L68:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,[rbp-98]
       xor       edx,edx
       div       dword ptr [7FFAB516B190]
       mov       eax,edx
       xor       edx,edx
       jmp       near ptr M00_L72
M00_L69:
       cmp       eax,[r12+8]
       jae       near ptr M00_L81
       mov       [rbp-90],eax
       mov       ecx,eax
       mov       r8,[r12+rcx*8+10]
       mov       [rbp-0E8],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rbp-0E0],r10
       mov       rcx,r8
       call      qword ptr [7FFAB574E6A0]; System.Threading.Monitor.Enter(System.Object)
       mov       r8,[rbp-0E8]
       mov       rcx,[r8+8]
       mov       eax,[r8+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L70
       cmp       eax,[rcx+8]
       jae       near ptr M00_L81
       mov       edx,eax
       mov       r10,[rcx+rdx*8+10]
       mov       [rbp-0E0],r10
       cmp       eax,[rcx+8]
       jae       near ptr M00_L81
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [r8+10],eax
M00_L70:
       mov       rcx,r8
       call      qword ptr [7FFAB5226820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-0E0]
       test      rcx,rcx
       jne       short M00_L73
       mov       eax,[rbp-90]
       inc       eax
       mov       ecx,eax
       cmp       [r12+8],ecx
       jne       short M00_L71
       xor       ecx,ecx
M00_L71:
       mov       edx,[rbp-94]
       inc       edx
       mov       eax,ecx
M00_L72:
       mov       [rbp-94],edx
       cmp       [r12+8],edx
       jg        near ptr M00_L69
       jmp       short M00_L74
M00_L73:
       mov       r12,rcx
       jmp       short M00_L75
M00_L74:
       xor       r12d,r12d
M00_L75:
       test      r12,r12
       je        short M00_L76
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L34
       mov       rcx,r12
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp-80],eax
       mov       edx,[r12+8]
       mov       [rbp-84],edx
       mov       rcx,r15
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,[rbp-80]
       mov       r8d,[rbp-84]
       mov       rcx,r13
       call      qword ptr [7FFAB58CC078]
       jmp       near ptr M00_L34
M00_L76:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       cmp       byte ptr [r13+9D],0
       je        near ptr M00_L34
       jmp       short M00_L78
M00_L77:
       mov       ecx,100
       mov       rdx,27BD61D6F28
       call      qword ptr [7FFAB544DB00]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L76
M00_L78:
       mov       rcx,r12
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp-7C],eax
       mov       rcx,r15
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,[rbp-7C]
       mov       r8d,100
       mov       rcx,r13
       call      qword ptr [7FFAB58CC078]
       mov       rcx,r15
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[r15+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,[rbp-7C]
       mov       r8d,100
       call      qword ptr [7FFAB58CC0D8]
       jmp       near ptr M00_L34
M00_L79:
       xor       ecx,ecx
       xor       edx,edx
       jmp       near ptr M00_L35
M00_L80:
       lea       rcx,[rbp-60]
       mov       rdx,27BD61D0658
       call      qword ptr [7FFAB5844C60]
       jmp       near ptr M00_L36
M00_L81:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,38
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB544F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M00_L82
       mov       rcx,[rbp-0D8]
       call      qword ptr [7FFAB5847330]
M00_L82:
       nop
       add       rsp,38
       ret
; Total bytes of code 2909
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFB14E94D30
; Total bytes of code 18
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M02_L02
       test      r8b,18
       jne       short M02_L01
       test      r8b,4
       jne       short M02_L00
       test      r8,r8
       je        short M02_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M02_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M02_L05
M02_L00:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M02_L05
M02_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M02_L05
M02_L02:
       cmp       r8,40
       ja        short M02_L06
M02_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L09
M02_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L05:
       vzeroupper
       ret
M02_L06:
       cmp       r8,800
       ja        near ptr M02_L12
       cmp       r8,100
       jae       short M02_L10
M02_L07:
       mov       r9,r8
       shr       r9,6
M02_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L08
       and       r8,3F
       cmp       r8,10
       ja        short M02_L03
       jmp       short M02_L04
M02_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L04
M02_L10:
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
       jmp       short M02_L07
M02_L11:
       cmp       rcx,rdx
       jne       short M02_L12
       cmp       [rdx],dl
       jmp       near ptr M02_L05
M02_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFAB52266E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,3C5C3661E72B
       mov       [rbp],rax
       mov       rbx,rcx
       test      rbx,rbx
       je        short M03_L02
       mov       esi,[rbx+8]
       test      esi,esi
       je        short M03_L02
       xor       edx,edx
       nop
M03_L00:
       movzx     eax,word ptr [rbx+rdx*2+0C]
       cmp       eax,5C
       je        short M03_L04
       cmp       eax,2F
       je        short M03_L05
M03_L01:
       inc       edx
       cmp       esi,edx
       jg        short M03_L00
M03_L02:
       mov       rax,rbx
       mov       r8,3C5C3661E72B
       cmp       [rbp],r8
       je        short M03_L03
       call      CORINFO_HELP_FAIL_FAST
M03_L03:
       nop
       lea       rsp,[rbp+38]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M03_L04:
       test      edx,edx
       jle       short M03_L01
       lea       ecx,[rdx+1]
       cmp       esi,ecx
       jle       short M03_L01
       lea       ecx,[rdx+1]
       cmp       ecx,esi
       jae       near ptr M03_L17
       lea       ecx,[rdx+1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M03_L05
       cmp       ecx,2F
       jne       short M03_L01
M03_L05:
       test      [rsp],esp
       sub       rsp,210
       lea       rdx,[rsp+20]
       mov       [rbp+8],rdx
       mov       dword ptr [rbp+10],104
       lea       rdx,[rbp+8]
       lea       rcx,[rbp+18]
       call      qword ptr [7FFAB5A269E8]
       xor       edi,edi
       movzx     ecx,word ptr [rbx+0C]
       cmp       ecx,5C
       je        short M03_L06
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M03_L07
M03_L06:
       mov       edi,1
       mov       ecx,[rbp+20]
       mov       rdx,[rbp+28]
       mov       eax,[rbp+30]
       cmp       ecx,eax
       jae       near ptr M03_L15
       mov       eax,ecx
       mov       word ptr [rdx+rax*2],5C
       inc       ecx
       mov       [rbp+20],ecx
M03_L07:
       cmp       esi,edi
       jg        short M03_L13
M03_L08:
       lea       rcx,[rbp+18]
       call      qword ptr [7FFAB55A5500]; System.Text.ValueStringBuilder.ToString()
       mov       r8,3C5C3661E72B
       cmp       [rbp],r8
       je        short M03_L09
       call      CORINFO_HELP_FAIL_FAST
M03_L09:
       nop
       lea       rsp,[rbp+38]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M03_L10:
       mov       eax,5C
M03_L11:
       mov       ecx,[rbp+20]
       mov       rdx,[rbp+28]
       mov       r8d,[rbp+30]
       cmp       ecx,r8d
       jae       short M03_L16
       mov       r8d,ecx
       mov       [rdx+r8*2],ax
       inc       ecx
       mov       [rbp+20],ecx
M03_L12:
       inc       edi
       cmp       esi,edi
       jle       short M03_L08
M03_L13:
       mov       ecx,edi
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M03_L14
       cmp       eax,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M03_L11
M03_L14:
       lea       eax,[rdi+1]
       cmp       esi,eax
       jle       short M03_L10
       lea       ecx,[rdi+1]
       cmp       ecx,esi
       jae       short M03_L17
       lea       ecx,[rdi+1]
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M03_L12
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       short M03_L12
       jmp       short M03_L10
M03_L15:
       lea       rcx,[rbp+18]
       mov       edx,5C
       call      qword ptr [7FFAB58C7F78]
       jmp       near ptr M03_L07
M03_L16:
       lea       rcx,[rbp+18]
       mov       edx,eax
       call      qword ptr [7FFAB58C7F78]
       jmp       short M03_L12
M03_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 451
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
       je        short M04_L02
       lea       rsi,[rbx+0C]
       mov       rcx,rsi
       mov       edi,[rbx+8]
       mov       eax,edi
       mov       [rsp+20],rcx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      qword ptr [7FFAB544F168]; System.IO.PathInternal.IsEffectivelyEmpty(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       short M04_L03
       mov       rcx,rsi
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFAB544F198]; System.SpanHelpers.NonPackedContainsValueType[[System.Int16, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       test      eax,eax
       jne       near ptr M04_L04
       mov       [rsp+20],rsi
       mov       [rsp+28],edi
       lea       rcx,[rsp+20]
       call      qword ptr [7FFAB544F1C8]; System.IO.PathInternal.IsExtended(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       short M04_L00
       mov       rcx,rbx
       call      qword ptr [7FFAB544F1E0]; System.IO.PathHelper.Normalize(System.String)
       jmp       short M04_L01
M04_L00:
       mov       rax,rbx
M04_L01:
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L02:
       mov       ecx,1AC3E
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rcx,rax
       call      qword ptr [7FFAB58C43D8]
       int       3
M04_L03:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFAB58C6D00]
       mov       rsi,rax
       mov       ecx,1AC3E
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFAB55A6340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFAB58C6D18]
       mov       rsi,rax
       mov       ecx,1AC3E
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFAB55A6340]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 301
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
       sub       rsp,128
       vzeroupper
       lea       rbp,[rsp+160]
       xor       eax,eax
       mov       [rbp-118],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M05_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M05_L00
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-108]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-0F0],rdx
       mov       rdx,rbp
       mov       [rbp-0E0],rdx
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-90],ymm0
       vmovdqu   xmmword ptr [rbp-7C],xmm0
       lea       rdx,[rbp-90]
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFAB544F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       je        near ptr M05_L04
M05_L01:
       mov       rcx,offset MT_System.Collections.Generic.List<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,23B41400230
       mov       rdx,[rcx]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp-120],r14
       xor       r15d,r15d
       mov       r13d,[rbx+8]
       cmp       r13d,2
       jl        short M05_L02
       lea       rcx,[rbx+0C]
       mov       eax,[rbx+8]
       mov       [rbp-118],rcx
       mov       [rbp-110],r13d
       lea       rcx,[rbp-118]
       call      qword ptr [7FFAB57CF8A0]; System.IO.PathInternal.EndsInDirectorySeparator(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       near ptr M05_L06
       mov       rcx,7FFAB5942238
       call      CORINFO_HELP_COUNTPROFILE32
M05_L02:
       lea       rcx,[rbx+0C]
       mov       eax,[rbx+8]
       mov       [rbp-118],rcx
       mov       [rbp-110],eax
       lea       rcx,[rbp-118]
       call      qword ptr [7FFAB57CF8B8]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       mov       r12d,eax
       cmp       r13d,r12d
       jle       near ptr M05_L21
       dec       r13d
M05_L03:
       cmp       r13d,r12d
       jl        near ptr M05_L34
       test      r15d,r15d
       jne       near ptr M05_L20
       lea       r8d,[r13+1]
       cmp       [rbx+8],r8d
       jae       short M05_L07
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFAB58C7F48]
       int       3
M05_L04:
       mov       ecx,[rbp-90]
       cmp       ecx,0FFFFFFFF
       je        near ptr M05_L01
       test      cl,10
       je        near ptr M05_L01
       mov       rcx,7FFAB5942230
       call      CORINFO_HELP_COUNTPROFILE32
M05_L05:
       nop
       add       rsp,128
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L06:
       mov       rcx,7FFAB5942234
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       jmp       near ptr M05_L02
M05_L07:
       test      r8d,r8d
       je        short M05_L09
       cmp       [rbx+8],r8d
       je        short M05_L08
       mov       eax,r8d
       mov       [rbp-98],rax
       movsxd    rcx,r8d
       call      qword ptr [7FFAB5226670]; System.String.FastAllocateString(IntPtr)
       mov       [rbp-140],rax
       cmp       [rax],al
       lea       rcx,[rax+0C]
       lea       rdx,[rbx+0C]
       mov       r8,[rbp-98]
       add       r8,r8
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,[rbp-140]
       jmp       short M05_L10
M05_L08:
       mov       rax,rbx
       jmp       short M05_L10
M05_L09:
       mov       rax,27BD61D0008
M05_L10:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-0C0],ymm0
       vmovdqu   xmmword ptr [rbp-0AC],xmm0
       lea       rdx,[rbp-0C0]
       mov       [rbp-138],rax
       mov       rcx,rax
       mov       r8d,1
       call      qword ptr [7FFAB544F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       jne       short M05_L11
       cmp       dword ptr [rbp-0C0],0FFFFFFFF
       je        short M05_L11
       test      byte ptr [rbp-0C0],10
       jne       short M05_L14
M05_L11:
       inc       dword ptr [r14+14]
       mov       rcx,[r14+8]
       mov       edx,[r14+10]
       mov       eax,[rcx+8]
       cmp       eax,edx
       jbe       short M05_L15
       lea       eax,[rdx+1]
       mov       [r14+10],eax
       mov       edx,edx
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,[rbp-138]
       call      CORINFO_HELP_ASSIGN_REF
M05_L12:
       cmp       r13d,r12d
       jle       near ptr M05_L19
       mov       ecx,r13d
       or        ecx,r12d
       jl        short M05_L17
       cmp       [rbx+8],r13d
       jle       short M05_L17
M05_L13:
       mov       ecx,r13d
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M05_L18
       cmp       eax,2F
       je        short M05_L18
       mov       rcx,7FFAB5942240
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       cmp       r13d,r12d
       jle       short M05_L19
       jmp       short M05_L13
M05_L14:
       mov       rcx,7FFAB594223C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r15d,1
       jmp       short M05_L12
M05_L15:
       mov       rcx,r14
       mov       rdx,[rbp-138]
       call      qword ptr [7FFAB539E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       jmp       short M05_L12
M05_L16:
       mov       rcx,7FFAB5942240
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       cmp       r13d,r12d
       jle       short M05_L19
M05_L17:
       cmp       r13d,[rbx+8]
       jae       near ptr M05_L47
       mov       ecx,r13d
       movzx     eax,word ptr [rbx+rcx*2+0C]
       cmp       eax,5C
       je        short M05_L18
       cmp       eax,2F
       jne       short M05_L16
M05_L18:
       mov       rcx,7FFAB5942244
       call      CORINFO_HELP_COUNTPROFILE32
M05_L19:
       mov       rcx,7FFAB5942248
       call      CORINFO_HELP_COUNTPROFILE32
       dec       r13d
       jmp       near ptr M05_L03
M05_L20:
       mov       rcx,7FFAB594224C
       call      CORINFO_HELP_COUNTPROFILE32
M05_L21:
       mov       r13d,[r14+10]
       mov       r12d,1
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       [rbp+10],rbx
       mov       [rbp-128],rbx
       mov       [rbp-48],rsi
       test      rsi,rsi
       jne       near ptr M05_L33
M05_L22:
       xor       r8d,r8d
M05_L23:
       mov       dword ptr [rbp-60],18
       mov       [rbp-58],r8
       xor       ecx,ecx
       mov       [rbp-50],ecx
M05_L24:
       mov       ecx,[r14+10]
       test      ecx,ecx
       jle       near ptr M05_L30
       lea       r8d,[rcx-1]
       mov       r10d,r8d
       cmp       r10d,ecx
       jae       near ptr M05_L41
       mov       rcx,[r14+8]
       cmp       r10d,[rcx+8]
       jae       near ptr M05_L47
       mov       rsi,[rcx+r10*8+10]
       mov       [rbp-130],rsi
       mov       [r14+10],r8d
       mov       rcx,[r14+8]
       movsxd    r8,dword ptr [r14+10]
       mov       r10d,[rcx+8]
       cmp       r8,r10
       jae       near ptr M05_L47
       xor       r10d,r10d
       mov       [rcx+r8*8+10],r10
       inc       dword ptr [r14+14]
       mov       rcx,rsi
       call      qword ptr [7FFAB57CF900]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       test      rax,rax
       je        near ptr M05_L28
       add       rax,0C
       mov       r12,rax
M05_L25:
       mov       [rbp-0C8],r12
       xor       ecx,ecx
       mov       rax,7FFB35285DA0
       call      rax
       lea       rdx,[rbp-60]
       mov       rcx,r12
       mov       rax,7FFAB531ADB0
       mov       [rbp-0F8],rax
       lea       rax,[M05_L26]
       mov       [rbp-0E8],rax
       lea       rax,[rbp-108]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFB35295130
       call      rax
M05_L26:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFB15153B10],0
       je        short M05_L27
       call      qword ptr [7FFB15142648]; CORINFO_HELP_STOP_FOR_GC
M05_L27:
       mov       rcx,[rbp-100]
       mov       [rdi+8],rcx
       mov       ebx,eax
       mov       rax,7FFB35285CE0
       call      rax
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-0C8],rax
       call      00007FFB14E91B60
       test      ebx,ebx
       setne     r12b
       movzx     r12d,r12b
       test      ebx,ebx
       je        short M05_L29
       mov       rcx,7FFAB5942264
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L28:
       xor       r12d,r12d
       jmp       near ptr M05_L25
M05_L29:
       mov       ebx,[rbp-3C]
       test      ebx,ebx
       jne       near ptr M05_L37
       call      00007FFB14E91B40
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0B7
       jne       near ptr M05_L36
       mov       rcx,[rbp-130]
       call      qword ptr [7FFAB544F228]; System.IO.FileSystem.FileExists(System.String)
       test      eax,eax
       jne       near ptr M05_L39
       lea       rdx,[rbp-68]
       mov       rcx,[rbp-130]
       call      qword ptr [7FFAB58C7FD8]
       test      eax,eax
       je        near ptr M05_L38
       mov       rcx,7FFAB5942278
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L30:
       mov       rbx,[rbp+10]
       xor       ecx,ecx
       mov       [rbp-48],rcx
       test      r13d,r13d
       je        near ptr M05_L42
M05_L31:
       test      r12d,r12d
       je        near ptr M05_L45
M05_L32:
       mov       rcx,7FFAB5942284
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L05
M05_L33:
       cmp       dword ptr [rsi+8],0
       jne       short M05_L35
       mov       rcx,7FFAB5942250
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L22
M05_L34:
       mov       rcx,7FFAB5942254
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L21
M05_L35:
       mov       rcx,7FFAB5942258
       call      CORINFO_HELP_COUNTPROFILE32
       add       rsi,10
       mov       r8,rsi
       jmp       near ptr M05_L23
M05_L36:
       mov       rcx,7FFAB594225C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ebx,[rbp-68]
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L37:
       mov       rcx,7FFAB5942260
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L38:
       cmp       dword ptr [rbp-68],5
       jne       short M05_L40
       mov       rcx,7FFAB5942268
       call      CORINFO_HELP_COUNTPROFILE32
M05_L39:
       mov       rcx,7FFAB594226C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ebx,[rbp-68]
       mov       rsi,[rbp-130]
       mov       [rbp-3C],ebx
       mov       [rbp-128],rsi
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L40:
       mov       rcx,7FFAB5942274
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-3C],ebx
       mov       r14,[rbp-120]
       jmp       near ptr M05_L24
M05_L41:
       call      qword ptr [7FFAB584F6C0]
       int       3
M05_L42:
       test      r15d,r15d
       jne       short M05_L43
       mov       rcx,rbx
       call      qword ptr [7FFAB58CC000]
       mov       r12,rax
       lea       rdx,[rbp-0D0]
       mov       rcx,r12
       call      qword ptr [7FFAB58C7FD8]
       test      eax,eax
       jne       short M05_L44
       mov       rdx,r12
       mov       ecx,3
       xor       r8d,r8d
       call      qword ptr [7FFAB58C6A60]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M05_L43:
       mov       rcx,7FFAB5942270
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L31
M05_L44:
       mov       rcx,7FFAB594227C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L05
M05_L45:
       mov       eax,[rbp-3C]
       test      eax,eax
       je        short M05_L46
       mov       ecx,eax
       mov       rdx,[rbp-128]
       xor       r8d,r8d
       call      qword ptr [7FFAB58C6A60]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M05_L46:
       mov       rcx,7FFAB5942280
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L32
M05_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1804
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       r8d,eax
       ja        short M06_L00
       mov       rcx,[rcx]
       mov       r10d,r8d
       lea       rcx,[rcx+r10*2]
       sub       eax,r8d
       mov       [rdx],rcx
       mov       [rdx+8],eax
       mov       rax,rdx
       add       rsp,28
       ret
M06_L00:
       call      qword ptr [7FFAED3FF2C0]
       int       3
; Total bytes of code 46
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       byte ptr [rbx+14],0
       jne       short M07_L01
       test      rdx,rdx
       je        short M07_L01
       lea       r8,[rbx+18]
       mov       ecx,[rbx+10]
       mov       eax,[r8+8]
       cmp       ecx,eax
       ja        short M07_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M07_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFAB5397198]
       int       3
M07_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB58CC0F0]
; Total bytes of code 105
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
       ja        short M08_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M08_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFAB5397198]
       int       3
M08_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB5844C60]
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
       mov       rax,7FFAB5804438
       mov       [rbp-70],rax
       lea       rax,[M09_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFB34DF8980
       call      rax
M09_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFB15153B10],0
       je        short M09_L01
       call      qword ptr [7FFB15142648]; CORINFO_HELP_STOP_FOR_GC
M09_L01:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       mov       esi,eax
       test      esi,esi
       jne       short M09_L02
       mov       rcx,7FFAB5943114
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
M09_L02:
       mov       rcx,7FFAB5943110
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,esi
       call      qword ptr [7FFAB58CC108]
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
       jne       near ptr M10_L04
M10_L00:
       mov       rcx,offset MT_System.Guid
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       vmovups   xmm0,[rsi]
       vmovups   [rbp+8],xmm0
       lea       rcx,[rbx+18]
       mov       edx,[rbx+10]
       mov       r14d,[rcx+8]
       cmp       edx,r14d
       ja        near ptr M10_L06
       mov       rcx,[rcx]
       mov       eax,edx
       lea       r15,[rcx+rax*2]
       sub       r14d,edx
       test      rdi,rdi
       jne       near ptr M10_L03
       xor       r13d,r13d
       xor       r12d,r12d
M10_L01:
       mov       rcx,rbp
       mov       rdx,7FFAB5943248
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
       mov       r11,7FFAB5170BA0
       call      qword ptr [r11]
       test      eax,eax
       je        short M10_L05
       mov       rcx,7FFAB5943350
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rsp+50]
       add       [rbx+10],eax
M10_L02:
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
M10_L03:
       lea       r13,[rdi+0C]
       mov       r12d,[rdi+8]
       jmp       near ptr M10_L01
M10_L04:
       mov       rcx,7FFAB5943240
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFAB58CC120]
       jmp       short M10_L02
M10_L05:
       mov       rcx,7FFAB5943244
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       call      qword ptr [7FFAB57CF630]
       jmp       near ptr M10_L00
M10_L06:
       call      qword ptr [7FFAB5397198]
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
       ja        near ptr M11_L16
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
       je        near ptr M11_L03
       mov       rcx,23B41400C88
       mov       rbx,[rcx]
       mov       ecx,[rbp+8]
       dec       ecx
       or        ecx,0F
       xor       esi,esi
       lzcnt     esi,ecx
       xor       esi,1F
       add       esi,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+38]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M11_L17
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M11_L17
M11_L00:
       mov       rax,[rax+10]
       test      rax,rax
       je        near ptr M11_L18
M11_L01:
       xor       r14d,r14d
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,esi
       jbe       short M11_L02
       mov       r14d,1
       mov       ecx,10
       shlx      ecx,ecx,esi
       cmp       [rbp+8],ecx
       jne       near ptr M11_L19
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
       jne       short M11_L04
M11_L02:
       mov       rcx,23B41400C90
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       jne       near ptr M11_L29
M11_L03:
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
M11_L04:
       mov       rcx,[rbx+10]
       cmp       esi,[rcx+8]
       jae       near ptr M11_L32
       mov       edx,esi
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       je        near ptr M11_L20
M11_L05:
       mov       r15,[rax+8]
       test      byte ptr [7FFAB5942DC0],1
       je        near ptr M11_L21
M11_L06:
       cmp       byte ptr [7FFAB516B19C],0
       je        near ptr M11_L22
       call      qword ptr [7FFAB58CC090]
       mov       r13d,eax
M11_L07:
       test      byte ptr [7FFAB5942C50],1
       je        near ptr M11_L24
M11_L08:
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFAB516B190]
       mov       r13d,edx
       mov       eax,[r15+8]
       mov       [rsp+44],eax
       test      eax,eax
       jle       near ptr M11_L28
       mov       [rsp+40],eax
M11_L09:
       cmp       r13d,eax
       jae       near ptr M11_L32
       mov       ecx,r13d
       mov       r8,[r15+rcx*8+10]
       mov       [rsp+38],r8
       cmp       [r8],r8b
       xor       r10d,r10d
       mov       [rsp+60],r10d
       mov       rcx,r8
       call      00007FFB14E9DBB0
       test      eax,eax
       jne       short M11_L10
       mov       rcx,[rsp+38]
       call      qword ptr [7FFAB58C4618]
M11_L10:
       mov       rax,[rsp+38]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+5C],r8d
       cmp       [rcx+8],r8d
       jbe       short M11_L12
       test      r8d,r8d
       je        short M11_L15
M11_L11:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+5C]
       inc       ecx
       mov       rax,[rsp+38]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+60],1
M11_L12:
       mov       rcx,rax
       call      00007FFB14E9DAD0
       test      eax,eax
       jne       near ptr M11_L25
M11_L13:
       cmp       dword ptr [rsp+60],0
       je        near ptr M11_L26
       mov       r15d,1
M11_L14:
       jmp       near ptr M11_L02
M11_L15:
       xor       edx,edx
       mov       [rax+14],edx
       jmp       short M11_L11
M11_L16:
       call      qword ptr [7FFAB5397198]
       int       3
M11_L17:
       mov       ecx,3
       call      qword ptr [7FFAB58C4B10]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M11_L00
M11_L18:
       mov       rcx,rbx
       call      qword ptr [7FFAB544CE88]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       jmp       near ptr M11_L01
M11_L19:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFAB58CC330]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFAB55A6340]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M11_L20:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFAB58CC348]
       jmp       near ptr M11_L05
M11_L21:
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M11_L06
M11_L22:
       mov       ecx,0A
       call      qword ptr [7FFAB58CC0A8]
       mov       r13d,[rax+10]
       mov       ecx,0A
       call      qword ptr [7FFAB58CC0A8]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M11_L23
       call      qword ptr [7FFAB58CC0C0]
       mov       r13d,eax
       jmp       near ptr M11_L07
M11_L23:
       sar       r13d,10
       jmp       near ptr M11_L07
M11_L24:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M11_L08
M11_L25:
       mov       ecx,eax
       mov       rdx,[rsp+38]
       call      qword ptr [7FFAB58C43F0]
       jmp       near ptr M11_L13
M11_L26:
       inc       r13d
       mov       ecx,[rsp+44]
       cmp       ecx,r13d
       jne       short M11_L27
       xor       r13d,r13d
M11_L27:
       mov       edx,[rsp+40]
       dec       edx
       mov       [rsp+40],edx
       mov       eax,ecx
       jne       near ptr M11_L09
M11_L28:
       xor       r15d,r15d
       jmp       near ptr M11_L14
M11_L29:
       cmp       dword ptr [rbp+8],0
       je        near ptr M11_L03
       mov       rcx,rbp
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       eax,[rbp+8]
       mov       [rsp+64],eax
       mov       rcx,rbx
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rsp+64]
       mov       edx,3
       call      qword ptr [7FFAB58C4E10]
       test      r15d,r14d
       jne       near ptr M11_L03
       mov       rcx,rbp
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       ebp,[rbp+8]
       mov       rcx,rbx
       call      qword ptr [7FFAB565DB00]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r14d,r14d
       jne       short M11_L30
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M11_L31
M11_L30:
       mov       ecx,esi
       xor       edx,edx
M11_L31:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,r15d
       mov       r8d,ebp
       call      qword ptr [7FFAB58CC360]
       jmp       near ptr M11_L03
M11_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1042
```
```assembly
; System.IO.Path.Combine(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       mov       [rsp+40],rax
       test      rcx,rcx
       je        near ptr M12_L08
       test      rdx,rdx
       je        near ptr M12_L09
       cmp       dword ptr [rcx+8],0
       je        near ptr M12_L07
       mov       ebx,[rdx+8]
       test      ebx,ebx
       je        near ptr M12_L06
       lea       rax,[rdx+0C]
       mov       r8d,ebx
       movzx     r10d,word ptr [rax]
       cmp       r10d,5C
       je        near ptr M12_L07
       cmp       r10d,2F
       je        near ptr M12_L07
       cmp       r8d,2
       jl        short M12_L00
       movzx     r8d,word ptr [rax]
       or        r8d,20
       add       r8d,0FFFFFF9F
       cmp       r8d,19
       ja        short M12_L00
       cmp       word ptr [rax+2],3A
       je        near ptr M12_L07
M12_L00:
       lea       rsi,[rcx+0C]
       mov       edi,[rcx+8]
       lea       rbp,[rdx+0C]
       lea       edx,[rdi-1]
       movzx     edx,word ptr [rsi+rdx*2]
       cmp       edx,5C
       je        near ptr M12_L05
       cmp       edx,2F
       je        near ptr M12_L05
       movzx     edx,word ptr [rbp]
       cmp       edx,5C
       je        near ptr M12_L04
       cmp       edx,2F
       sete      dl
       movzx     edx,dl
M12_L01:
       test      edx,edx
       jne       near ptr M12_L05
       mov       edx,edi
       add       edx,1
       jo        near ptr M12_L12
       add       edx,ebx
       jo        near ptr M12_L12
       test      edx,edx
       je        near ptr M12_L10
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFB14E94D30
       mov       r14,rax
       lea       r15,[r14+0C]
       mov       r13d,[r14+8]
       cmp       edi,r13d
       ja        near ptr M12_L11
       mov       r12d,edi
       add       r12,r12
       mov       r8,r12
       mov       rcx,r15
       mov       rdx,rsi
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       r15,r12
       sub       r13d,edi
       je        near ptr M12_L11
       mov       word ptr [r15],5C
       lea       rcx,[r15+2]
       dec       r13d
       cmp       ebx,r13d
       ja        near ptr M12_L11
       mov       r8d,ebx
       add       r8,r8
       mov       rdx,rbp
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M12_L02:
       mov       rax,r14
M12_L03:
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M12_L04:
       mov       edx,1
       jmp       near ptr M12_L01
M12_L05:
       mov       [rsp+38],rsi
       mov       [rsp+40],edi
       mov       [rsp+28],rbp
       mov       [rsp+30],ebx
       lea       rcx,[rsp+38]
       lea       rdx,[rsp+28]
       call      qword ptr [7FFAB55ADC38]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       jmp       short M12_L03
M12_L06:
       mov       rax,rcx
       jmp       short M12_L03
M12_L07:
       mov       rax,rdx
       jmp       short M12_L03
M12_L08:
       mov       ecx,1C47E
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rcx,rax
       call      qword ptr [7FFAB58C43D8]
       int       3
M12_L09:
       mov       ecx,1C48A
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rcx,rax
       call      qword ptr [7FFAB58C43D8]
       int       3
M12_L10:
       mov       r14,27BD61D0008
       jmp       near ptr M12_L02
M12_L11:
       call      qword ptr [7FFAB565D458]
       int       3
M12_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 510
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
       je        short M13_L02
       cmp       dword ptr [rbx+8],0
       je        short M13_L02
       test      r9,r9
       je        short M13_L03
       test      rdx,rdx
       jne       short M13_L01
       xor       r8d,r8d
       xor       ecx,ecx
M13_L00:
       mov       [rsp+20],r8
       mov       [rsp+28],ecx
       lea       r8,[rsp+20]
       mov       rcx,rbx
       mov       edx,2
       call      qword ptr [7FFAB5847408]; System.IO.File.WriteToFile(System.String, System.IO.FileMode, System.ReadOnlySpan`1<Char>, System.Text.Encoding)
       nop
       add       rsp,30
       pop       rbx
       ret
M13_L01:
       lea       r8,[rdx+0C]
       mov       ecx,[rdx+8]
       jmp       short M13_L00
M13_L02:
       mov       ecx,1AC3E
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB58C7B40]
       int       3
M13_L03:
       mov       ecx,1C2B0
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rcx,rax
       call      qword ptr [7FFAB58C43D8]
       int       3
; Total bytes of code 153
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M14_L00
       add       rsp,28
       ret
M14_L00:
       call      qword ptr [7FFAED411910]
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
       mov       rax,3C5C3661E72B
       mov       [rbp-38],rax
       mov       rbx,rcx
       cmp       dword ptr [rbx+28],0FFFFFFFF
       jne       near ptr M15_L15
       mov       rsi,[rbx+8]
       lea       rdi,[rbx+30]
       xor       r14d,r14d
       test      rsi,rsi
       je        short M15_L01
       cmp       dword ptr [rsi+8],0
       je        short M15_L01
       mov       r15d,[rsi+8]
       dec       r15d
       cmp       r15d,[rsi+8]
       jae       near ptr M15_L21
       mov       ecx,r15d
       movzx     ecx,word ptr [rsi+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M15_L19
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M15_L00:
       test      ecx,ecx
       jne       near ptr M15_L20
M15_L01:
       mov       r15,rsi
M15_L02:
       xor       ecx,ecx
       mov       [rbp-298],rcx
       mov       [rbp-294],ecx
       call      00007FFAB5218D20
       lea       rdx,[rbp-294]
       mov       ecx,1
       call      00007FFAB5218D38
       mov       esi,eax
       call      00007FFAB5218D50
       mov       ecx,eax
       call      00007FFB14E91B60
       test      esi,esi
       setne     cl
       movzx     ecx,cl
       mov       [rbp-298],cl
       movzx     ecx,byte ptr [rbp-298]
       mov       [rbp-2B4],cl
       mov       ecx,[rbp-294]
       mov       [rbp-2B8],ecx
       test      r15,r15
       je        short M15_L03
       mov       ecx,[r15+8]
       cmp       ecx,104
       jge       near ptr M15_L07
       test      ecx,ecx
       je        short M15_L03
       dec       ecx
       movzx     ecx,word ptr [r15+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M15_L07
       cmp       ecx,2E
       je        short M15_L07
M15_L03:
       mov       rax,r15
M15_L04:
       mov       [rbp-2A0],rdi
       mov       rsi,rdi
       test      rax,rax
       je        short M15_L06
       add       rax,0C
       mov       r13,rax
M15_L05:
       mov       [rbp-2A8],r13
       xor       ecx,ecx
       call      00007FFAB5218D20
       mov       rcx,r13
       mov       r8,rsi
       xor       edx,edx
       call      00007FFAB5218F90
       mov       esi,eax
       call      00007FFAB5218D50
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2A8],rax
       mov       [rbp-2A0],rax
       call      00007FFB14E91B60
       test      esi,esi
       jne       near ptr M15_L11
       call      00007FFB14E91B40
       mov       r14d,eax
       mov       ecx,r14d
       call      qword ptr [7FFAB57CF888]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M15_L11
       jmp       short M15_L08
M15_L06:
       xor       r13d,r13d
       jmp       short M15_L05
M15_L07:
       mov       rcx,r15
       call      qword ptr [7FFAB57CF900]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       jmp       near ptr M15_L04
M15_L08:
       lea       rcx,[rbp-288]
       mov       edx,250
       call      qword ptr [7FFAB52257E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-288]
       mov       rcx,r15
       call      qword ptr [7FFAB58C7438]
       mov       [rbp-2D0],rax
       mov       rcx,[rbp-2D0]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB53203A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M15_L09
       call      00007FFB14E91B40
       mov       r14d,eax
       jmp       short M15_L10
M15_L09:
       xor       r14d,r14d
       lea       rdx,[rbp-288]
       mov       rcx,rdi
       call      qword ptr [7FFAB58C7450]
       nop
M15_L10:
       mov       rcx,[rbp-2D0]
       mov       edx,1
       call      qword ptr [7FFAB522C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-2D0]
       call      qword ptr [7FFAB5227AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M15_L11:
       cmp       byte ptr [rbp-2B4],0
       je        short M15_L12
       xor       ecx,ecx
       mov       [rbp-2B0],ecx
       call      00007FFAB5218D20
       lea       rdx,[rbp-2B0]
       mov       ecx,[rbp-2B8]
       call      00007FFAB5218D38
       call      00007FFAB5218D50
       mov       ecx,eax
       call      00007FFB14E91B60
M15_L12:
       test      r14d,r14d
       jne       short M15_L17
M15_L13:
       mov       eax,r14d
M15_L14:
       mov       [rbx+28],eax
M15_L15:
       cmp       dword ptr [rbx+28],0
       jne       near ptr M15_L23
       mov       eax,[rbx+30]
       cmp       eax,0FFFFFFFF
       je        near ptr M15_L23
       test      al,10
       sete      al
       movzx     eax,al
M15_L16:
       mov       [rbp-28C],eax
       jmp       short M15_L24
M15_L17:
       lea       eax,[r14-2]
       cmp       eax,1
       ja        short M15_L22
M15_L18:
       mov       dword ptr [rdi],0FFFFFFFF
       xor       eax,eax
       jmp       short M15_L14
M15_L19:
       mov       ecx,1
       jmp       near ptr M15_L00
M15_L20:
       lea       rcx,[rsi+0C]
       mov       r13d,[rsi+8]
       mov       [rbp-2C8],rcx
       mov       [rbp-2C0],r13d
       lea       rcx,[rbp-2C8]
       call      qword ptr [7FFAB57CF8B8]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r13d
       je        near ptr M15_L01
       mov       r8d,r15d
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFAB539F450]; System.String.Substring(Int32, Int32)
       mov       r15,rax
       jmp       near ptr M15_L02
M15_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M15_L22:
       cmp       r14d,15
       jne       near ptr M15_L13
       jmp       short M15_L18
M15_L23:
       xor       eax,eax
       jmp       short M15_L16
M15_L24:
       mov       eax,[rbp-28C]
       mov       r8,3C5C3661E72B
       cmp       [rbp-38],r8
       je        short M15_L25
       call      CORINFO_HELP_FAIL_FAST
M15_L25:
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
       je        short M15_L26
       mov       rcx,[rbp-2D0]
       mov       edx,1
       call      qword ptr [7FFAB522C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-2D0]
       call      qword ptr [7FFAB5227AE0]; System.GC.SuppressFinalize(System.Object)
M15_L26:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-2B4],0
       je        short M15_L27
       xor       ecx,ecx
       mov       [rbp-2B0],ecx
       call      00007FFAB5218D20
       lea       rdx,[rbp-2B0]
       mov       ecx,[rbp-2B8]
       call      00007FFAB5218D38
       call      00007FFAB5218D50
       mov       ecx,eax
       call      00007FFB14E91B60
M15_L27:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       xor       eax,eax
       mov       [rbp-28C],eax
       lea       rax,[M15_L24]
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
       je        short M16_L01
       cmp       dword ptr [rbx+8],0
       je        short M16_L01
       test      rsi,rsi
       je        short M16_L00
       cmp       dword ptr [rsi+8],0
       je        short M16_L00
       mov       rcx,rbx
       call      qword ptr [7FFAB544F150]; System.IO.Path.GetFullPath(System.String)
       mov       rbx,rax
       mov       rcx,rsi
       call      qword ptr [7FFAB544F150]; System.IO.Path.GetFullPath(System.String)
       mov       rsi,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB544F228]; System.IO.FileSystem.FileExists(System.String)
       test      eax,eax
       je        short M16_L02
       movzx     r8d,dil
       mov       rcx,rbx
       mov       rdx,rsi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFAB5847600]; System.IO.FileSystem.MoveFile(System.String, System.String, Boolean)
M16_L00:
       mov       ecx,1C3BC
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFAB58C7B40]
       int       3
M16_L01:
       mov       ecx,1C39E
       mov       rdx,7FFAB5164000
       call      qword ptr [7FFAB5447798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFAB58C7B40]
       int       3
M16_L02:
       mov       rcx,offset MT_System.IO.FileNotFoundException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFAB58CC8E8]
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [7FFAB58CC4B0]
       mov       rdx,rax
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFAB58CC900]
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
       mov       rax,3C5C3661E72B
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
       je        short M17_L01
       cmp       dword ptr [rdi+8],0
       je        short M17_L01
       mov       r13d,[rdi+8]
       dec       r13d
       cmp       r13d,[rdi+8]
       jae       near ptr M17_L30
       mov       ecx,r13d
       movzx     ecx,word ptr [rdi+rcx*2+0C]
       cmp       ecx,5C
       je        near ptr M17_L03
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M17_L00:
       test      ecx,ecx
       je        short M17_L01
       lea       rcx,[rdi+0C]
       mov       r12d,[rdi+8]
       mov       [rbp-308],rcx
       mov       [rbp-300],r12d
       lea       rcx,[rbp-308]
       call      qword ptr [7FFAB57CF8B8]; System.IO.PathInternal.GetRootLength(System.ReadOnlySpan`1<Char>)
       cmp       eax,r12d
       jne       near ptr M17_L04
M17_L01:
       mov       [rbp-320],rdi
M17_L02:
       xor       ecx,ecx
       mov       [rbp-2A0],rcx
       mov       [rbp-29C],ecx
       mov       rax,7FFB35285DA0
       call      rax
       lea       rdx,[rbp-29C]
       mov       ecx,1
       mov       rax,7FFB3528C0E0
       call      rax
       mov       ebx,eax
       mov       rax,7FFB35285CE0
       call      rax
       mov       ecx,eax
       call      00007FFB14E91B60
       test      ebx,ebx
       setne     al
       movzx     eax,al
       mov       [rbp-2A0],al
       movzx     eax,byte ptr [rbp-2A0]
       mov       [rbp-2F4],al
       mov       eax,[rbp-29C]
       mov       [rbp-2F8],eax
       cmp       dword ptr [7FFB15153B10],0
       je        short M17_L08
       jmp       near ptr M17_L28
M17_L03:
       mov       ecx,1
       jmp       near ptr M17_L00
M17_L04:
       mov       r8d,r13d
       cmp       [rdi+8],r8d
       jb        short M17_L07
       test      r8d,r8d
       je        short M17_L05
       cmp       [rdi+8],r8d
       jne       near ptr M17_L27
       jmp       near ptr M17_L26
M17_L05:
       mov       r12,27BD61D0008
M17_L06:
       mov       [rbp-320],r12
       jmp       near ptr M17_L02
M17_L07:
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFAB58C7F48]
       int       3
M17_L08:
       mov       r12,[rbp-320]
       test      r12,r12
       je        short M17_L09
       mov       ecx,[r12+8]
       cmp       ecx,104
       jge       near ptr M17_L15
       test      ecx,ecx
       je        short M17_L09
       dec       ecx
       movzx     ecx,word ptr [r12+rcx*2+0C]
       cmp       ecx,20
       je        near ptr M17_L15
       cmp       ecx,2E
       je        near ptr M17_L15
M17_L09:
       mov       [rbp-320],r12
       mov       rax,r12
M17_L10:
       mov       r14,[rbp-310]
       mov       [rbp-2A8],r14
       mov       rbx,r14
       test      rax,rax
       je        near ptr M17_L14
       add       rax,0C
       mov       rdi,rax
M17_L11:
       mov       [rbp-2B0],rdi
       xor       ecx,ecx
       mov       rax,7FFB35285DA0
       call      rax
       mov       rcx,rdi
       mov       r8,rbx
       xor       edx,edx
       mov       rax,7FFAB531B230
       mov       [rbp-2E0],rax
       lea       rax,[M17_L12]
       mov       [rbp-2D0],rax
       lea       rax,[rbp-2F0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFB35295350
       call      rax
M17_L12:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFB15153B10],0
       je        short M17_L13
       call      qword ptr [7FFB15142648]; CORINFO_HELP_STOP_FOR_GC
M17_L13:
       mov       rcx,[rbp-2E8]
       mov       [rsi+8],rcx
       mov       ebx,eax
       mov       rax,7FFB35285CE0
       call      rax
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp-2B0],rax
       mov       [rbp-2A8],rax
       call      00007FFB14E91B60
       test      ebx,ebx
       jne       near ptr M17_L19
       call      00007FFB14E91B40
       mov       r15d,eax
       mov       ecx,r15d
       call      qword ptr [7FFAB57CF888]; System.IO.FileSystem.IsPathUnreachableError(Int32)
       test      eax,eax
       jne       near ptr M17_L19
       jmp       short M17_L16
M17_L14:
       xor       edi,edi
       jmp       near ptr M17_L11
M17_L15:
       mov       rcx,r12
       call      qword ptr [7FFAB57CF900]; System.IO.PathInternal.EnsureExtendedPrefix(System.String)
       mov       [rbp-320],r12
       jmp       near ptr M17_L10
M17_L16:
       lea       rcx,[rbp-290]
       mov       edx,250
       call      qword ptr [7FFAB52257E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-320]
       call      qword ptr [7FFAB58C7438]
       mov       [rbp-318],rax
       mov       rcx,[rbp-318]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB53203A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       je        short M17_L17
       call      00007FFB14E91B40
       mov       r15d,eax
       jmp       short M17_L18
M17_L17:
       xor       r15d,r15d
       lea       rdx,[rbp-290]
       mov       rcx,[rbp-310]
       call      qword ptr [7FFAB58C7450]
       nop
M17_L18:
       mov       rcx,[rbp-318]
       mov       edx,1
       call      qword ptr [7FFAB522C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-318]
       call      qword ptr [7FFAB5227AE0]; System.GC.SuppressFinalize(System.Object)
       nop
M17_L19:
       cmp       byte ptr [rbp-2F4],0
       je        short M17_L20
       xor       ecx,ecx
       mov       [rbp-2B8],ecx
       call      00007FFAB5218D20
       lea       rdx,[rbp-2B8]
       mov       ecx,[rbp-2F8]
       call      00007FFAB5218D38
       call      00007FFAB5218D50
       mov       ecx,eax
       call      00007FFB14E91B60
M17_L20:
       test      r15d,r15d
       jne       short M17_L24
M17_L21:
       mov       eax,r15d
M17_L22:
       mov       rbx,[rbp-328]
       mov       [rbx+28],eax
       mov       r8,3C5C3661E72B
       cmp       [rbp-40],r8
       je        short M17_L23
       call      CORINFO_HELP_FAIL_FAST
M17_L23:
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
M17_L24:
       lea       eax,[r15-2]
       cmp       eax,1
       ja        short M17_L29
M17_L25:
       mov       r14,[rbp-310]
       mov       dword ptr [r14],0FFFFFFFF
       xor       eax,eax
       jmp       short M17_L22
M17_L26:
       mov       r12,rdi
       jmp       near ptr M17_L06
M17_L27:
       mov       r13d,r8d
       mov       ecx,r8d
       call      qword ptr [7FFAB5226670]; System.String.FastAllocateString(IntPtr)
       mov       r12,rax
       cmp       [r12],r12b
       lea       rcx,[r12+0C]
       lea       rdx,[rdi+0C]
       lea       r8,[r13+r13]
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M17_L06
M17_L28:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M17_L08
M17_L29:
       cmp       r15d,15
       jne       near ptr M17_L21
       jmp       short M17_L25
M17_L30:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp-318],0
       je        short M17_L31
       mov       rcx,[rbp-318]
       mov       edx,1
       call      qword ptr [7FFAB522C768]; System.Runtime.InteropServices.SafeHandle.InternalRelease(Boolean)
       mov       rcx,[rbp-318]
       call      qword ptr [7FFAB5227AE0]; System.GC.SuppressFinalize(System.Object)
M17_L31:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp-2F4],0
       je        short M17_L32
       xor       ecx,ecx
       mov       [rbp-2B8],ecx
       call      00007FFAB5218D20
       lea       rdx,[rbp-2B8]
       mov       ecx,[rbp-2F8]
       call      00007FFAB5218D38
       call      00007FFAB5218D50
       mov       ecx,eax
       call      00007FFB14E91B60
M17_L32:
       nop
       add       rsp,28
       ret
; Total bytes of code 1242
```
```assembly
; System.IO.File.Exists(System.String)
       push      rbp
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+50]
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M18_L04
       cmp       dword ptr [rbx+8],0
       je        near ptr M18_L06
       mov       rcx,rbx
       call      qword ptr [7FFAB544F150]; System.IO.Path.GetFullPath(System.String)
       mov       rbx,rax
       mov       ecx,[rbx+8]
       test      ecx,ecx
       jle       short M18_L00
       dec       ecx
       movzx     ecx,word ptr [rbx+rcx*2+0C]
       cmp       ecx,5C
       je        short M18_L03
       cmp       ecx,2F
       je        short M18_L03
       mov       rcx,7FFAB59F1BA8
       call      CORINFO_HELP_COUNTPROFILE32
M18_L00:
       mov       rcx,7FFAB59F1BAC
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-30],ymm0
       vmovdqu   xmmword ptr [rbp-1C],xmm0
       lea       rdx,[rbp-30]
       mov       rcx,rbx
       mov       r8d,1
       call      qword ptr [7FFAB544F240]; System.IO.FileSystem.FillAttributeInfo(System.String, WIN32_FILE_ATTRIBUTE_DATA ByRef, Boolean)
       test      eax,eax
       je        short M18_L05
M18_L01:
       xor       ebx,ebx
M18_L02:
       jmp       short M18_L07
M18_L03:
       mov       rcx,7FFAB59F1BA4
       call      CORINFO_HELP_COUNTPROFILE32
M18_L04:
       xor       ebx,ebx
       jmp       short M18_L07
M18_L05:
       mov       ecx,[rbp-30]
       cmp       ecx,0FFFFFFFF
       je        short M18_L01
       test      cl,10
       sete      bl
       movzx     ebx,bl
       jmp       short M18_L02
M18_L06:
       mov       rcx,7FFAB59F1BA0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M18_L04
M18_L07:
       mov       rcx,7FFAB59F1BBC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       add       rsp,48
       pop       rbx
       pop       rbp
       ret
M18_L08:
       mov       rcx,7FFAB59F1BB8
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       add       rsp,48
       pop       rbx
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,7FFAB59F1BB0
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rax,[M18_L08]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rcx,7FFAB59F1BB4
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rax,[M18_L08]
       add       rsp,28
       ret
       sub       rsp,28
       lea       rax,[M18_L08]
       add       rsp,28
       ret
; Total bytes of code 321
```
```assembly
; System.IO.FileInfo.get_Length()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFAB5847648]; System.IO.FileSystemInfo.EnsureDataInitialized()
       test      byte ptr [rbx+30],10
       jne       short M19_L00
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB5847660]; System.IO.FileSystemInfo.get_LengthCore()
M19_L00:
       mov       rcx,offset MT_System.IO.FileNotFoundException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFAB58CC8E8]
       mov       rcx,rax
       mov       rdx,[rbx+8]
       call      qword ptr [7FFAB58CC4B0]
       mov       rdx,rax
       mov       r8,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFAB58CC900]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 101
```
```assembly
; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int64, System.Private.CoreLib]](Int64 ByRef)
       push      rbp
       sub       rsp,10
       lea       rbp,[rsp+10]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rax,[rbp+18]
       mov       rax,[rax]
       mov       rcx,[rbp+10]
       mov       [rcx+18],rax
       add       rsp,10
       pop       rbp
       ret
; Total bytes of code 45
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
       je        near ptr M21_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M21_L01
       test      rsi,rsi
       je        short M21_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M21_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M21_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFB14E94D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFAB5225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M21_L00:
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
M21_L01:
       test      rsi,rsi
       je        short M21_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M21_L03
M21_L02:
       mov       rax,27BD61D0008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M21_L03:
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
M21_L04:
       call      qword ptr [7FFAB58C4C60]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFAED401D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M22_L01
       cmp       [rax],ecx
       jle       short M22_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M22_L03
M22_L00:
       add       rsp,20
       pop       rbx
       ret
M22_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M22_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M22_L00
M22_L02:
       cmp       [rax+4],edx
       jle       short M22_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M22_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M22_L03
       jmp       short M22_L00
M22_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFAED404DD0]
       test      eax,eax
       je        short M23_L00
       add       rsp,20
       pop       rbx
       ret
M23_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 45
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M24_L00
       ret
M24_L00:
       jmp       qword ptr [7FFAB544E250]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M25_L01
       mov       rcx,rbx
       call      qword ptr [7FFAED401BE0]
       test      eax,eax
       je        short M25_L00
       add       rsp,20
       pop       rbx
       ret
M25_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M25_L01:
       xor       ecx,ecx
       call      qword ptr [7FFAED3FC210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M26_L00
       mov       rcx,rbx
       call      00007FFB14E9DAD0
       test      eax,eax
       jne       short M26_L01
       add       rsp,20
       pop       rbx
       ret
M26_L00:
       xor       ecx,ecx
       call      qword ptr [7FFAB58C43D8]
       int       3
M26_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFAB58C43F0]
; Total bytes of code 56
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.WriteAllTextAtomicAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFAB583E9B8]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB583E9A0]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<WriteAllTextAtomicAsync>d__19, DotNetTips.Spargine.Extensions.BenchmarkTests]](<WriteAllTextAtomicAsync>d__19 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB583E9D0]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult(System.Threading.Tasks.Task)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB5837108]; System.Threading.Tasks.Task.GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFAB5837120]; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<WriteAllTextAtomicAsync>d__19, DotNetTips.Spargine.Extensions.BenchmarkTests]](<WriteAllTextAtomicAsync>d__19 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFAB583E9E8]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<WriteAllTextAtomicAsync>d__19, DotNetTips.Spargine.Extensions.BenchmarkTests]](<WriteAllTextAtomicAsync>d__19 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFAB5A6BDA8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFAB5A6BDAC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFAB5A6BDA8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB5A2D758]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task.GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       mov       rcx,[rcx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L00
       ret
M06_L00:
       xor       edx,edx
       jmp       qword ptr [7FFAB58C4DE0]; System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(System.Threading.Tasks.Task, System.Threading.Tasks.ConfigureAwaitOptions)
; Total bytes of code 29
```

