## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-8],rax
       mov       rax,1A0C8402B18
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-8]
       mov       [rbp-18],rax
       mov       rax,[rbp-10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E3392D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Action<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-28],rax
       mov       rax,1A0C8402B10
       mov       rdx,[rax]
       mov       rcx,[rbp-28]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-28]
       mov       rcx,1A0C8402B18
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-28]
       mov       [rbp-20],rax
M00_L00:
       mov       rcx,7FFA3E3392DC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-20]
       mov       rdx,[rbp-18]
       mov       rcx,7FFA3E211090
       call      qword ptr [7FFA3E11F678]; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2111A8
       call      qword ptr [7FFA3E11F6A8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 248
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,1E15D202298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DFFEFA0]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 47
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
       mov       rcx,7FFA3E29EC34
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
       mov       rcx,7FFA3E29EC30
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E23F540]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
; 			array = array.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var arrayLength = array.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < arrayLength; index++)
; 			     ^^^^^^^^^^^^^
; 				action(Unsafe.Add(ref arrayStart, index));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,0C0
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-78],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M03_L00
       mov       rax,[rbp-88]
       mov       [rbp-58],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7E08
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M03_L01:
       mov       rax,1E15D1F6FB8
       mov       [rsp+20],rax
       mov       rcx,[rbp-58]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,1E15D1F0008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       cmp       qword ptr [rbp-90],0
       je        short M03_L02
       mov       rax,[rbp-90]
       mov       [rbp-60],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7F38
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M03_L03:
       mov       rax,1E15D202270
       mov       [rsp+20],rax
       mov       rcx,[rbp-60]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,1E15D1F0008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M03_L04
       mov       rax,[rbp-98]
       mov       [rbp-68],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7FF0
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-68],rax
M03_L05:
       mov       rcx,[rbp-68]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E11F7E0]; System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       mov       [rbp-48],rax
       mov       rax,[rbp+18]
       mov       eax,[rax+8]
       mov       [rbp-4C],eax
       xor       eax,eax
       mov       [rbp-50],eax
       jmp       short M03_L07
M03_L06:
       mov       rcx,7FFA3E211B30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E211B38
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-80],rax
       mov       rax,[rbp-80]
       mov       rcx,[rbp-48]
       movsxd    rdx,dword ptr [rbp-50]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-80]
       call      qword ptr [rax+18]
       mov       eax,[rbp-50]
       add       eax,1
       jo        short M03_L09
       mov       [rbp-50],eax
M03_L07:
       mov       eax,[rbp-78]
       dec       eax
       mov       [rbp-78],eax
       cmp       dword ptr [rbp-78],0
       jg        short M03_L08
       lea       rcx,[rbp-78]
       mov       edx,4B
       call      CORINFO_HELP_PATCHPOINT
M03_L08:
       mov       eax,[rbp-50]
       cmp       eax,[rbp-4C]
       jl        short M03_L06
       mov       rcx,7FFA3E211C40
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0C0
       pop       rbp
       ret
M03_L09:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 533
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E1F82A8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E11F900]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E11F8B8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-8],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,243A8400B20
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-8]
       mov       [rbp-18],rax
       mov       rax,[rbp-10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Action<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-28],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,243A8400B18
       mov       rax,[rax]
       mov       [rbp-30],rax
       mov       rdx,[rbp-30]
       mov       rcx,[rbp-28]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA46BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-28]
       mov       rcx,243A8400B20
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-28]
       mov       [rbp-20],rax
M00_L00:
       mov       r8,[rbp-20]
       mov       rdx,[rbp-18]
       mov       rcx,7FFA3E221090
       call      qword ptr [7FFA3E12F6C0]; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2211A8
       call      qword ptr [7FFA3E12F6F0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 273
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,28427222298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E00F048]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 47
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
       je        short M03_L00
       mov       rcx,7FFA3E2AEA9C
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
M03_L00:
       mov       rcx,7FFA3E2AEA98
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E24F588]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
       push      rbp
       sub       rsp,0C0
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-78],3E8
; 			array = array.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M04_L00
       mov       rax,[rbp-88]
       mov       [rbp-58],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207E08
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M04_L01:
       mov       rax,28427216FB8
       mov       [rsp+20],rax
       mov       rcx,[rbp-58]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,28427210008
       call      qword ptr [7FFA3DC6E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       cmp       qword ptr [rbp-90],0
       je        short M04_L02
       mov       rax,[rbp-90]
       mov       [rbp-60],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207F38
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M04_L03:
       mov       rax,28427222270
       mov       [rsp+20],rax
       mov       rcx,[rbp-60]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,28427210008
       call      qword ptr [7FFA3DC6E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M04_L04
       mov       rax,[rbp-98]
       mov       [rbp-68],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207FF0
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-68],rax
M04_L05:
       mov       rcx,[rbp-68]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E12F828]; System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       mov       [rbp-48],rax
; 			var arrayLength = array.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+18]
       mov       eax,[rax+8]
       mov       [rbp-4C],eax
; 			for (var index = 0; index < arrayLength; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-50],eax
       jmp       short M04_L07
M04_L06:
       mov       rcx,7FFA3E221B30
       call      CORINFO_HELP_COUNTPROFILE32
; 				action(Unsafe.Add(ref arrayStart, index));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E221B38
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-80],rax
       mov       rax,[rbp-80]
       mov       rcx,[rbp-48]
       movsxd    rdx,dword ptr [rbp-50]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-80]
       call      qword ptr [rax+18]
       mov       eax,[rbp-50]
       add       eax,1
       jo        short M04_L09
       mov       [rbp-50],eax
M04_L07:
       mov       eax,[rbp-78]
       dec       eax
       mov       [rbp-78],eax
       cmp       dword ptr [rbp-78],0
       jg        short M04_L08
       lea       rcx,[rbp-78]
       mov       edx,4B
       call      CORINFO_HELP_PATCHPOINT
M04_L08:
       mov       eax,[rbp-50]
       cmp       eax,[rbp-4C]
       jl        short M04_L06
       mov       rcx,7FFA3E221C40
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0C0
       pop       rbp
       ret
M04_L09:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 533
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2082A8
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E12F948]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E12F900]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-8],rax
       mov       rax,281AF000BA0
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-8]
       mov       [rbp-18],rax
       mov       rax,[rbp-10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E41F208
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Action<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-28],rax
       mov       rax,281AF000B98
       mov       rdx,[rax]
       mov       rcx,[rbp-28]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-28]
       mov       rcx,281AF000BA0
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-28]
       mov       [rbp-20],rax
M00_L00:
       mov       rcx,7FFA3E41F20C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-20]
       mov       rdx,[rbp-18]
       mov       rcx,7FFA3E2A54D0
       call      qword ptr [7FFA3E24E178]; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2A55E8
       call      qword ptr [7FFA3E24E1A8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 248
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,2C22E182330
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDB52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,28199001EC0
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DFFEB20]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3DFFEB38]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3DFFEBF8]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3DFFED60]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC5E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DE74B60
       call      qword ptr [7FFA3DC57798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD14F28
       call      qword ptr [7FFA3DC57798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA37858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DE74B60
       call      qword ptr [7FFA3DC57798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA37858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E24FF00]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E24FF18]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3DFFE850]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E2E54A0]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD14458
       call      qword ptr [7FFA3DC57798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDBC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 773
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E24F798]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
; 			array = array.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var arrayLength = array.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < arrayLength; index++)
; 			     ^^^^^^^^^^^^^
; 				action(Unsafe.Add(ref arrayStart, index));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,0C0
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-78],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M03_L00
       mov       rax,[rbp-88]
       mov       [rbp-58],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E28B008
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M03_L01:
       mov       rax,2C22E176FB8
       mov       [rsp+20],rax
       mov       rcx,[rbp-58]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,2C22E170008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       cmp       qword ptr [rbp-90],0
       je        short M03_L02
       mov       rax,[rbp-90]
       mov       [rbp-60],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E28B138
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M03_L03:
       mov       rax,2C22E182308
       mov       [rsp+20],rax
       mov       rcx,[rbp-60]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,2C22E170008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M03_L04
       mov       rax,[rbp-98]
       mov       [rbp-68],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E28B178
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-68],rax
M03_L05:
       mov       rcx,[rbp-68]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E12DCE0]; System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       mov       [rbp-48],rax
       mov       rax,[rbp+18]
       mov       eax,[rax+8]
       mov       [rbp-4C],eax
       xor       eax,eax
       mov       [rbp-50],eax
       jmp       short M03_L07
M03_L06:
       mov       rcx,7FFA3E2A5DC8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E2A5DD0
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-80],rax
       mov       rax,[rbp-80]
       mov       rcx,[rbp-48]
       movsxd    rdx,dword ptr [rbp-50]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-80]
       call      qword ptr [rax+18]
       mov       eax,[rbp-50]
       add       eax,1
       jo        short M03_L09
       mov       [rbp-50],eax
M03_L07:
       mov       eax,[rbp-78]
       dec       eax
       mov       [rbp-78],eax
       cmp       dword ptr [rbp-78],0
       jg        short M03_L08
       lea       rcx,[rbp-78]
       mov       edx,4B
       call      CORINFO_HELP_PATCHPOINT
M03_L08:
       mov       eax,[rbp-50]
       cmp       eax,[rbp-4C]
       jl        short M03_L06
       mov       rcx,7FFA3E2A5ED8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0C0
       pop       rbp
       ret
M03_L09:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 533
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E28B3E0
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E24E3B8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E24E370]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-8],rax
       mov       rax,23FB2402C10
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-8]
       mov       [rbp-18],rax
       mov       rax,[rbp-10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E4685F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Action<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-28],rax
       mov       rax,23FB2402C08
       mov       rdx,[rax]
       mov       rcx,[rbp-28]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA76BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-28]
       mov       rcx,23FB2402C10
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-28]
       mov       [rbp-20],rax
