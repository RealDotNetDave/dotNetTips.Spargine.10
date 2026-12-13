## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.RegisterDuplicatePending()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+1B8]
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE18FAF8A0]; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFE18D21DE0]; Precode of DotNetTips.Spargine.Core.Threading.TaskTracker.Register(System.Threading.Tasks.Task, System.Action`1<System.Exception>)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 88
```
```assembly
; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       rax,[rcx+8]
       ret
; Total bytes of code 5
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.RegisterPendingWithCallback()
       push      rbp
       sub       rsp,60
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+1B0]
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE19077588]; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       [rbp-18],rax
       mov       rax,1F6FD402288
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-8]
       mov       [rbp-20],rax
       mov       rax,[rbp-18]
       mov       [rbp-28],rax
       mov       rax,[rbp-10]
       mov       [rbp-30],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFE192A1DB0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Action<System.Exception>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-38],rax
       mov       rax,1F6FD402280
       mov       rdx,[rax]
       mov       rcx,[rbp-38]
       mov       r8,7FFE1907B8E8
       call      qword ptr [7FFE18A36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-38]
       mov       rcx,1F6FD402288
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-38]
       mov       [rbp-30],rax
M00_L00:
       mov       rcx,7FFE192A1DB4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp-20]
       mov       rdx,[rbp-28]
       mov       r8,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFE18D51DE0]; Precode of DotNetTips.Spargine.Core.Threading.TaskTracker.Register(System.Threading.Tasks.Task, System.Action`1<System.Exception>)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 256
```
```assembly
; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       rax,[rcx+8]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       test      rsi,rsi
       je        short M02_L00
       mov       rcx,7FFE19232BA4
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L00:
       mov       rcx,7FFE19232BA0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE19224DE0]
       int       3
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.RegisterPending()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+1B0]
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE190875A0]; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       xor       r8d,r8d
       cmp       [rcx],ecx
       call      qword ptr [7FFE18D61DE0]; Precode of DotNetTips.Spargine.Core.Threading.TaskTracker.Register(System.Threading.Tasks.Task, System.Action`1<System.Exception>)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 88
```
```assembly
; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       rax,[rcx+8]
       ret
; Total bytes of code 5
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.UnregisterByTask()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+1B8]
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE19057588]; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE18D31D08]; Precode of DotNetTips.Spargine.Core.Threading.TaskTracker.Unregister(System.Threading.Tasks.Task)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; System.Threading.Tasks.TaskCompletionSource.get_Task()
       mov       rax,[rcx+8]
       ret
; Total bytes of code 5
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.UnregisterByKey()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rdx,[rax+1C0]
       mov       rax,[rbp+10]
       mov       rcx,[rax+1B8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE18D422F0]; Precode of DotNetTips.Spargine.Core.Threading.TaskTracker.Unregister(DotNetTips.Spargine.Core.Ulid)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 51
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.WaitEmptyAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFE1908F8E8]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFE1908F8D0]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitEmptyAsync>d__14, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitEmptyAsync>d__14 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFE1908F900]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult[[System.Boolean, System.Private.CoreLib]](System.Threading.Tasks.Task`1<Boolean>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFE1908FD98]; System.Threading.Tasks.Task`1[[System.Boolean, System.Private.CoreLib]].GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFE1908FDB0]; System.Runtime.CompilerServices.TaskAwaiter`1[[System.Boolean, System.Private.CoreLib]].GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitEmptyAsync>d__14, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitEmptyAsync>d__14 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFE1908F918]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitEmptyAsync>d__14, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitEmptyAsync>d__14 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFE19297B48
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFE19297B4C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFE19297B48
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFE19237BA0]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task`1[[System.Boolean, System.Private.CoreLib]].GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter`1[[System.Boolean, System.Private.CoreLib]].GetResult()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L01
M06_L00:
       mov       rax,[rbx]
       movzx     eax,byte ptr [rax+38]
       add       rsp,20
       pop       rbx
       ret
M06_L01:
       xor       edx,edx
       call      qword ptr [7FFE1923C318]
       jmp       short M06_L00
; Total bytes of code 51
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.WaitForPendingCompletionAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFE1908F9F0]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFE1908F9D8]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitForPendingCompletionAsync>d__15, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitForPendingCompletionAsync>d__15 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFE1908FA08]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult[[System.Boolean, System.Private.CoreLib]](System.Threading.Tasks.Task`1<Boolean>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFE191145E8]; System.Threading.Tasks.Task`1[[System.Boolean, System.Private.CoreLib]].GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFE19114600]; System.Runtime.CompilerServices.TaskAwaiter`1[[System.Boolean, System.Private.CoreLib]].GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitForPendingCompletionAsync>d__15, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitForPendingCompletionAsync>d__15 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFE1908FA20]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitForPendingCompletionAsync>d__15, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitForPendingCompletionAsync>d__15 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFE192B2950
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFE192B2954
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFE192B2950
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFE1923C4E0]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task`1[[System.Boolean, System.Private.CoreLib]].GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter`1[[System.Boolean, System.Private.CoreLib]].GetResult()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L01
M06_L00:
       mov       rax,[rbx]
       movzx     eax,byte ptr [rax+38]
       add       rsp,20
       pop       rbx
       ret
M06_L01:
       xor       edx,edx
       call      qword ptr [7FFE1923D6E0]
       jmp       short M06_L00
; Total bytes of code 51
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark.WaitPendingZeroTimeoutAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFE1904FA20]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFE1904FA08]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitPendingZeroTimeoutAsync>d__16, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitPendingZeroTimeoutAsync>d__16 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFE1904FA38]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult[[System.Boolean, System.Private.CoreLib]](System.Threading.Tasks.Task`1<Boolean>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFE190D4018]; System.Threading.Tasks.Task`1[[System.Boolean, System.Private.CoreLib]].GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFE190D4030]; System.Runtime.CompilerServices.TaskAwaiter`1[[System.Boolean, System.Private.CoreLib]].GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitPendingZeroTimeoutAsync>d__16, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitPendingZeroTimeoutAsync>d__16 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFE1904FA50]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Core.BenchmarkTests.Threading.TaskTrackerBenchmark+<WaitPendingZeroTimeoutAsync>d__16, DotNetTips.Spargine.Core.BenchmarkTests]](<WaitPendingZeroTimeoutAsync>d__16 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Boolean, System.Private.CoreLib]].get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFE19257B48
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFE19257B4C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFE19257B48
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFE191E7D38]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task`1[[System.Boolean, System.Private.CoreLib]].GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter`1[[System.Boolean, System.Private.CoreLib]].GetResult()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L01
M06_L00:
       mov       rax,[rbx]
       movzx     eax,byte ptr [rax+38]
       add       rsp,20
       pop       rbx
       ret
M06_L01:
       xor       edx,edx
       call      qword ptr [7FFE191EC798]
       jmp       short M06_L00
; Total bytes of code 51
```