M00_L00:
       mov       rcx,7FFA3E4685F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-20]
       mov       rdx,[rbp-18]
       mov       rcx,7FFA3E34A870
       call      qword ptr [7FFA3E3E4210]; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E34A988
       call      qword ptr [7FFA3E3E4240]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 248
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,28047402420
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDF52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,23FB2401EC0
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E03EB50]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E03EB68]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E03EC28]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E03ED90]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC9E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DEB4B60
       call      qword ptr [7FFA3DC97798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD54F28
       call      qword ptr [7FFA3DC97798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA77840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DEB4B60
       call      qword ptr [7FFA3DC97798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA77840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E16FD38]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E16FD50]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E03E880]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E294030]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD54458
       call      qword ptr [7FFA3DC97798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDFC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 773
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E294048]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
; 			array = array.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var arrayLength = array.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < arrayLength; index++)
; 			     ^^^^^^^^^^^^^
; 				action(Unsafe.Add(ref arrayStart, index));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,0C0
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-78],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M03_L00
       mov       rax,[rbp-88]
       mov       [rbp-58],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3D5640
       call      qword ptr [7FFA3DC97B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M03_L01:
       mov       rax,280473F6FB8
       mov       [rsp+20],rax
       mov       rcx,[rbp-58]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,280473F0008
       call      qword ptr [7FFA3DC9E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       cmp       qword ptr [rbp-90],0
       je        short M03_L02
       mov       rax,[rbp-90]
       mov       [rbp-60],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3D5770
       call      qword ptr [7FFA3DC97B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M03_L03:
       mov       rax,280474023F8
       mov       [rsp+20],rax
       mov       rcx,[rbp-60]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,280473F0008
       call      qword ptr [7FFA3DC9E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M03_L04
       mov       rax,[rbp-98]
       mov       [rbp-68],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3D57B0
       call      qword ptr [7FFA3DC97B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-68],rax
M03_L05:
       mov       rcx,[rbp-68]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E165368]; System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       mov       [rbp-48],rax
       mov       rax,[rbp+18]
       mov       eax,[rax+8]
       mov       [rbp-4C],eax
       xor       eax,eax
       mov       [rbp-50],eax
       jmp       short M03_L07
M03_L06:
       mov       rcx,7FFA3E34B168
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E34B170
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-80],rax
       mov       rax,[rbp-80]
       mov       rcx,[rbp-48]
       movsxd    rdx,dword ptr [rbp-50]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-80]
       call      qword ptr [rax+18]
       mov       eax,[rbp-50]
       add       eax,1
       jo        short M03_L09
       mov       [rbp-50],eax
M03_L07:
       mov       eax,[rbp-78]
       dec       eax
       mov       [rbp-78],eax
       cmp       dword ptr [rbp-78],0
       jg        short M03_L08
       lea       rcx,[rbp-78]
       mov       edx,4B
       call      CORINFO_HELP_PATCHPOINT
M03_L08:
       mov       eax,[rbp-50]
       cmp       eax,[rbp-4C]
       jl        short M03_L06
       mov       rcx,7FFA3E34B278
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0C0
       pop       rbp
       ret
M03_L09:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 533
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E3D5B50
       call      qword ptr [7FFA3DC97B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E3E4450]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E3E4408]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Array()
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
       mov       rax,[rax+2E8]
       mov       [rbp-18],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1210A800B38
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1210A800B18
       mov       rax,[rax]
       mov       [rbp-38],rax
       mov       rdx,[rbp-38]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA56BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-30]
       mov       rcx,1210A800B38
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E22F980
       call      qword ptr [7FFA3E13F5D0]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E22FA98
       call      qword ptr [7FFA3E13F600]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 283
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,161895D2298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E01F048]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rax,[rbp+18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 50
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
       je        short M03_L00
       mov       rcx,7FFA3E2BF3FC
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
M03_L00:
       mov       rcx,7FFA3E2BF3F8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E25F570]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M04_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E216F30
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M04_L01:
       mov       rax,161895CFF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,161895C0008
       call      qword ptr [7FFA3DC7E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M04_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217068
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M04_L03:
       mov       rax,161895D2270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,161895C0008
       call      qword ptr [7FFA3DC7E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M04_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217090
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M04_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DA56850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M04_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M04_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M04_L07
M04_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2174F0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M04_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M04_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M04_L09
M04_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217510
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDDCBA0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDDE028]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M04_L13
M04_L10:
       mov       rcx,7FFA3E2317C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M04_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217368
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M04_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E136928]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M04_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M04_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M04_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M04_L15
M04_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217480
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M04_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M04_L17
M04_L16:
       mov       rcx,7FFA3E2317CC
       call      CORINFO_HELP_COUNTPROFILE32
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E2317D0
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M04_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      qword ptr [7FFA3DA557B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M04_L22
       mov       [rbp-6C],eax
M04_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M04_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M04_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M04_L16
       mov       rcx,7FFA3E2318D8
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M04_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M04_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M04_L20
M04_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2174B8
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M04_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF9DBD8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M04_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1285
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E217760
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F810]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E13F7C8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-18],rax
       mov       rax,28695C00B38
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E36AE40
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rax,28695C00B18
       mov       rdx,[rax]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA66BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-30]
       mov       rcx,28695C00B38
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       rcx,7FFA3E36AE44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E23FFB0
       call      qword ptr [7FFA3E14F690]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2400D8
       call      qword ptr [7FFA3E14F6C0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,2C714B22298
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDE52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,2867FC01EC0
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E02EB80]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E02EB98]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E02EC58]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E02EDC0]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC8E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DEA4B60
       call      qword ptr [7FFA3DC87798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD44F28
       call      qword ptr [7FFA3DC87798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA67858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DEA4B60
       call      qword ptr [7FFA3DC87798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA67858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E3074C8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E26E790]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E02E8B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E307840]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD44458
       call      qword ptr [7FFA3DC87798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDEC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E26F4E0]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M03_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E226FB0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M03_L01:
       mov       rax,2C714B1FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,2C714B10008
       call      qword ptr [7FFA3DC8E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M03_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2270E8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M03_L03:
       mov       rax,2C714B22270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,2C714B10008
       call      qword ptr [7FFA3DC8E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M03_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E227110
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M03_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M03_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M03_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M03_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M03_L07
M03_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E227570
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M03_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M03_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M03_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M03_L09
M03_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E227590
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M03_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDECB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDEDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M03_L13
M03_L10:
       mov       rcx,7FFA3E241D50
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M03_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M03_L12
M03_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2273E8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M03_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E146910]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M03_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M03_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M03_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M03_L15
M03_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E227500
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M03_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M03_L17
M03_L16:
       mov       rcx,7FFA3E241D54
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E241D58
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M03_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M03_L22
       mov       [rbp-6C],eax
M03_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M03_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M03_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M03_L16
       mov       rcx,7FFA3E241E60
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M03_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M03_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M03_L20
M03_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E227538
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M03_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DFADBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M03_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M03_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2277E0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E14F8D0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E14F888]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-18],rax
       mov       rax,22300000C00
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E44F1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rax,22300000BE0
       mov       rdx,[rax]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA66BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-30]
       mov       rcx,22300000C00
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       rcx,7FFA3E44F1D4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E2F7768
       call      qword ptr [7FFA3E27EA78]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2F7880
       call      qword ptr [7FFA3E27EAA8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,2637F142330
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDE52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,222EA001EC0
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E02EB50]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E02EB68]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E02EC28]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E02ED90]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC8E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DEA4B60
       call      qword ptr [7FFA3DC87798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD44F28
       call      qword ptr [7FFA3DC87798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA67840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DEA4B60
       call      qword ptr [7FFA3DC87798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA67840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E27E718]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E27E730]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E02E880]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E3151B8]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD44458
       call      qword ptr [7FFA3DC87798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDEC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E274BA0]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M03_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E88E8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M03_L01:
       mov       rax,2637F13FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,2637F130008
       call      qword ptr [7FFA3DC8E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M03_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8AC8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M03_L03:
       mov       rax,2637F142308
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,2637F130008
       call      qword ptr [7FFA3DC8E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M03_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8AF0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M03_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M03_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M03_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M03_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M03_L07
M03_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8F50
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M03_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M03_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M03_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M03_L09
M03_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8F70
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M03_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDECB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDEDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M03_L13
M03_L10:
       mov       rcx,7FFA3E2F94F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M03_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M03_L12
M03_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8DC8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M03_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E274EE8]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M03_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M03_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M03_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M03_L15
M03_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8EE0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M03_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M03_L17
M03_L16:
       mov       rcx,7FFA3E2F94FC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E2F9500
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M03_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M03_L22
       mov       [rbp-6C],eax
M03_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M03_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M03_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M03_L16
       mov       rcx,7FFA3E2F9608
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M03_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M03_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M03_L20
M03_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2E8F18
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M03_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DFADBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M03_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M03_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2E91D0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E27ECB8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E27EC70]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Array()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2E8]
       mov       [rbp-18],rax
       mov       rax,1E489400C28
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E448800
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rax,1E489400C08
       mov       rdx,[rax]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA56BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-30]
       mov       rcx,1E489400C28
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       rcx,7FFA3E448804
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E324BB0
       call      qword ptr [7FFA3E3B4018]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E324CC8
       call      qword ptr [7FFA3E3B4048]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,22508342420
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDD52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,1E473401EC0
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E01EB80]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E01EB98]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E01EC58]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E01EDC0]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC7E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DE94B60
       call      qword ptr [7FFA3DC77798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD34F28
       call      qword ptr [7FFA3DC77798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA57858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DE94B60
       call      qword ptr [7FFA3DC77798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA57858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E14FD50]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E14FD68]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E01E8B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E274030]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD34458
       call      qword ptr [7FFA3DC77798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDDC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E274138]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M03_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF0B0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M03_L01:
       mov       rax,2250833FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,22508330008
       call      qword ptr [7FFA3DC7E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M03_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF210
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M03_L03:
       mov       rax,225083423F8
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,22508330008
       call      qword ptr [7FFA3DC7E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M03_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF238
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M03_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M03_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M03_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M03_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M03_L07
M03_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF698
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M03_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M03_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M03_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M03_L09
M03_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF6B8
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M03_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDDCB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDDDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M03_L13
M03_L10:
       mov       rcx,7FFA3E326AD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M03_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M03_L12
M03_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF510
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M03_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E2764A8]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M03_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M03_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M03_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M03_L15
M03_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF628
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M03_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M03_L17
M03_L16:
       mov       rcx,7FFA3E326ADC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E326AE0
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M03_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M03_L22
       mov       [rbp-6C],eax
M03_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M03_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M03_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M03_L16
       mov       rcx,7FFA3E326BE8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M03_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M03_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M03_L20
M03_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2FF660
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M03_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF9DBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M03_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M03_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2FFA28
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E3B4270]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E3B4228]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Enumerable()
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
       mov       rax,[rax+2F0]
       mov       [rbp-18],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20C95800B40
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20C95800B18
       mov       rax,[rax]
       mov       [rbp-38],rax
       mov       rdx,[rbp-38]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA46BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-30]
       mov       rcx,20C95800B40
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E21F980
       call      qword ptr [7FFA3E12F588]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E21FA98
       call      qword ptr [7FFA3E12F5B8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 283
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,24D147B2298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E00F030]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rax,[rbp+18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 50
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
       je        short M03_L00
       mov       rcx,7FFA3E2AF4AC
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
M03_L00:
       mov       rcx,7FFA3E2AF4A8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E24F528]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M04_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E206F30
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M04_L01:
       mov       rax,24D147AFF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,24D147A0008
       call      qword ptr [7FFA3DC6E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M04_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207068
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M04_L03:
       mov       rax,24D147B2270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,24D147A0008
       call      qword ptr [7FFA3DC6E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M04_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207090
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M04_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DA46850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M04_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M04_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M04_L07
M04_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2074F0
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M04_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M04_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M04_L09
M04_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207510
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDCCBA0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDCE028]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M04_L13
M04_L10:
       mov       rcx,7FFA3E2217C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M04_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207368
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M04_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E1268E0]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M04_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M04_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M04_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M04_L15
M04_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207480
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M04_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M04_L17
M04_L16:
       mov       rcx,7FFA3E2217CC
       call      CORINFO_HELP_COUNTPROFILE32
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E2217D0
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M04_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      qword ptr [7FFA3DA457B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M04_L22
       mov       [rbp-6C],eax
M04_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M04_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M04_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M04_L16
       mov       rcx,7FFA3E2218D8
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M04_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M04_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M04_L20
M04_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2074B8
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M04_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF8DBD8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M04_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1285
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E207760
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E12F7C8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E12F780]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Enumerable()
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
       mov       rax,[rax+2F0]
       mov       [rbp-18],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,202BB002B38
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,202BB002B10
       mov       rax,[rax]
       mov       [rbp-38],rax
       mov       rdx,[rbp-38]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA46BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-30]
       mov       rcx,202BB002B38
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E21FFC0
       call      qword ptr [7FFA3E12F6A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2200D8
       call      qword ptr [7FFA3E12F6D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 283
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,24350062298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E00F000]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rax,[rbp+18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 50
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
       je        short M03_L00
       mov       rcx,7FFA3E2AED5C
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
M03_L00:
       mov       rcx,7FFA3E2AED58
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E24F558]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M04_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207018
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M04_L01:
       mov       rax,2435005FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,24350050008
       call      qword ptr [7FFA3DC6E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M04_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207150
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M04_L03:
       mov       rax,24350062270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,24350050008
       call      qword ptr [7FFA3DC6E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M04_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207178
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M04_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DA46850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M04_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M04_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M04_L07
M04_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2075D8
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M04_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M04_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M04_L09
M04_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2075F8
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDCCB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDCDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M04_L13
M04_L10:
       mov       rcx,7FFA3E221D50
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M04_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207450
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M04_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E126910]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M04_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M04_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M04_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M04_L15
M04_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207568
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M04_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M04_L17
M04_L16:
       mov       rcx,7FFA3E221D54
       call      CORINFO_HELP_COUNTPROFILE32
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E221D58
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M04_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      qword ptr [7FFA3DA457B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M04_L22
       mov       [rbp-6C],eax
M04_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M04_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M04_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M04_L16
       mov       rcx,7FFA3E221E60
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M04_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M04_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M04_L20
M04_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2075A0
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M04_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF8DBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M04_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1285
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E207848
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E12F8E8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E12F8A0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Enumerable()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-18],rax
       mov       rax,1F15F000C08
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E43F408
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rax,1F15F000BE0
       mov       rdx,[rax]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA56BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-30]
       mov       rcx,1F15F000C08
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       rcx,7FFA3E43F40C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E2E86D8
       call      qword ptr [7FFA3E26EA90]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2E87F0
       call      qword ptr [7FFA3E26EAC0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,231DDF32330
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDD52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,1F149001EB8
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E01E778]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E01E790]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E01E850]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E01E9B8]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC7E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DE94B60
       call      qword ptr [7FFA3DC77798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD34F28
       call      qword ptr [7FFA3DC77798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA57840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DE94B60
       call      qword ptr [7FFA3DC77798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA57840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E26E700]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E26E718]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E01E4A8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E3052C0]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD34458
       call      qword ptr [7FFA3DC77798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDDC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E26E0E8]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M03_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D7488
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M03_L01:
       mov       rax,231DDF2FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,231DDF20008
       call      qword ptr [7FFA3DC7E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M03_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D75C0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M03_L03:
       mov       rax,231DDF32308
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,231DDF20008
       call      qword ptr [7FFA3DC7E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M03_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D75E8
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M03_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M03_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M03_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M03_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M03_L07
M03_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D7AA0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M03_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M03_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M03_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M03_L09
M03_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D7AC0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M03_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDDCB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDDDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M03_L13
M03_L10:
       mov       rcx,7FFA3E2EA468
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M03_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M03_L12
M03_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D7918
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M03_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E264DC8]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M03_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M03_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M03_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M03_L15
M03_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D7A30
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M03_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M03_L17
M03_L16:
       mov       rcx,7FFA3E2EA46C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E2EA470
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M03_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M03_L22
       mov       [rbp-6C],eax
M03_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M03_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M03_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M03_L16
       mov       rcx,7FFA3E2EA578
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M03_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M03_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M03_L20
M03_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2D7A68
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M03_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF9DBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M03_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M03_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2D7D20
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E26ECD0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E26EC88]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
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
       mov       rax,[rax+300]
       mov       [rbp-18],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E039402B40
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E039402B10
       mov       rax,[rax]
       mov       [rbp-38],rax
       mov       rdx,[rbp-38]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA56BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-30]
       mov       rcx,1E039402B40
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E22F980
       call      qword ptr [7FFA3E13F5B8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E22FA98
       call      qword ptr [7FFA3E13F5E8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 283
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,220CE572298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E01F048]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rax,[rbp+18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 50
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
       je        short M03_L00
       mov       rcx,7FFA3E2BF38C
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
M03_L00:
       mov       rcx,7FFA3E2BF388
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E25F558]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M04_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E216F30
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M04_L01:
       mov       rax,220CE56FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,220CE560008
       call      qword ptr [7FFA3DC7E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M04_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217068
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M04_L03:
       mov       rax,220CE572270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,220CE560008
       call      qword ptr [7FFA3DC7E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M04_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217090
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M04_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DA56850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M04_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M04_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M04_L07
M04_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2174F0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M04_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M04_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M04_L09
M04_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217510
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDDCBA0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDDE028]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M04_L13
M04_L10:
       mov       rcx,7FFA3E2317C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M04_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217368
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M04_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E136910]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M04_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M04_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M04_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M04_L15
M04_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217480
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M04_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M04_L17
M04_L16:
       mov       rcx,7FFA3E2317CC
       call      CORINFO_HELP_COUNTPROFILE32
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E2317D0
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M04_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      qword ptr [7FFA3DA557B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M04_L22
       mov       [rbp-6C],eax
M04_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M04_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M04_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M04_L16
       mov       rcx,7FFA3E2318D8
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M04_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M04_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M04_L20
M04_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2174B8
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M04_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF9DBD8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M04_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1285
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E217760
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F7F8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E13F7B0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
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
       mov       rax,[rax+300]
       mov       [rbp-18],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1D1E6400B48
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1D1E6400B18
       mov       rax,[rax]
       mov       [rbp-38],rax
       mov       rdx,[rbp-38]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      qword ptr [7FFA3DA35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-30]
       mov       rcx,1D1E6400B48
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E20FFB0
       call      qword ptr [7FFA3E11F690]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2100D8
       call      qword ptr [7FFA3E11F6C0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 283
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       mov       rdx,212653E2298
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DFFF000]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rax,[rbp+18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 50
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
       je        short M03_L00
       mov       rcx,7FFA3E29EDA4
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
M03_L00:
       mov       rcx,7FFA3E29EDA0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E23F558]
       int       3
; Total bytes of code 82
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M04_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7018
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M04_L01:
       mov       rax,212653DFF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,212653D0008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M04_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7150
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M04_L03:
       mov       rax,212653E2270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,212653D0008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M04_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7178
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M04_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DA36850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M04_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M04_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M04_L07
M04_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F75D8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M04_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M04_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M04_L09
M04_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F75F8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDBCB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDBDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M04_L13
M04_L10:
       mov       rcx,7FFA3E211D50
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M04_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7450
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M04_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E116910]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M04_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M04_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M04_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M04_L15
M04_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7568
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M04_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M04_L17
M04_L16:
       mov       rcx,7FFA3E211D54
       call      CORINFO_HELP_COUNTPROFILE32
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E211D58
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M04_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      qword ptr [7FFA3DA357B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M04_L22
       mov       [rbp-6C],eax
M04_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M04_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M04_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M04_L16
       mov       rcx,7FFA3E211E60
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M04_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M04_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M04_L20
M04_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F75A0
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M04_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF7DBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M04_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1285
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E1F7848
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E11F8D0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E11F888]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+300]
       mov       [rbp-18],rax
       mov       rax,206E9C00B58
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E35DBF0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rax,206E9C00B28
       mov       rdx,[rax]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA46BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-30]
       mov       rcx,206E9C00B58
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       rcx,7FFA3E35DBF4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E2217E0
       call      qword ptr [7FFA3E247F30]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2218F8
       call      qword ptr [7FFA3E247F60]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,24768A62298
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDC52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,206D3C01EB8
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E00E778]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E00E790]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E00E850]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E00E9B8]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC6E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DE84B60
       call      qword ptr [7FFA3DC67798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD24F28
       call      qword ptr [7FFA3DC67798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA47858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DE84B60
       call      qword ptr [7FFA3DC67798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA47858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E2E4A68]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E24ECB8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E00E4A8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E2E4D20]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD24458
       call      qword ptr [7FFA3DC67798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDCC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E24FA08]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M03_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2076B8
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M03_L01:
       mov       rax,24768A5FF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,24768A50008
       call      qword ptr [7FFA3DC6E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M03_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2077F0
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M03_L03:
       mov       rax,24768A62270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,24768A50008
       call      qword ptr [7FFA3DC6E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M03_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207818
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M03_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M03_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M03_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M03_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M03_L07
M03_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207C78
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M03_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M03_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M03_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M03_L09
M03_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207C98
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M03_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDCCB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDCDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M03_L13
M03_L10:
       mov       rcx,7FFA3E2235A0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M03_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M03_L12
M03_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207AF0
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M03_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E126928]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M03_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M03_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M03_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M03_L15
M03_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207C08
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M03_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M03_L17
M03_L16:
       mov       rcx,7FFA3E2235A4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E2235A8
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M03_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M03_L22
       mov       [rbp-6C],eax
M03_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M03_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M03_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M03_L16
       mov       rcx,7FFA3E2236B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M03_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M03_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M03_L20
M03_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E207C40
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M03_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF8DBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M03_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M03_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E208100
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E24C1C8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E24C180]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+300]
       mov       [rbp-18],rax
       mov       rax,19E95800B70
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,7FFA3E44C830
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rax,19E95800B40
       mov       rdx,[rax]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA66BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-30]
       mov       rcx,19E95800B70
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       rcx,7FFA3E44C834
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E2894C8
       call      qword ptr [7FFA3E23C6A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E2895E0
       call      qword ptr [7FFA3E23C6D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M01_L09
       mov       rsi,1DF146F2298
       cmp       rcx,rsi
       je        near ptr M01_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDE52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M01_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,19E7F801EC0
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M01_L10
M01_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E02EB98]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3E02EBB0]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M01_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M01_L02
       test      edx,edx
       jne       short M01_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3E02EC70]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M01_L03
M01_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M01_L05
       cmp       dword ptr [rcx+10],0
       jle       short M01_L06
       mov       edi,1
       jmp       short M01_L07
M01_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M01_L01
M01_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E02EDD8]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M01_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M01_L11
       mov       [rbx+38],rsi
M01_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       call      qword ptr [7FFA3DC8E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DEA4B60
       call      qword ptr [7FFA3DC87798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD44F28
       call      qword ptr [7FFA3DC87798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA67840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DEA4B60
       call      qword ptr [7FFA3DC87798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA67840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E3049C0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E3049D8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFA3E02E8C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L12
       call      qword ptr [7FFA3E3056B0]
       mov       rbx,rax
M01_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD44458
       call      qword ptr [7FFA3DC87798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDEC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M02_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFA3E23F8E8]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M03_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26E7A0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M03_L01:
       mov       rax,1DF146EFF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,1DF146E0008
       call      qword ptr [7FFA3DC8E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M03_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26E8D8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M03_L03:
       mov       rax,1DF146F2270
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,1DF146E0008
       call      qword ptr [7FFA3DC8E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M03_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M03_L05
M03_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26E900
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M03_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M03_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M03_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M03_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M03_L07
M03_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26ED60
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M03_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M03_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M03_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M03_L09
M03_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26ED80
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M03_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDECB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDEDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M03_L13
M03_L10:
       mov       rcx,7FFA3E28B258
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M03_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M03_L12
M03_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26EBD8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M03_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E15F348]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M03_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M03_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M03_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M03_L15
M03_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26ECF0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M03_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M03_L17
M03_L16:
       mov       rcx,7FFA3E28B25C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E28B260
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M03_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M03_L22
       mov       [rbp-6C],eax
M03_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M03_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M03_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M03_L16
       mov       rcx,7FFA3E28B368
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M03_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M03_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M03_L20
M03_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E26ED28
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M03_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DFADBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M03_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M03_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E26EFE0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E23C8E8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E23C8A0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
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
       mov       rax,[rax+300]
       mov       [rbp-18],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E6AD802C38
       mov       rax,[rax]
       mov       [rbp-10],rax
       mov       rax,[rbp-18]
       mov       [rbp-20],rax
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-10],0
       jne       short M00_L00
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-30],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E6AD802C08
       mov       rax,[rax]
       mov       [rbp-38],rax
       mov       rdx,[rbp-38]
       mov       rcx,[rbp-30]
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFA3DA36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rbp-30]
       mov       rcx,1E6AD802C38
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-30]
       mov       [rbp-28],rax
M00_L00:
       mov       r8,[rbp-28]
       mov       rdx,[rbp-20]
       mov       rcx,7FFA3E307C80
       call      qword ptr [7FFA3E394288]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E307E30
       call      qword ptr [7FFA3E3942B8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 280
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M01_L00
       ret
M01_L00:
       jmp       qword ptr [7FFA3DA35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       rbx,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M02_L09
       mov       rsi,227428C2420
       cmp       rcx,rsi
       je        near ptr M02_L08
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       rdi,[rsi+0C]
       mov       r8,rdi
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       mov       [rbp-68],r8
       mov       dword ptr [rbp-60],0A
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-68]
       mov       r8d,4
       call      qword ptr [7FFA3DDB52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M02_L08
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       [rbp-38],rcx
       mov       rcx,1E6AD801EB8
       mov       r14,[rcx]
       mov       r15d,0A
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       cmove     r15d,ecx
       mov       [rbp-70],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r13,rax
       xchg      r13,[rcx]
       test      r13,r13
       je        near ptr M02_L10
M02_L00:
       mov       [rbp-78],r13
       mov       rdx,[r14+48]
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DFFE778]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,r14
       mov       rcx,r13
       mov       r9d,r15d
       call      qword ptr [7FFA3DFFE790]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r13],rdx
       jne       short M02_L04
       mov       edx,[r13+4C]
       cmp       edx,0A
       jae       short M02_L02
       test      edx,edx
       jne       short M02_L02
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       call      qword ptr [7FFA3DFFE850]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M02_L03
M02_L01:
       mov       rcx,[r13+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M02_L05
       cmp       dword ptr [rcx+10],0
       jle       short M02_L06
       mov       edi,1
       jmp       short M02_L07
M02_L02:
       mov       dword ptr [r13+4C],0A
       jmp       short M02_L01
M02_L03:
       mov       dword ptr [r13+4C],0A
       jmp       short M02_L01
M02_L04:
       mov       [rbp-58],rdi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M02_L01
M02_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L06:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-48]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3DFFE9B8]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-3C]
M02_L07:
       lea       rcx,[r14+30]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M02_L11
       mov       [rbx+38],rsi
M02_L08:
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L09:
       call      qword ptr [7FFA3DC5E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DE74B60
       call      qword ptr [7FFA3DC57798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD14F28
       call      qword ptr [7FFA3DC57798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA37840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DE74B60
       call      qword ptr [7FFA3DC57798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA37840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E12FD68]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E12FD80]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r13,rax
       jmp       near ptr M02_L00
M02_L11:
       call      qword ptr [7FFA3DFFE4A8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M02_L12
       call      qword ptr [7FFA3E254048]
       mov       rbx,rax
M02_L12:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD14458
       call      qword ptr [7FFA3DC57798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDBC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-70]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 776
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M03_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L00:
       call      qword ptr [7FFA3E254150]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       dword ptr [rbp-0D0],3E8
; 			collection = collection.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-0F0],rax
       cmp       qword ptr [rbp-0F0],0
       je        short M04_L00
       mov       rax,[rbp-0F0]
       mov       [rbp-78],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A2308
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-78],rax
M04_L01:
       mov       rax,227428BFF10
       mov       [rsp+20],rax
       mov       rcx,[rbp-78]
       mov       rdx,[rbp+18]
       xor       r8d,r8d
       mov       r9,227428B0008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 			action = action.ArgumentNotNull();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M04_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-80],rax
       jmp       short M04_L03
M04_L02:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A2440
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-80],rax
M04_L03:
       mov       rax,227428C23F8
       mov       [rsp+20],rax
       mov       rcx,[rbp-80]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,227428B0008
       call      qword ptr [7FFA3DC5E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
; 			var span = collection is List<T> list
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				? CollectionsMarshal.AsSpan(list)
; 				                                 
; 				: collection.ToArray();
; 				                       
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M04_L04
       mov       rax,[rbp-100]
       mov       [rbp-88],rax
       jmp       short M04_L05
M04_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A2468
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-88],rax
M04_L05:
       mov       rcx,[rbp-88]
       mov       rdx,[rbp+18]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-108],rax
       mov       rax,[rbp-108]
       cmp       qword ptr [rax+8],40
       jle       short M04_L06
       mov       rax,[rbp-108]
       mov       rax,[rax+40]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M04_L06
       mov       rax,[rbp-110]
       mov       [rbp-0B8],rax
       jmp       short M04_L07
M04_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A28C8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-118],rax
       mov       rax,[rbp-118]
       cmp       qword ptr [rax+8],48
       jle       short M04_L08
       mov       rax,[rbp-118]
       mov       rax,[rax+48]
       mov       [rbp-120],rax
       cmp       qword ptr [rbp-120],0
       je        short M04_L08
       mov       rax,[rbp-120]
       mov       [rbp-0C0],rax
       jmp       short M04_L09
M04_L08:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A28E8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L09:
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3DDBCB70]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-0D8],rax
       mov       r8,[rbp-0D8]
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-0C0]
       call      qword ptr [7FFA3DDBDFF8]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       jmp       short M04_L13
M04_L10:
       mov       rcx,7FFA3E30A0E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-128],rax
       cmp       qword ptr [rbp-128],0
       je        short M04_L11
       mov       rax,[rbp-128]
       mov       [rbp-90],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A2740
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-90],rax
M04_L12:
       lea       rcx,[rbp-0A0]
       mov       rdx,[rbp-90]
       mov       r8,[rbp-58]
       call      qword ptr [7FFA3E2564A8]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
M04_L13:
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-50],xmm0
; 			var itemCount = span.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       eax,[rbp-48]
       mov       [rbp-5C],eax
; 			var resultArray = new T[itemCount];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       mov       rax,[rbp-130]
       cmp       qword ptr [rax+8],30
       jle       short M04_L14
       mov       rax,[rbp-130]
       mov       rax,[rax+30]
       mov       [rbp-138],rax
       cmp       qword ptr [rbp-138],0
       je        short M04_L14
       mov       rax,[rbp-138]
       mov       [rbp-0A8],rax
       jmp       short M04_L15
M04_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A2858
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M04_L15:
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,[rbp-0A8]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-68],rax
; 			for (var index = 0; index < itemCount; index++)
; 			     ^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M04_L17
M04_L16:
       mov       rcx,7FFA3E30A0E4
       call      CORINFO_HELP_COUNTPROFILE32
; 				resultArray[index] = action(span[index]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+20]
       mov       [rbp-0C8],rax
       mov       rcx,[rbp-0C8]
       mov       rdx,7FFA3E30A0E8
       call      CORINFO_HELP_DELEGATEPROFILE32
       mov       rax,[rbp-0C8]
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E0]
       mov       ecx,[rbp-48]
       cmp       [rbp-6C],ecx
       jae       near ptr M04_L21
       mov       rcx,[rbp-50]
       mov       edx,[rbp-6C]
       mov       rdx,[rcx+rdx*8]
       mov       rcx,[rax+8]
       mov       rax,[rbp-0E0]
       call      qword ptr [rax+18]
       mov       [rbp-0E8],rax
       mov       r8,[rbp-0E8]
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        near ptr M04_L22
       mov       [rbp-6C],eax
M04_L17:
       mov       eax,[rbp-0D0]
       dec       eax
       mov       [rbp-0D0],eax
       cmp       dword ptr [rbp-0D0],0
       jg        short M04_L18
       lea       rcx,[rbp-0D0]
       mov       edx,7A
       call      CORINFO_HELP_PATCHPOINT
M04_L18:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-5C]
       jl        near ptr M04_L16
       mov       rcx,7FFA3E30A1F0
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(resultArray);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       mov       rax,[rbp-140]
       cmp       qword ptr [rax+8],38
       jle       short M04_L19
       mov       rax,[rbp-140]
       mov       rax,[rax+38]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-148],0
       je        short M04_L19
       mov       rax,[rbp-148]
       mov       [rbp-0B0],rax
       jmp       short M04_L20
M04_L19:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A2890
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-0B0],rax
M04_L20:
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFA3DF7DBA8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,170
       pop       rbp
       ret
M04_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1283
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
       je        short M05_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M05_L01
M05_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E3A2C90
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M05_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E3944F8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E3944B0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_Loop_ForComparison()
       push      rbp
       sub       rsp,0D0
       lea       rbp,[rsp+0D0]
       xor       eax,eax
       mov       [rbp-0A8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-88],3E8
       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-58],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-60],rax
       mov       rcx,[rbp-58]
       call      qword ptr [7FFA3DC7DF68]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-58]
       mov       [rbp-40],rax
       mov       rax,[rbp-60]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E230070
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       r11,7FFA3D9A0A70
       call      qword ptr [r11]
       mov       [rbp-48],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFA3E230178
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-48]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E230180
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       r11,7FFA3D9A0A80
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,1DEF6502270
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E01F030]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rcx,[rbp-40]
       mov       rdx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DB43598]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M00_L01:
       mov       eax,[rbp-88]
       dec       eax
       mov       [rbp-88],eax
       cmp       dword ptr [rbp-88],0
       jg        short M00_L02
       lea       rcx,[rbp-88]
       mov       edx,2D
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-48]
       mov       [rbp-78],rax
       mov       rcx,[rbp-78]
       mov       rdx,7FFA3E230288
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-78]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       r11,7FFA3D9A0A78
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFA3E2304A4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+10]
       mov       r8,[rbp-40]
       mov       rdx,7FFA3E22FBB8
       call      qword ptr [7FFA3E13F678]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,0D0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M00_L04
       mov       rcx,7FFA3E230390
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-48]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFA3E230398
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       r11,7FFA3D9A0A88
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFA3E2304A0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 562
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+90]
       test      rdx,rdx
       je        short M01_L01
M01_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,30
       pop       rbx
       ret
M01_L01:
       mov       rdx,7FFA3E2DF058
       call      qword ptr [7FFA3DA5C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       short M01_L00
; Total bytes of code 83
```
```assembly
; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
; 			var safeValue = value ?? string.Empty;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (this._phone.FastEquals(safeValue))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (safeValue.HasValue(0, 50) is false)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				ExceptionThrower.ThrowArgumentOutOfRangeException(Resources.ErrorMessagePhoneNumberIsLimitedToCharacters, nameof(this.Phone));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (safeValue.Length > 0 && !RegexProcessor.HasPhoneNumberFormat(safeValue))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				ExceptionThrower.ThrowArgumentException(Resources.ErrorPhoneNumberInvalid, nameof(this.Phone));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			this._phone = safeValue;
; 			^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rax,[rbp+18]
       mov       [rbp-18],rax
       cmp       qword ptr [rbp+18],0
       jne       short M02_L00
       mov       rcx,7FFA3E31E018
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,1DEF64F0008
       mov       [rbp-18],rax
M02_L00:
       mov       rax,[rbp-18]
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+38]
       mov       [rbp-20],rax
       mov       dword ptr [rbp-10],4
       lea       r8,[rbp-10]
       mov       rcx,[rbp-20]
       mov       rdx,[rbp-8]
       call      qword ptr [7FFA3E01F150]; DotNetTips.Spargine.Extensions.StringExtensions.FastEquals(System.String, System.String, System.StringComparison ByRef)
       test      eax,eax
       je        short M02_L01
       mov       rcx,7FFA3E31E01C
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,50
       pop       rbp
       ret
M02_L01:
       mov       rcx,[rbp-8]
       xor       edx,edx
       mov       r8d,32
       call      qword ptr [7FFA3E01E808]; DotNetTips.Spargine.Extensions.StringExtensions.HasValue(System.String, Int32, Int32)
       test      eax,eax
       jne       short M02_L02
       mov       rcx,7FFA3E31E020
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E01E898]
       mov       [rbp-28],rax
       mov       rcx,[rbp-28]
       mov       rdx,1DEF65000F8
       call      qword ptr [7FFA3E01CA50]
M02_L02:
       mov       rax,[rbp-8]
       cmp       dword ptr [rax+8],0
       jle       short M02_L03
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3E01E8B0]; DotNetTips.Spargine.Core.RegularExpressions.RegexProcessor.HasPhoneNumberFormat(System.String)
       test      eax,eax
       jne       short M02_L04
       mov       rcx,7FFA3E31E024
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E01E8C8]
       mov       [rbp-30],rax
       mov       rcx,[rbp-30]
       mov       rdx,1DEF65000F8
       call      qword ptr [7FFA3E01E8E0]
M02_L03:
       mov       rcx,7FFA3E31E028
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       lea       rcx,[rax+38]
       mov       rdx,[rbp-8]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,50
       pop       rbp
       ret
M02_L04:
       mov       rcx,7FFA3E31E02C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M02_L03
; Total bytes of code 339
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       inc       dword ptr [rbx+14]
       mov       rdi,[rbx+8]
       mov       ebp,[rbx+10]
       cmp       [rdi+8],ebp
       jbe       short M03_L00
       mov       rcx,7FFA3E31E0A8
       call      CORINFO_HELP_COUNTPROFILE32
       lea       edx,[rbp+1]
       mov       [rbx+10],edx
       mov       edx,ebp
       mov       rcx,rdi
       mov       r8,rsi
       call      qword ptr [7FFA3DA557B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       nop
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M03_L00:
       mov       rcx,7FFA3E31E0AC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFA3DBCE3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
; Total bytes of code 109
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E216F98
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F708]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E13F6C0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_Loop_ForComparison()
       push      rbp
       sub       rsp,0D0
       lea       rbp,[rsp+0D0]
       xor       eax,eax
       mov       [rbp-0A8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-88],3E8
       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-58],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-60],rax
       mov       rcx,[rbp-58]
       call      qword ptr [7FFA3DC6DF68]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-58]
       mov       [rbp-40],rax
       mov       rax,[rbp-60]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E261488
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       r11,7FFA3D990FF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFA3E261590
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-48]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E261598
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       r11,7FFA3D991000
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,259FDF22270
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E086868]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rcx,[rbp-40]
       mov       rdx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DB33598]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M00_L01:
       mov       eax,[rbp-88]
       dec       eax
       mov       [rbp-88],eax
       cmp       dword ptr [rbp-88],0
       jg        short M00_L02
       lea       rcx,[rbp-88]
       mov       edx,2D
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-48]
       mov       [rbp-78],rax
       mov       rcx,[rbp-78]
       mov       rdx,7FFA3E2616A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-78]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       r11,7FFA3D990FF8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFA3E2618BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+10]
       mov       r8,[rbp-40]
       mov       rdx,7FFA3E2613D8
       call      qword ptr [7FFA3E226E98]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,0D0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M00_L04
       mov       rcx,7FFA3E2617A8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-48]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFA3E2617B0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       r11,7FFA3D991008
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFA3E2618B8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 562
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+90]
       test      rdx,rdx
       je        short M01_L01
M01_L00:
       mov       rcx,rdx
       call      qword ptr [7FFA3DA45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,30
       pop       rbx
       ret
M01_L01:
       mov       rdx,7FFA3E2D6E98
       call      qword ptr [7FFA3DA4C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       short M01_L00
; Total bytes of code 84
```
```assembly
; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
; 			var safeValue = value ?? string.Empty;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (this._phone.FastEquals(safeValue))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (safeValue.HasValue(0, 50) is false)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				ExceptionThrower.ThrowArgumentOutOfRangeException(Resources.ErrorMessagePhoneNumberIsLimitedToCharacters, nameof(this.Phone));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (safeValue.Length > 0 && !RegexProcessor.HasPhoneNumberFormat(safeValue))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				ExceptionThrower.ThrowArgumentException(Resources.ErrorPhoneNumberInvalid, nameof(this.Phone));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			this._phone = safeValue;
; 			^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rax,[rbp+18]
       mov       [rbp-18],rax
       cmp       qword ptr [rbp+18],0
       jne       short M02_L00
       mov       rcx,7FFA3E33F460
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,259FDF10008
       mov       [rbp-18],rax
M02_L00:
       mov       rax,[rbp-18]
       mov       [rbp-8],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+38]
       mov       [rbp-20],rax
       mov       dword ptr [rbp-10],4
       lea       r8,[rbp-10]
       mov       rcx,[rbp-20]
       mov       rdx,[rbp-8]
       call      qword ptr [7FFA3E086988]; DotNetTips.Spargine.Extensions.StringExtensions.FastEquals(System.String, System.String, System.StringComparison ByRef)
       test      eax,eax
       je        short M02_L01
       mov       rcx,7FFA3E33F464
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,50
       pop       rbp
       ret
M02_L01:
       mov       rcx,[rbp-8]
       xor       edx,edx
       mov       r8d,32
       call      qword ptr [7FFA3E085C80]; DotNetTips.Spargine.Extensions.StringExtensions.HasValue(System.String, Int32, Int32)
       test      eax,eax
       jne       short M02_L02
       mov       rcx,7FFA3E33F468
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E085D10]
       mov       [rbp-28],rax
       mov       rcx,[rbp-28]
       mov       rdx,259FDF20048
       call      qword ptr [7FFA3E084318]
M02_L02:
       mov       rax,[rbp-8]
       cmp       dword ptr [rax+8],0
       jle       short M02_L03
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3E085D28]; DotNetTips.Spargine.Core.RegularExpressions.RegexProcessor.HasPhoneNumberFormat(System.String)
       test      eax,eax
       jne       short M02_L04
       mov       rcx,7FFA3E33F46C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3E085D40]
       mov       [rbp-30],rax
       mov       rcx,[rbp-30]
       mov       rdx,259FDF20048
       call      qword ptr [7FFA3E085D58]
M02_L03:
       mov       rcx,7FFA3E33F470
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       lea       rcx,[rax+38]
       mov       rdx,[rbp-8]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,50
       pop       rbp
       ret
M02_L04:
       mov       rcx,7FFA3E33F474
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M02_L03
; Total bytes of code 339
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       sub       rsp,28
       mov       r8,rdx
       inc       dword ptr [rcx+14]
       mov       rax,[rcx+8]
       mov       edx,[rcx+10]
       cmp       [rax+8],edx
       jbe       short M03_L00
       lea       r10d,[rdx+1]
       mov       [rcx+10],r10d
       mov       edx,edx
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       nop
       add       rsp,28
       ret
M03_L00:
       mov       rdx,r8
       add       rsp,28
       jmp       qword ptr [7FFA3DBBE3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
; Total bytes of code 59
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E247520
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E226F28]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E226EE0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_Loop_ForComparison()
       push      rbp
       sub       rsp,0D0
       lea       rbp,[rsp+0D0]
       xor       eax,eax
       mov       [rbp-0A8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-88],3E8
       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-58],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-60],rax
       mov       rcx,[rbp-58]
       call      qword ptr [7FFA3DC9DF68]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-58]
       mov       [rbp-40],rax
       mov       rax,[rbp-60]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E3142C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       r11,7FFA3D9C1648
       call      qword ptr [r11]
       mov       [rbp-48],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFA3E3143C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-48]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E3143D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       r11,7FFA3D9C1658
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,24D1DC02308
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E0B66D0]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
       mov       rcx,[rbp-40]
       mov       rdx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DB63598]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M00_L01:
       mov       eax,[rbp-88]
       dec       eax
       mov       [rbp-88],eax
       cmp       dword ptr [rbp-88],0
       jg        short M00_L02
       lea       rcx,[rbp-88]
       mov       edx,2D
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-48]
       mov       [rbp-78],rax
       mov       rcx,[rbp-78]
       mov       rdx,7FFA3E3144D8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-78]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       r11,7FFA3D9C1650
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFA3E3146F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+10]
       mov       r8,[rbp-40]
       mov       rdx,7FFA3E314210
       call      qword ptr [7FFA3E28F678]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,0D0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M00_L04
       mov       rcx,7FFA3E3145E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-48]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFA3E3145E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       r11,7FFA3D9C1660
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFA3E3146F0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 562
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+78]
       test      rdx,rdx
       je        short M01_L01
M01_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,30
       pop       rbx
       ret
M01_L01:
       mov       rdx,7FFA3E25DF08
       call      qword ptr [7FFA3DA7C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       short M01_L00
; Total bytes of code 80
```
```assembly
; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
; 			var safeValue = value ?? string.Empty;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (this._phone.FastEquals(safeValue))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (safeValue.HasValue(0, 50) is false)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				ExceptionThrower.ThrowArgumentOutOfRangeException(Resources.ErrorMessagePhoneNumberIsLimitedToCharacters, nameof(this.Phone));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (safeValue.Length > 0 && !RegexProcessor.HasPhoneNumberFormat(safeValue))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				ExceptionThrower.ThrowArgumentException(Resources.ErrorPhoneNumberInvalid, nameof(this.Phone));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			this._phone = safeValue;
; 			^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rcx,24D1DBF0008
       test      rdx,rdx
       cmove     rdx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+38]
       test      rcx,rcx
       je        near ptr M02_L20
       cmp       rcx,rsi
       je        near ptr M02_L19
       lea       rdx,[rcx+0C]
       mov       ecx,[rcx+8]
       lea       r8,[rsi+0C]
       mov       edi,[rsi+8]
       mov       eax,edi
       mov       [rbp-70],rdx
       mov       [rbp-68],ecx
       mov       [rbp-80],r8
       mov       [rbp-78],eax
       lea       rcx,[rbp-70]
       lea       rdx,[rbp-80]
       mov       r8d,4
       call      qword ptr [7FFA3DDF52A8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
       test      eax,eax
       jne       near ptr M02_L19
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-40],rcx
       mov       ecx,edi
       cmp       ecx,32
       jg        near ptr M02_L21
       test      edi,edi
       jle       near ptr M02_L18
       mov       rcx,20C88C01ED0
       mov       r14,[rcx]
       lea       r15,[rsi+0C]
       movzx     ecx,word ptr [r15]
       cmp       ecx,100
       jge       near ptr M02_L23
       mov       rax,7FFA93966C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M02_L25
M02_L00:
       lea       ecx,[rdi-1]
       movzx     ecx,word ptr [r15+rcx*2]
       cmp       ecx,100
       jge       near ptr M02_L24
       mov       rax,7FFA93966C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M02_L25
M02_L01:
       xor       ecx,ecx
       test      byte ptr [r14+40],40
       mov       r13d,ecx
       cmovne    r13d,edi
       mov       [rbp-88],r14
       lea       rcx,[r14+30]
       xor       eax,eax
       mov       r12,rax
       xchg      r12,[rcx]
       test      r12,r12
       je        near ptr M02_L26
M02_L02:
       mov       [rbp-90],r12
       mov       rdx,[r14+48]
       mov       rcx,r12
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E0B6250]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       xor       ecx,ecx
       mov       [r12+60],ecx
       lea       rcx,[r12+30]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r12+48],r13d
       xor       ecx,ecx
       mov       [r12+40],ecx
       mov       [r12+44],edi
       mov       [r12+4C],r13d
       mov       r14,[r12+28]
       test      r14,r14
       je        near ptr M02_L08
       mov       rdx,[r12+8]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r14+34],ecx
       mov       [r14+5C],edi
       mov       rcx,[r14+50]
       xor       eax,eax
       cmp       dword ptr [rcx+8],0
       jle       short M02_L04
M02_L03:
       xor       edx,edx
       mov       [rcx+rax*4+10],edx
       inc       eax
       cmp       [rcx+8],eax
       jg        short M02_L03
M02_L04:
       mov       byte ptr [r14+60],0
       mov       rcx,[r14+38]
       test      rcx,rcx
       je        short M02_L05
       xor       eax,eax
       mov       [rcx+18],rax
M02_L05:
       mov       r14,[rbp-90]
       mov       rcx,[r14+20]
       test      rcx,rcx
       je        near ptr M02_L11
       mov       rax,[r14+10]
       mov       eax,[rax+8]
       mov       [r14+50],eax
       mov       rax,[r14+18]
       mov       eax,[rax+8]
       mov       [r14+54],eax
       mov       ecx,[rcx+8]
       mov       [r14+58],ecx
M02_L06:
       mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner
       cmp       [r14],rdx
       jne       near ptr M02_L14
       mov       edx,[r14+4C]
       cmp       edx,edi
       jae       near ptr M02_L12
       test      edx,edx
       jne       near ptr M02_L12
       mov       [rbp-70],r15
       mov       [rbp-68],edi
       lea       rdx,[rbp-70]
       mov       rcx,r14
       call      qword ptr [7FFA3E0B6328]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>F8C5C44EFC41DDDDAED04BDF3EA94D56D13ED472F4B2CA1C272CFA62E55530174__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        near ptr M02_L13
M02_L07:
       mov       rcx,[r14+28]
       mov       rcx,[rcx+50]
       cmp       dword ptr [rcx+8],0
       jbe       near ptr M02_L15
       cmp       dword ptr [rcx+10],0
       jle       near ptr M02_L16
       mov       edi,1
       jmp       near ptr M02_L17
M02_L08:
       mov       rcx,[r12+30]
       mov       r14,[rcx+18]
       test      r14,r14
       je        short M02_L09
       mov       rcx,offset MT_System.Text.RegularExpressions.MatchSparse
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdx,[r12+30]
       mov       [rsp+20],edi
       mov       r8,[r12+30]
       mov       r8d,[r8+44]
       mov       r9,[r12+8]
       mov       rcx,r13
       call      qword ptr [7FFA3E0B62C8]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
       lea       rcx,[r13+68]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M02_L10
M02_L09:
       mov       rcx,offset MT_System.Text.RegularExpressions.Match
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       [rsp+20],edi
       mov       r8,[r12+30]
       mov       r8d,[r8+44]
       mov       rdx,[r12+30]
       mov       r9,[r12+8]
       mov       rcx,r13
       call      qword ptr [7FFA3E0B62C8]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
M02_L10:
       lea       rcx,[r12+28]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M02_L05
M02_L11:
       mov       rcx,r14
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       r13d,[r14+5C]
       shl       r13d,3
       mov       r12d,r13d
       mov       edx,20
       cmp       r13d,20
       cmovl     r12d,edx
       mov       edx,10
       cmp       r13d,10
       cmovl     r13d,edx
       movsxd    rdx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[r14+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+50],r12d
       movsxd    rdx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[r14+18]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+54],r13d
       mov       rcx,offset MT_System.Int32[]
       mov       edx,20
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[r14+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [r14+58],20
       jmp       near ptr M02_L06
M02_L12:
       mov       [r14+4C],edi
       jmp       near ptr M02_L07
M02_L13:
       mov       [r14+4C],edi
       jmp       near ptr M02_L07
M02_L14:
       mov       [rbp-70],r15
       mov       [rbp-68],edi
       lea       rdx,[rbp-70]
       mov       rcx,r14
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L07
M02_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L16:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-60],xmm0
       mov       dword ptr [rsp+20],0FFFFFFFF
       lea       rcx,[rbp-60]
       xor       edx,edx
       mov       r8d,0FFFFFFFF
       mov       r9d,0FFFFFFFF
       call      qword ptr [7FFA3E0B6490]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
       movzx     edi,byte ptr [rbp-54]
M02_L17:
       mov       rax,[rbp-88]
       lea       rcx,[rax+30]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       test      edi,edi
       je        near ptr M02_L27
M02_L18:
       lea       rcx,[rbx+38]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M02_L19:
       nop
       add       rsp,88
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L20:
       call      qword ptr [7FFA3DC9E2F8]
       mov       ecx,1B1
       mov       rdx,7FFA3DEB4B60
       call      qword ptr [7FFA3DC97798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFA3DD54F28
       call      qword ptr [7FFA3DC97798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA77840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFA3DEB4B60
       call      qword ptr [7FFA3DC97798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFA3DA77840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFA3E28EC88]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3E28ECA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M02_L21:
       call      qword ptr [7FFA3E0B5F50]
       mov       r14,rax
       test      r14,r14
       jne       short M02_L22
       call      qword ptr [7FFA3E28ECB8]
       mov       r14,rax
M02_L22:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       mov       r8,r14
       mov       rdx,24D1DC000F8
       call      qword ptr [7FFA3DC9E070]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L23:
       call      qword ptr [7FFA3E17FF90]
       test      eax,eax
       jne       short M02_L25
       jmp       near ptr M02_L00
M02_L24:
       call      qword ptr [7FFA3E17FF90]
       test      eax,eax
       je        near ptr M02_L01
M02_L25:
       mov       [rbp-70],r15
       mov       [rbp-68],edi
       lea       rdx,[rbp-70]
       lea       rcx,[rbp-50]
       call      qword ptr [7FFA3DEAC018]; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
       mov       r15,[rbp-50]
       mov       edi,[rbp-48]
       jmp       near ptr M02_L01
M02_L26:
       mov       rcx,[r14+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r12,rax
       jmp       near ptr M02_L02
M02_L27:
       call      qword ptr [7FFA3E0B5F80]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M02_L28
       call      qword ptr [7FFA3E28ECD0]
       mov       rbx,rax
M02_L28:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,13C5
       mov       rdx,7FFA3DD54458
       call      qword ptr [7FFA3DC97798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFA3DDFC330]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rax,[rbp-88]
       lea       rcx,[rax+30]
       mov       rdx,[rbp-90]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 1508
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       sub       rsp,28
       mov       r8,rdx
       inc       dword ptr [rcx+14]
       mov       rax,[rcx+8]
       mov       edx,[rcx+10]
       cmp       [rax+8],edx
       jbe       short M03_L00
       lea       r10d,[rdx+1]
       mov       [rcx+10],r10d
       mov       edx,edx
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       nop
       add       rsp,28
       ret
M03_L00:
       mov       rdx,r8
       add       rsp,28
       jmp       qword ptr [7FFA3DBEE3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
; Total bytes of code 59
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
       je        short M04_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M04_L01
M04_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2FD590
       call      qword ptr [7FFA3DC97B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M04_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E28F708]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E28F6C0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddDistinct()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rdx,[rax+2F0]
       mov       rax,[rbp+10]
       mov       r8,[rax+2F8]
       mov       rcx,7FFA3E29F710
       call      qword ptr [7FFA3E257D80]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E29F828
       call      qword ptr [7FFA3E257DB0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 93
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
; 			if (collection is null)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				return [];
; 				^^^^^^^^^^
; 			if (items is null)
; 			^^^^^^^^^^^^^^^^^^
; 				return collection;
; 				^^^^^^^^^^^^^^^^^^
; 			var itemsList = items as ICollection<T> ?? [.. items];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (itemsList.Count == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return collection;
; 				^^^^^^^^^^^^^^^^^^
; 			var hashSet = new HashSet<T>(collection);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			_ = hashSet.AddRange(itemsList);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,0E0
       lea       rbp,[rsp+0E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       cmp       qword ptr [rbp+18],0
       jne       short M01_L02
       mov       rcx,7FFA3E3CC3F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-78],rax
       mov       rax,[rbp-78]
       cmp       qword ptr [rax+8],38
       jle       short M01_L00
       mov       rax,[rbp-78]
       mov       rax,[rax+38]
       mov       [rbp-80],rax
       cmp       qword ptr [rbp-80],0
       je        short M01_L00
       mov       rax,[rbp-80]
       mov       [rbp-60],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2877A8
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M01_L01:
       mov       rcx,[rbp-60]
       call      qword ptr [7FFA3DDFD5D8]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
       nop
       add       rsp,0E0
       pop       rbp
       ret
M01_L02:
       cmp       qword ptr [rbp+20],0
       jne       short M01_L03
       mov       rcx,7FFA3E3CC3F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       add       rsp,0E0
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M01_L04
       mov       rax,[rbp-88]
       mov       [rbp-18],rax
       jmp       short M01_L05
M01_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E286E60
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M01_L05:
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+20]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       [rbp-20],rax
       mov       rax,[rbp-20]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-20],0
       jne       near ptr M01_L08
       mov       rcx,7FFA3E3CC3F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       mov       rax,[rbp-90]
       cmp       qword ptr [rax+8],30
       jle       short M01_L06
       mov       rax,[rbp-90]
       mov       rax,[rax+30]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M01_L06
       mov       rax,[rbp-98]
       mov       [rbp-58],rax
       jmp       short M01_L07
M01_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E287768
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M01_L07:
       mov       rcx,[rbp-58]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       call      qword ptr [7FFA3DC9ECB8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rcx,[rbp-50]
       mov       rdx,[rbp+20]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DEA5590]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rax,[rbp-50]
       mov       [rbp-28],rax
M01_L08:
       mov       rax,[rbp-28]
       mov       [rbp-10],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0A0],rax
       cmp       qword ptr [rbp-0A0],0
       je        short M01_L09
       mov       rax,[rbp-0A0]
       mov       [rbp-30],rax
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E286EE0
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-30],rax
M01_L10:
       mov       rax,[rbp-10]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E3CC400
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,[rbp-30]
       mov       rax,[rbp-30]
       call      qword ptr [rax]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFA3E3CC508
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       add       rsp,0E0
       pop       rbp
       ret
M01_L11:
       mov       rcx,7FFA3E3CC50C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-0A8],rax
       cmp       qword ptr [rbp-0A8],0
       je        short M01_L12
       mov       rax,[rbp-0A8]
       mov       [rbp-40],rax
       jmp       short M01_L13
M01_L12:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E287198
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-40],rax
M01_L13:
       mov       rcx,[rbp-40]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-38],rax
       mov       rcx,[rbp-38]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E257E58]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-0B0],rax
       cmp       qword ptr [rbp-0B0],0
       je        short M01_L14
       mov       rax,[rbp-0B0]
       mov       [rbp-48],rax
       jmp       short M01_L15
M01_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E287538
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-48],rax
M01_L15:
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rcx,[rbp-48]
       mov       rdx,[rbp-38]
       mov       r8,[rbp-10]
       mov       r9d,1
       call      qword ptr [7FFA3E257DE0]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rax,[rbp-38]
       add       rsp,0E0
       pop       rbp
       ret
; Total bytes of code 841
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
       mov       rdx,7FFA3E288B98
       call      qword ptr [7FFA3DC9C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E25C210]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E25C1C8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddDistinct()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rdx,[rax+2F0]
       mov       rax,[rbp+10]
       mov       r8,[rax+2F8]
       mov       rcx,7FFA3E27FCD0
       call      qword ptr [7FFA3E246AF0]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E27FDE8
       call      qword ptr [7FFA3E246B20]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 93
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
; 			if (collection is null)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				return [];
; 				^^^^^^^^^^
; 			if (items is null)
; 			^^^^^^^^^^^^^^^^^^
; 				return collection;
; 				^^^^^^^^^^^^^^^^^^
; 			var itemsList = items as ICollection<T> ?? [.. items];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (itemsList.Count == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return collection;
; 				^^^^^^^^^^^^^^^^^^
; 			var hashSet = new HashSet<T>(collection);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			_ = hashSet.AddRange(itemsList);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,0E0
       lea       rbp,[rsp+0E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       cmp       qword ptr [rbp+18],0
       jne       short M01_L02
       mov       rcx,7FFA3E3A8928
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-78],rax
       mov       rax,[rbp-78]
       cmp       qword ptr [rax+8],38
       jle       short M01_L00
       mov       rax,[rbp-78]
       mov       rax,[rax+38]
       mov       [rbp-80],rax
       cmp       qword ptr [rbp-80],0
       je        short M01_L00
       mov       rax,[rbp-80]
       mov       [rbp-60],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E267728
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M01_L01:
       mov       rcx,[rbp-60]
       call      qword ptr [7FFA3DDEC888]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
       nop
       add       rsp,0E0
       pop       rbp
       ret
M01_L02:
       cmp       qword ptr [rbp+20],0
       jne       short M01_L03
       mov       rcx,7FFA3E3A892C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       add       rsp,0E0
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M01_L04
       mov       rax,[rbp-88]
       mov       [rbp-18],rax
       jmp       short M01_L05
M01_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E266DE0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M01_L05:
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+20]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       [rbp-20],rax
       mov       rax,[rbp-20]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-20],0
       jne       near ptr M01_L08
       mov       rcx,7FFA3E3A8930
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       mov       rax,[rbp-90]
       cmp       qword ptr [rax+8],30
       jle       short M01_L06
       mov       rax,[rbp-90]
       mov       rax,[rax+30]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M01_L06
       mov       rax,[rbp-98]
       mov       [rbp-58],rax
       jmp       short M01_L07
M01_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2676E8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M01_L07:
       mov       rcx,[rbp-58]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       call      qword ptr [7FFA3DC8DF68]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rcx,[rbp-50]
       mov       rdx,[rbp+20]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DE94840]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rax,[rbp-50]
       mov       [rbp-28],rax
M01_L08:
       mov       rax,[rbp-28]
       mov       [rbp-10],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0A0],rax
       cmp       qword ptr [rbp-0A0],0
       je        short M01_L09
       mov       rax,[rbp-0A0]
       mov       [rbp-30],rax
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E266E60
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-30],rax
M01_L10:
       mov       rax,[rbp-10]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E3A8938
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,[rbp-30]
       mov       rax,[rbp-30]
       call      qword ptr [rax]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFA3E3A8A40
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       add       rsp,0E0
       pop       rbp
       ret
M01_L11:
       mov       rcx,7FFA3E3A8A44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-0A8],rax
       cmp       qword ptr [rbp-0A8],0
       je        short M01_L12
       mov       rax,[rbp-0A8]
       mov       [rbp-40],rax
       jmp       short M01_L13
M01_L12:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E267118
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-40],rax
M01_L13:
       mov       rcx,[rbp-40]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-38],rax
       mov       rcx,[rbp-38]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E246BC8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-0B0],rax
       cmp       qword ptr [rbp-0B0],0
       je        short M01_L14
       mov       rax,[rbp-0B0]
       mov       [rbp-48],rax
       jmp       short M01_L15
M01_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2674B8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-48],rax
M01_L15:
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rcx,[rbp-48]
       mov       rdx,[rbp-38]
       mov       r8,[rbp-10]
       mov       r9d,1
       call      qword ptr [7FFA3E246B50]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rax,[rbp-38]
       add       rsp,0E0
       pop       rbp
       ret
; Total bytes of code 841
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
       mov       rdx,7FFA3E268B18
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E246F70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E246F28]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddDistinct()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rdx,[rax+2F0]
       mov       rax,[rbp+10]
       mov       r8,[rax+2F8]
       mov       rcx,7FFA3E3B3E88
       call      qword ptr [7FFA3E394D08]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E3B3FA0
       call      qword ptr [7FFA3E394D38]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 93
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
; 			if (collection is null)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				return [];
; 				^^^^^^^^^^
; 			if (items is null)
; 			^^^^^^^^^^^^^^^^^^
; 				return collection;
; 				^^^^^^^^^^^^^^^^^^
; 			var itemsList = items as ICollection<T> ?? [.. items];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (itemsList.Count == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return collection;
; 				^^^^^^^^^^^^^^^^^^
; 			var hashSet = new HashSet<T>(collection);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			_ = hashSet.AddRange(itemsList);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,0E0
       lea       rbp,[rsp+0E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       cmp       qword ptr [rbp+18],0
       jne       short M01_L02
       mov       rcx,7FFA3E42D620
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-78],rax
       mov       rax,[rbp-78]
       cmp       qword ptr [rax+8],38
       jle       short M01_L00
       mov       rax,[rbp-78]
       mov       rax,[rax+38]
       mov       [rbp-80],rax
       cmp       qword ptr [rbp-80],0
       je        short M01_L00
       mov       rax,[rbp-80]
       mov       [rbp-60],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A9748
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-60],rax
M01_L01:
       mov       rcx,[rbp-60]
       call      qword ptr [7FFA3DDBC888]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
       nop
       add       rsp,0E0
       pop       rbp
       ret
M01_L02:
       cmp       qword ptr [rbp+20],0
       jne       short M01_L03
       mov       rcx,7FFA3E42D624
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       add       rsp,0E0
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-88],rax
       cmp       qword ptr [rbp-88],0
       je        short M01_L04
       mov       rax,[rbp-88]
       mov       [rbp-18],rax
       jmp       short M01_L05
M01_L04:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A8E18
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M01_L05:
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+20]
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       [rbp-20],rax
       mov       rax,[rbp-20]
       mov       [rbp-28],rax
       cmp       qword ptr [rbp-20],0
       jne       near ptr M01_L08
       mov       rcx,7FFA3E42D628
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       [rbp-90],rax
       mov       rax,[rbp-90]
       cmp       qword ptr [rax+8],30
       jle       short M01_L06
       mov       rax,[rbp-90]
       mov       rax,[rax+30]
       mov       [rbp-98],rax
       cmp       qword ptr [rbp-98],0
       je        short M01_L06
       mov       rax,[rbp-98]
       mov       [rbp-58],rax
       jmp       short M01_L07
M01_L06:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A9720
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-58],rax
M01_L07:
       mov       rcx,[rbp-58]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       call      qword ptr [7FFA3DC5DF68]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rcx,[rbp-50]
       mov       rdx,[rbp+20]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DE64840]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rax,[rbp-50]
       mov       [rbp-28],rax
M01_L08:
       mov       rax,[rbp-28]
       mov       [rbp-10],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-0A0],rax
       cmp       qword ptr [rbp-0A0],0
       je        short M01_L09
       mov       rax,[rbp-0A0]
       mov       [rbp-30],rax
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A8E98
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-30],rax
M01_L10:
       mov       rax,[rbp-10]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E42D630
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,[rbp-30]
       mov       rax,[rbp-30]
       call      qword ptr [rax]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFA3E42D738
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       add       rsp,0E0
       pop       rbp
       ret
M01_L11:
       mov       rcx,7FFA3E42D73C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+20]
       mov       [rbp-0A8],rax
       cmp       qword ptr [rbp-0A8],0
       je        short M01_L12
       mov       rax,[rbp-0A8]
       mov       [rbp-40],rax
       jmp       short M01_L13
M01_L12:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A9150
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-40],rax
M01_L13:
       mov       rcx,[rbp-40]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-38],rax
       mov       rcx,[rbp-38]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFA3E394DC8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+28]
       mov       [rbp-0B0],rax
       cmp       qword ptr [rbp-0B0],0
       je        short M01_L14
       mov       rax,[rbp-0B0]
       mov       [rbp-48],rax
       jmp       short M01_L15
M01_L14:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E3A94F0
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-48],rax
M01_L15:
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rcx,[rbp-48]
       mov       rdx,[rbp-38]
       mov       r8,[rbp-10]
       mov       r9d,1
       call      qword ptr [7FFA3E394D68]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rax,[rbp-38]
       add       rsp,0E0
       pop       rbp
       ret
; Total bytes of code 841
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
       mov       rdx,7FFA3E3AAFA8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E395170]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E395128]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E14F5E8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E23F690
       call      qword ptr [7FFA3E14F588]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E23F7A8
       call      qword ptr [7FFA3E14F5B8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 117
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2271D0
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E14F600]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 161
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E227358
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E14F660]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E14F618]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E247258]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E271BA0
       call      qword ptr [7FFA3E2471F8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E271CB8
       call      qword ptr [7FFA3E247228]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 117
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E25ABF8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E247270]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 161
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E25AD80
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E2472D0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E247288]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E226C10]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E25FBC8
       mov       r9d,1
       call      qword ptr [7FFA3E226BB0]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E25FCE0
       call      qword ptr [7FFA3E226BE0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 123
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9d
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E247320
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E226C28]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       mov       ecx,[rbp+28]
       mov       [rax+41],cl
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 175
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2474B0
       call      qword ptr [7FFA3DC67B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E226C88]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E226C40]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E11F618]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E20F690
       mov       r9d,1
       call      qword ptr [7FFA3E11F5B8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E20F7A8
       call      qword ptr [7FFA3E11F5E8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 123
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9d
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F7238
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E11F630]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       mov       ecx,[rbp+28]
       mov       [rax+41],cl
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 175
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E1F73C8
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E11F690]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E11F648]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+41],1
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 131
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+41],1
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 131
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+41],1
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 131
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+41],1
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 131
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+41],1
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 131
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+41],1
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 131
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E14F6D8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E23FBC8
       call      qword ptr [7FFA3E14F678]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E23FCE0
       call      qword ptr [7FFA3E14F6A8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 117
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E2272B8
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E14F6F0]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 161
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E227440
       call      qword ptr [7FFA3DC87B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E14F750]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E14F708]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E11F5E8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E20F690
       call      qword ptr [7FFA3E11F588]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E20F7A8
       call      qword ptr [7FFA3E11F5B8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 117
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E1F71D0
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E11F600]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 161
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E1F7358
       call      qword ptr [7FFA3DC57B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E11F660]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E11F618]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+38],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+3C],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 127
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F6D8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E22FCD0
       xor       r9d,r9d
       call      qword ptr [7FFA3E13F678]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E22FDE8
       call      qword ptr [7FFA3E13F6A8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 120
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217320
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E13F6F0]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+38]
       mov       rdx,[rbp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 182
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2174B0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F750]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E13F708]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-18],xmm4
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-10],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F6D8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-18],rax
       mov       r8,[rbp-18]
       mov       rdx,[rbp-10]
       mov       rcx,7FFA3E22FBB8
       xor       r9d,r9d
       call      qword ptr [7FFA3E13F678]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       mov       r8,[rbp-8]
       mov       rdx,7FFA3E22FCD0
       call      qword ptr [7FFA3E13F6A8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 120
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFA3E217320
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rcx,[rbp-18]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rcx,[rbp-10]
       mov       edx,0FFFFFFFE
       call      qword ptr [7FFA3E13F6F0]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rax,[rbp-10]
       lea       rcx,[rax+18]
       mov       rdx,[rbp+18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+28]
       mov       rdx,[rbp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       lea       rcx,[rax+38]
       mov       rdx,[rbp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-10]
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 182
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFA3E2174B0
       call      qword ptr [7FFA3DC77B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E13F750]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E13F708]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+50],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+54],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+50],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+54],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+50],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+54],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+50],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+54],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+50],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+54],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,[rbx+50]
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       dword ptr [rbp+50],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+54],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbp+38],rcx
       mov       [rsp+20],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```

