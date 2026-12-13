## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.AppInfo()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,2630A400260
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L01
       mov       rsi,[rcx+18]
M00_L00:
       mov       [rsp+20],rsi
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      qword ptr [7FFE18DB4960]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       short M00_L00
; Total bytes of code 90
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M01_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M01_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M01_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE6AC6E1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M01_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M01_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M01_L03:
       cmp       ecx,8
       ja        short M01_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M01_L00]
       add       rdx,r8
       jmp       rdx
M01_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE6AC64C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1A0]
       jmp       short M01_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFE6AC6E1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M01_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFE6AC4B838]
       mov       rcx,rax
       call      qword ptr [7FFE6AC52EA0]
       mov       rcx,rax
       call      qword ptr [7FFE6AC74010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1B8]
       jmp       near ptr M01_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M01_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1B8]
       jmp       near ptr M01_L01
M01_L05:
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1C8]
       jmp       near ptr M01_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFE6AC6E1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M01_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.CurrentCulture()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       short M00_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M00_L02
M00_L00:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M00_L01
       mov       rax,2AE8AC00110
       mov       rax,[rax]
       test      rax,rax
       jne       short M00_L01
       mov       rax,2AE8AC000F0
       mov       rax,[rax]
       test      rax,rax
       je        short M00_L03
M00_L01:
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
M00_L02:
       mov       ecx,2
       call      qword ptr [7FFE190E55A8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M00_L00
M00_L03:
       call      qword ptr [7FFE18C45E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       jmp       short M00_L01
; Total bytes of code 157
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFE6AC61D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M01_L01
       cmp       [rax],ecx
       jle       short M01_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M01_L03
M01_L00:
       add       rsp,20
       pop       rbx
       ret
M01_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M01_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M01_L00
M01_L02:
       cmp       [rax+4],edx
       jle       short M01_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M01_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L03
       jmp       short M01_L00
M01_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       push      rsi
       push      rbx
       sub       rsp,28
       call      qword ptr [7FFE6AC497E8]
       mov       rbx,rax
       mov       rsi,rbx
       call      qword ptr [7FFE6AC60A30]
       mov       rdx,rax
       test      rsi,rsi
       je        short M02_L00
       mov       rcx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE6AC61BD0]
       mov       rax,[rbx]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       call      qword ptr [7FFE6AC5F418]
       int       3
; Total bytes of code 61
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.CurrentThreadId()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,26D7F402228
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L01
       mov       rsi,[rcx+18]
M00_L00:
       cmp       [rsi],sil
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       rcx,[rbx+90]
       mov       [rcx+38],eax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      qword ptr [7FFE18D940D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       short M00_L00
; Total bytes of code 69
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M01_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M01_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M01_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE6AC6E1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M01_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M01_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M01_L03:
       cmp       ecx,8
       ja        short M01_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M01_L00]
       add       rdx,r8
       jmp       rdx
M01_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE6AC64C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1A0]
       jmp       short M01_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFE6AC6E1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M01_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFE6AC4B838]
       mov       rcx,rax
       call      qword ptr [7FFE6AC52EA0]
       mov       rcx,rax
       call      qword ptr [7FFE6AC74010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1B8]
       jmp       near ptr M01_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M01_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1B8]
       jmp       near ptr M01_L01
M01_L05:
       mov       rcx,rbx
       call      qword ptr [7FFE6AC6E1C8]
       jmp       near ptr M01_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFE6AC6E1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M01_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.CurrentUICulture()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       short M00_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M00_L02
M00_L00:
       mov       rax,[rax+18]
       test      rax,rax
       jne       short M00_L01
       mov       rax,24312400108
       mov       rax,[rax]
       test      rax,rax
       jne       short M00_L01
       mov       rax,243124000F8
       mov       rax,[rax]
       test      rax,rax
       jne       short M00_L01
       call      qword ptr [7FFE18C54150]; System.Globalization.CultureInfo.InitializeUserDefaultUICulture()
M00_L01:
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
M00_L02:
       mov       ecx,2
       call      qword ptr [7FFE190F55F0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M00_L00
; Total bytes of code 155
```
```assembly
; System.Globalization.CultureInfo.InitializeUserDefaultUICulture()
       push      rsi
       push      rbx
       sub       rsp,28
       call      qword ptr [7FFE6AC497E8]
       mov       rbx,rax
       lea       rsi,[rbx+8]
       call      qword ptr [7FFE6AC60A38]
       mov       rdx,rax
       test      rsi,rsi
       je        short M01_L00
       mov       rcx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE6AC61BD0]
       mov       rax,[rbx+8]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L00:
       call      qword ptr [7FFE6AC5F418]
       int       3
; Total bytes of code 63
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFE6AC61D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M02_L01
       cmp       [rax],ecx
       jle       short M02_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M02_L03
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M02_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M02_L00
M02_L02:
       cmp       [rax+4],edx
       jle       short M02_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M02_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M02_L03
       jmp       short M02_L00
M02_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.ExecutingFolder()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,2BA71C00248
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1907AC58
       mov       r9,7FFE1897D0B0
       call      qword ptr [7FFE18A36E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,2BA71C00248
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.GetCultureNames()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,2E304002248
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_<>f__AnonymousDelegate0<System.Globalization.CultureTypes, System.Collections.ObjectModel.ReadOnlyCollection<System.String>>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1907ACA0
       mov       r9,7FFE1897D1A0
       call      qword ptr [7FFE18A36E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,2E304002248
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.GetEnvironmentVariables()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,2245B400258
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Collections.Generic.IReadOnlyDictionary<System.String, System.String>>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1904AC88
       mov       r9,7FFE1894D0B0
       call      qword ptr [7FFE18A06E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,2245B400258
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.GetProcessorInformation()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,2403D000260
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Core.ProcessorInformation>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1906ACB8
       mov       r9,7FFE1896D1A0
       call      qword ptr [7FFE18A26E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,2403D000260
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.InstalledUICulture()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rax,20971C000F0
       mov       rax,[rax]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
M00_L01:
       call      qword ptr [7FFE18C25E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       jmp       short M00_L00
; Total bytes of code 79
```
```assembly
; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       push      rsi
       push      rbx
       sub       rsp,28
       call      qword ptr [7FFE6AC497E8]
       mov       rbx,rax
       mov       rsi,rbx
       call      qword ptr [7FFE6AC60A30]
       mov       rdx,rax
       test      rsi,rsi
       je        short M01_L00
       mov       rcx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE6AC61BD0]
       mov       rax,[rbx]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L00:
       call      qword ptr [7FFE6AC5F418]
       int       3
; Total bytes of code 61
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.IsRunning()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,1B91D800268
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1904ACA0
       mov       r9,7FFE1894D0B0
       call      qword ptr [7FFE18A06E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,1B91D800268
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.IsRunningFromAspNet()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,128AEC02268
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1906AC70
       mov       r9,7FFE1896D0B0
       call      qword ptr [7FFE18A26E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,128AEC02268
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.IsUserAdministrator()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,252FA400278
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1907AC70
       mov       r9,7FFE1897D0B0
       call      qword ptr [7FFE18A36E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,252FA400278
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.MaxDegreeOfParallelism()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,20F6C800280
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1906AC58
       mov       r9,7FFE1896D0B0
       call      qword ptr [7FFE18A26E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,20F6C800280
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.OSArchitecture()
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
       call      qword ptr [7FFE1908EB98]; System.Runtime.InteropServices.RuntimeInformation.get_OSArchitecture()
       mov       [rsp+28],eax
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFE1908EC10]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Runtime.InteropServices.Architecture, System.Private.CoreLib]](System.Runtime.InteropServices.Architecture ByRef)
       nop
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 45
```
```assembly
; System.Runtime.InteropServices.RuntimeInformation.get_OSArchitecture()
       push      rbp
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+70]
       mov       eax,[7FFE1898B170]
       dec       eax
       js        short M01_L01
M01_L00:
       add       rsp,68
       pop       rbx
       pop       rbp
       ret
M01_L01:
       mov       rcx,2D01452D220
       xor       edx,edx
       mov       r8d,800
       call      qword ptr [7FFE18F66E50]; Interop+Kernel32.LoadLibraryEx(System.String, IntPtr, Int32)
       mov       rcx,rax
       lea       r8,[rbp-10]
       mov       rdx,2D0145313F0
       call      qword ptr [7FFE19107480]
       test      eax,eax
       je        short M01_L03
       mov       rbx,[rbp-10]
       call      00007FFE18A38C60
       mov       rcx,rax
       lea       r8,[rbp-20]
       lea       rdx,[rbp-18]
       mov       r10,rbx
       mov       r11,2D013F2D0E0
       call      CORINFO_HELP_PINVOKE_CALLI
       test      eax,eax
       je        short M01_L02
       movzx     ecx,word ptr [rbp-20]
       call      qword ptr [7FFE1908EBB0]; System.Runtime.InteropServices.RuntimeInformation.MapMachineConstant(UInt16)
       jmp       short M01_L04
M01_L02:
       mov       eax,1
       jmp       short M01_L04
M01_L03:
       lea       rcx,[rbp-50]
       call      00007FFE18A38C30
       movzx     ecx,word ptr [rbp-50]
       call      qword ptr [7FFE19105E30]
M01_L04:
       lea       ecx,[rax+1]
       mov       [7FFE1898B170],ecx
       jmp       near ptr M01_L00
; Total bytes of code 176
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Runtime.InteropServices.Architecture, System.Private.CoreLib]](System.Runtime.InteropServices.Architecture ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.OSDescription()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       call      qword ptr [7FFE1908EB98]; System.Runtime.InteropServices.RuntimeInformation.get_OSDescription()
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```
```assembly
; System.Runtime.InteropServices.RuntimeInformation.get_OSDescription()
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,0A0
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+10],ymm4
       vmovdqu   ymmword ptr [rbp+30],ymm4
       vmovdqu   ymmword ptr [rbp+50],ymm4
       mov       rax,4AD0BF593145
       mov       [rbp+8],rax
       mov       rax,25A95400270
       mov       rbx,[rax]
       test      rbx,rbx
       je        short M01_L02
M01_L00:
       mov       rax,rbx
       mov       r8,4AD0BF593145
       cmp       [rbp+8],r8
       je        short M01_L01
       call      CORINFO_HELP_FAIL_FAST
M01_L01:
       nop
       lea       rsp,[rbp+70]
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       call      qword ptr [7FFE1908EBB0]; System.Environment.get_OSVersion()
       mov       rbx,rax
       mov       rsi,[rbx+8]
       test      [rsp],esp
       sub       rsp,200
       lea       rax,[rsp+30]
       mov       rcx,[rbx+10]
       mov       rdx,29B14550008
       test      rcx,rcx
       cmove     rcx,rdx
       cmp       dword ptr [rcx+8],0
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M01_L11
       mov       [rbp+10],rax
       mov       dword ptr [rbp+18],100
       lea       rcx,[rbp+10]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+48]
       mov       edx,4
       mov       r8d,5
       xor       r9d,r9d
       call      qword ptr [7FFE18C6F3A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32, System.IFormatProvider, System.Span`1<Char>)
       lea       rcx,[rbp+48]
       mov       rdx,29B145613F0
       call      qword ptr [7FFE18C6E430]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       ecx,[rbp+58]
       cmp       ecx,[rbp+68]
       ja        near ptr M01_L16
       mov       rdx,[rbp+60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+68]
       sub       eax,ecx
       je        short M01_L03
       mov       word ptr [rdx],20
       mov       ecx,[rbp+58]
       inc       ecx
       mov       [rbp+58],ecx
       jmp       short M01_L04
M01_L03:
       lea       rcx,[rbp+48]
       mov       rdx,29B14557A00
       call      qword ptr [7FFE1908C660]
M01_L04:
       mov       edx,[rsi+8]
       lea       rcx,[rbp+48]
       call      qword ptr [7FFE1908EBF8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.UInt32, System.Private.CoreLib]](UInt32)
       mov       ecx,[rbp+58]
       cmp       ecx,[rbp+68]
       ja        near ptr M01_L16
       mov       rdx,[rbp+60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+68]
       sub       eax,ecx
       je        short M01_L05
       mov       word ptr [rdx],2E
       mov       ecx,[rbp+58]
       inc       ecx
       mov       [rbp+58],ecx
       jmp       short M01_L06
M01_L05:
       lea       rcx,[rbp+48]
       mov       rdx,29B14550658
       call      qword ptr [7FFE1908C660]
M01_L06:
       mov       edx,[rsi+0C]
       lea       rcx,[rbp+48]
       call      qword ptr [7FFE1908EBF8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.UInt32, System.Private.CoreLib]](UInt32)
       mov       ecx,[rbp+58]
       cmp       ecx,[rbp+68]
       ja        near ptr M01_L16
       mov       rdx,[rbp+60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+68]
       sub       eax,ecx
       je        short M01_L07
       mov       word ptr [rdx],2E
       mov       ecx,[rbp+58]
       inc       ecx
       mov       [rbp+58],ecx
       jmp       short M01_L08
M01_L07:
       lea       rcx,[rbp+48]
       mov       rdx,29B14550658
       call      qword ptr [7FFE1908C660]
M01_L08:
       mov       edx,[rsi+10]
       lea       rcx,[rbp+48]
       call      qword ptr [7FFE1908EBF8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.UInt32, System.Private.CoreLib]](UInt32)
       mov       ecx,[rbp+58]
       cmp       ecx,[rbp+68]
       ja        near ptr M01_L16
       mov       rdx,[rbp+60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+68]
       sub       eax,ecx
       je        short M01_L09
       mov       word ptr [rdx],20
       mov       ecx,[rbp+58]
       inc       ecx
       mov       [rbp+58],ecx
       jmp       short M01_L10
M01_L09:
       lea       rcx,[rbp+48]
       mov       rdx,29B14557A00
       call      qword ptr [7FFE1908C660]
M01_L10:
       mov       rdx,[rbx+10]
       mov       rcx,29B14550008
       test      rdx,rdx
       cmove     rdx,rcx
       lea       rcx,[rbp+48]
       call      qword ptr [7FFE18C6E430]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp+48]
       call      qword ptr [7FFE18C64EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       rbx,rax
       jmp       near ptr M01_L20
M01_L11:
       mov       [rbp+10],rax
       mov       dword ptr [rbp+18],100
       lea       rcx,[rbp+10]
       mov       [rsp+20],rcx
       lea       rcx,[rbp+20]
       mov       edx,3
       mov       r8d,4
       xor       r9d,r9d
       call      qword ptr [7FFE18C6F3A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32, System.IFormatProvider, System.Span`1<Char>)
       lea       rcx,[rbp+20]
       mov       rdx,29B145613F0
       call      qword ptr [7FFE18C6E430]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       ecx,[rbp+30]
       cmp       ecx,[rbp+40]
       ja        near ptr M01_L16
       mov       rdx,[rbp+38]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+40]
       sub       eax,ecx
       je        short M01_L12
       mov       word ptr [rdx],20
       mov       ecx,[rbp+30]
       inc       ecx
       mov       [rbp+30],ecx
       jmp       short M01_L13
M01_L12:
       lea       rcx,[rbp+20]
       mov       rdx,29B14557A00
       call      qword ptr [7FFE1908C660]
M01_L13:
       mov       edx,[rsi+8]
       lea       rcx,[rbp+20]
       call      qword ptr [7FFE1908EBF8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.UInt32, System.Private.CoreLib]](UInt32)
       mov       ecx,[rbp+30]
       cmp       ecx,[rbp+40]
       ja        short M01_L16
       mov       rdx,[rbp+38]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+40]
       sub       eax,ecx
       je        short M01_L14
       mov       word ptr [rdx],2E
       mov       ecx,[rbp+30]
       inc       ecx
       mov       [rbp+30],ecx
       jmp       short M01_L15
M01_L14:
       lea       rcx,[rbp+20]
       mov       rdx,29B14550658
       call      qword ptr [7FFE1908C660]
M01_L15:
       mov       edx,[rsi+0C]
       lea       rcx,[rbp+20]
       call      qword ptr [7FFE1908EBF8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.UInt32, System.Private.CoreLib]](UInt32)
       mov       ecx,[rbp+30]
       cmp       ecx,[rbp+40]
       jbe       short M01_L17
M01_L16:
       call      qword ptr [7FFE18BB7198]
       int       3
M01_L17:
       mov       rdx,[rbp+38]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp+40]
       sub       eax,ecx
       je        short M01_L18
       mov       word ptr [rdx],2E
       mov       ecx,[rbp+30]
       inc       ecx
       mov       [rbp+30],ecx
       jmp       short M01_L19
M01_L18:
       lea       rcx,[rbp+20]
       mov       rdx,29B14550658
       call      qword ptr [7FFE1908C660]
M01_L19:
       mov       edx,[rsi+10]
       lea       rcx,[rbp+20]
       call      qword ptr [7FFE1908EBF8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.UInt32, System.Private.CoreLib]](UInt32)
       lea       rcx,[rbp+20]
       call      qword ptr [7FFE18C64EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       rbx,rax
M01_L20:
       mov       rcx,25A95400270
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L00
; Total bytes of code 904
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.ProcessArchitecture()
       sub       rsp,28
       mov       dword ptr [rsp+20],1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFE1906EB80]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Runtime.InteropServices.Architecture, System.Private.CoreLib]](System.Runtime.InteropServices.Architecture ByRef)
       nop
       add       rsp,28
       ret
; Total bytes of code 38
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Runtime.InteropServices.Architecture, System.Private.CoreLib]](System.Runtime.InteropServices.Architecture ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.ProcessId()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,[7FFE1895B0BC]
       test      esi,esi
       je        short M00_L01
M00_L00:
       mov       rax,[rbx+90]
       mov       [rax+38],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      qword ptr [7FFE1905EC70]; System.Environment.GetProcessId()
       mov       esi,eax
       mov       [7FFE1895B0BC],esi
       jmp       short M00_L00
; Total bytes of code 52
```
```assembly
; System.Environment.GetProcessId()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0B0]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE6AC49030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE6AC49038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       eax,ebx
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 80
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.ProcessName()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       esi,[7FFE1896B0BC]
       test      esi,esi
       jne       short M00_L00
       call      qword ptr [7FFE19047168]; System.Environment.GetProcessId()
       mov       esi,eax
       mov       [7FFE1896B0BC],esi
M00_L00:
       mov       rcx,offset MT_System.Diagnostics.Process
       call      CORINFO_HELP_NEWFAST
       mov       rdi,rax
       mov       rcx,[rdi]
       test      dword ptr [rcx],100000
       je        short M00_L01
       mov       rcx,rdi
       call      00007FFE78671A40
M00_L01:
       xor       eax,eax
       mov       [rdi+28],rax
       mov       rax,25EA5DF0658
       mov       [rdi+20],rax
       mov       byte ptr [rdi+0E6],0
       mov       [rdi+0D0],esi
       mov       byte ptr [rdi+0E4],1
       xor       eax,eax
       mov       [rdi+0DC],eax
       mov       [rdi+0E0],eax
       cmp       qword ptr [rdi+0A0],0
       jne       near ptr M00_L12
       mov       esi,[rdi+0D0]
       mov       rbp,[rdi+20]
       test      rbp,rbp
       je        near ptr M00_L19
       mov       r14d,[rbp+8]
       test      r14d,r14d
       je        near ptr M00_L19
       mov       eax,2
       xor       ecx,ecx
       cmp       word ptr [rbp+0C],5C
       cmovne    eax,ecx
       cmp       r14d,eax
       jb        near ptr M00_L18
       mov       ecx,eax
       lea       r15,[rbp+rcx*2+0C]
       sub       r14d,eax
       mov       rax,25EA5DF0658
       cmp       r15,rax
       je        near ptr M00_L16
       cmp       r14d,1
       jne       short M00_L02
       cmp       word ptr [r15],2E
       je        near ptr M00_L16
M00_L02:
       call      qword ptr [7FFE1904FB88]
       test      rax,rax
       jne       near ptr M00_L13
       xor       edx,edx
       xor       r8d,r8d
M00_L03:
       cmp       r14d,r8d
       je        near ptr M00_L14
M00_L04:
       mov       rcx,rbp
       mov       edx,1
       call      qword ptr [7FFE1904FB58]
       xor       ecx,ecx
       cmp       [rax+8],ecx
       jle       short M00_L06
M00_L05:
       mov       rdx,[rax+rcx*8+10]
       cmp       [rdx+64],esi
       je        short M00_L07
       inc       ecx
       cmp       [rax+8],ecx
       jg        short M00_L05
M00_L06:
       xor       edx,edx
       jmp       near ptr M00_L11
M00_L07:
       mov       rdx,[rdx+10]
       jmp       near ptr M00_L11
M00_L08:
       mov       r8d,eax
       lea       rsi,[rsi+r8*2]
       sub       r14d,eax
       mov       r15d,r14d
       cmp       r15d,4
       jl        short M00_L09
       mov       r8d,r15d
       lea       r8,[rsi+r8*2-8]
       mov       rcx,20002000200000
       or        rcx,[r8]
       mov       r8,6500780065002E
       cmp       rcx,r8
       sete      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        short M00_L09
       lea       r15d,[r14-4]
       cmp       r15d,r14d
       ja        near ptr M00_L17
M00_L09:
       lea       rdx,[rbp+0C]
       mov       r8d,[rbp+8]
       cmp       r15d,r8d
       jne       short M00_L10
       mov       r8d,r8d
       add       r8,r8
       mov       rcx,rsi
       call      qword ptr [7FFE18A2FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       near ptr M00_L23
M00_L10:
       mov       [rsp+20],rsi
       mov       [rsp+28],r15d
       lea       rcx,[rsp+20]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rdx,rax
M00_L11:
       lea       rcx,[rdi+0A0]
       call      CORINFO_HELP_ASSIGN_REF
       cmp       qword ptr [rdi+0A0],0
       je        near ptr M00_L24
M00_L12:
       mov       rcx,[rdi+0A0]
       mov       [rsp+30],rcx
       mov       rcx,[rbx+90]
       lea       r8,[rsp+30]
       mov       rdx,7FFE19082700
       cmp       [rcx],ecx
       call      qword ptr [7FFE190474E0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M00_L13:
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       jmp       near ptr M00_L03
M00_L14:
       test      r8d,r8d
       je        short M00_L16
       cmp       r8d,8
       jl        near ptr M00_L20
       cmp       r8d,10
       jl        near ptr M00_L22
       jmp       near ptr M00_L21
M00_L15:
       test      eax,eax
       je        near ptr M00_L04
M00_L16:
       mov       ecx,esi
       call      qword ptr [7FFE190473A8]; Interop+Kernel32.GetProcessName(UInt32)
       mov       rbp,rax
       test      rbp,rbp
       je        near ptr M00_L06
       lea       rsi,[rbp+0C]
       mov       r14d,[rbp+8]
       mov       rcx,rsi
       mov       r8d,r14d
       mov       edx,5C
       call      qword ptr [7FFE18B94450]; System.SpanHelpers.LastIndexOfValueType[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       inc       eax
       cmp       eax,r14d
       jbe       near ptr M00_L08
M00_L17:
       call      qword ptr [7FFE18B97198]
       int       3
M00_L18:
       mov       ecx,21
       call      qword ptr [7FFE18C478D0]
       int       3
M00_L19:
       mov       ecx,0D2E
       mov       rdx,7FFE1907D1D0
       call      qword ptr [7FFE18C47798]
       mov       rdx,rax
       mov       rcx,rbp
       call      qword ptr [7FFE1904FB70]
       int       3
M00_L20:
       mov       rcx,r15
       call      qword ptr [7FFE190D4528]
       jmp       short M00_L15
M00_L21:
       mov       rcx,r15
       call      qword ptr [7FFE190D4408]
       jmp       near ptr M00_L15
M00_L22:
       mov       rcx,r15
       call      qword ptr [7FFE190D4420]
       jmp       near ptr M00_L15
M00_L23:
       mov       rdx,rbp
       jmp       near ptr M00_L11
M00_L24:
       mov       rcx,rdi
       mov       edx,8
       call      qword ptr [7FFE190471B0]; System.Diagnostics.Process.EnsureState(State)
       mov       rcx,[rdi+28]
       mov       rdx,[rcx+10]
       lea       rcx,[rdi+0A0]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L12
; Total bytes of code 812
```
```assembly
; System.Environment.GetProcessId()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0B0]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE6AC49030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE6AC49038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       eax,ebx
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 80
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M02_L06
       cmp       rcx,rdx
       je        short M02_L04
       cmp       r8,10
       jae       short M02_L01
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M02_L00:
       ret
M02_L01:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M02_L03
       movups    xmm0,[rcx]
       movups    xmm1,[rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M02_L05
M02_L02:
       add       rax,10
       cmp       r8,rax
       ja        short M02_L10
M02_L03:
       movups    xmm0,[rcx+r8]
       movups    xmm1,[rdx+r8]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M02_L05
M02_L04:
       mov       eax,1
       ret
M02_L05:
       xor       eax,eax
       ret
M02_L06:
       cmp       r8,4
       jb        short M02_L07
       add       r8,0FFFFFFFFFFFFFFFC
       mov       eax,[rcx]
       sub       eax,[rdx]
       mov       ecx,[rcx+r8]
       sub       ecx,[rdx+r8]
       or        eax,ecx
       sete      al
       movzx     eax,al
       jmp       short M02_L00
M02_L07:
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M02_L08
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M02_L08:
       test      r8b,1
       je        short M02_L09
       movzx     ecx,byte ptr [rcx+r10]
       movzx     edx,byte ptr [rdx+r10]
       sub       ecx,edx
       or        eax,ecx
M02_L09:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       near ptr M02_L00
M02_L10:
       movups    xmm0,[rcx+rax]
       movups    xmm1,[rdx+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M02_L05
       jmp       near ptr M02_L02
; Total bytes of code 237
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M03_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFE786B4D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFE18A25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L00:
       mov       rax,25EA5DF0008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       push      rbx
       mov       rbx,rcx
       mov       rdx,[r8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       pop       rbx
       ret
; Total bytes of code 24
```
```assembly
; Interop+Kernel32.GetProcessName(UInt32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0F8
       vzeroupper
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+18],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+20],ymm4
       vmovdqu   ymmword ptr [rbp+40],ymm4
       vmovdqu   ymmword ptr [rbp+60],ymm4
       vmovdqu   ymmword ptr [rbp+80],ymm4
       vmovdqu   ymmword ptr [rbp+0A0],ymm4
       vmovdqa   xmmword ptr [rbp+0C0],xmm4
       mov       rax,0DC1BA4CDD628
       mov       [rbp],rax
       mov       ebx,ecx
       lea       rcx,[rbp+68]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       [rbp+0A0],rax
       mov       rcx,rsp
       mov       [rbp+80],rcx
       mov       rcx,rbp
       mov       [rbp+90],rcx
       xor       ecx,ecx
       mov       [rbp+0C4],ecx
       mov       [rbp+28],rcx
       mov       byte ptr [rbp+60],0
       mov       rcx,25EA5E01480
       mov       rax,offset MT_Microsoft.Win32.SafeHandles.SafeProcessHandle
       mov       eax,[rax]
       and       eax,0C0000
       cmp       eax,40000
       sete      al
       movzx     eax,al
       test      eax,eax
       jne       near ptr M05_L20
       call      qword ptr [7FFE18A27BD0]; System.RuntimeType.CreateInstanceOfT()
       mov       rsi,rax
M05_L00:
       xor       ecx,ecx
       mov       [rbp+0B8],rcx
       mov       [rbp+20],rsi
       mov       [rbp+10],rsi
       xor       ecx,ecx
       mov       rdx,7FFEA0AD5DA0
       call      rdx
       mov       r8d,ebx
       mov       ecx,1000
       xor       edx,edx
       mov       rax,7FFE19080C88
       mov       [rbp+78],rax
       lea       rax,[M05_L01]
       mov       [rbp+88],rax
       mov       rax,[rbp+0A0]
       lea       r10,[rbp+68]
       mov       [rax+8],r10
       mov       rax,[rbp+0A0]
       mov       byte ptr [rax+4],0
       mov       rax,7FFEA0ADB3E0
       call      rax
M05_L01:
       mov       rcx,[rbp+0A0]
       mov       byte ptr [rcx+4],1
       cmp       dword ptr [7FFE78973B10],0
       je        short M05_L02
       call      qword ptr [7FFE78962648]; CORINFO_HELP_STOP_FOR_GC
M05_L02:
       mov       rcx,[rbp+0A0]
       mov       rdx,[rbp+70]
       mov       [rcx+8],rdx
       mov       rbx,rax
       mov       rax,7FFEA0AD5CE0
       call      rax
       mov       [rbp+0C0],eax
       mov       dword ptr [rbp+0C4],1
       mov       byte ptr [rbp+60],1
       mov       rsi,[rbp+20]
       mov       [rsi+8],rbx
       mov       [rbp+28],rsi
       call      M05_L50
       nop
       mov       ecx,[rbp+0C0]
       call      00007FFE786B1B60
       mov       rax,[rbp+28]
       mov       [rbp+40],rax
       mov       rax,[rbp+28]
       mov       rax,[rax+8]
       test      rax,rax
       je        near ptr M05_L17
       cmp       rax,0FFFFFFFFFFFFFFFF
       je        near ptr M05_L17
       test      [rsp],esp
       sub       rsp,210
       lea       rax,[rsp+20]
       mov       [rbp+18],rax
       mov       dword ptr [rbp+64],105
       xor       eax,eax
       mov       [rbp+38],rax
M05_L03:
       mov       eax,[rbp+64]
       mov       [rbp+0D0],eax
       mov       rax,[rbp+18]
       mov       [rbp+0C8],rax
       mov       rbx,[rbp+18]
       xor       eax,eax
       mov       [rbp+0B4],eax
       mov       [rbp+8],rax
       mov       byte ptr [rbp+5C],0
       mov       rax,[rbp+40]
       mov       [rbp+8],rax
       mov       ecx,[rax+10]
       test      cl,1
       jne       near ptr M05_L08
M05_L04:
       lea       rdx,[rax+10]
       lea       r8d,[rcx+4]
       mov       eax,ecx
       lock cmpxchg [rdx],r8d
       cmp       eax,ecx
       jne       near ptr M05_L07
       mov       byte ptr [rbp+5C],1
       mov       rcx,[rbp+8]
       mov       rsi,[rcx+8]
       xor       ecx,ecx
       mov       rdx,7FFEA0AD5DA0
       call      rdx
       lea       r9,[rbp+0D0]
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       mov       rax,7FFE19081248
       mov       [rbp+78],rax
       lea       rax,[M05_L05]
       mov       [rbp+88],rax
       mov       rax,[rbp+0A0]
       lea       r10,[rbp+68]
       mov       [rax+8],r10
       mov       rax,[rbp+0A0]
       mov       byte ptr [rax+4],0
       mov       rax,7FFEA0ADCE70
       call      rax
M05_L05:
       mov       rcx,[rbp+0A0]
       mov       byte ptr [rcx+4],1
       cmp       dword ptr [7FFE78973B10],0
       je        short M05_L06
       call      qword ptr [7FFE78962648]; CORINFO_HELP_STOP_FOR_GC
M05_L06:
       mov       rcx,[rbp+0A0]
       mov       rdx,[rbp+70]
       mov       [rcx+8],rdx
       mov       ebx,eax
       mov       rax,7FFEA0AD5CE0
       call      rax
       mov       [rbp+0B0],eax
       test      ebx,ebx
       setne     cl
       movzx     ecx,cl
       mov       [rbp+0B4],ecx
       jmp       short M05_L09
M05_L07:
       mov       rax,[rbp+40]
       mov       ecx,[rax+10]
       test      cl,1
       mov       rax,[rbp+40]
       je        near ptr M05_L04
M05_L08:
       mov       rcx,rax
       call      qword ptr [7FFE1904F810]
       int       3
M05_L09:
       call      M05_L23
       nop
       mov       ecx,[rbp+0B0]
       call      00007FFE786B1B60
       cmp       byte ptr [rbp+0B4],0
       je        short M05_L11
       mov       ecx,[rbp+0D0]
       cmp       ecx,[rbp+64]
       ja        short M05_L10
       mov       rax,[rbp+18]
       mov       [rbp+48],rax
       mov       [rbp+50],ecx
       lea       rcx,[rbp+48]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       [rbp+30],rax
       jmp       short M05_L12
M05_L10:
       call      qword ptr [7FFE18B97198]
       int       3
M05_L11:
       call      00007FFE786B1B40
       cmp       eax,7A
       je        short M05_L13
       xor       ecx,ecx
       mov       [rbp+30],rcx
M05_L12:
       xor       ecx,ecx
       mov       [rbp+0C8],rcx
       jmp       short M05_L16
M05_L13:
       call      M05_L37
       nop
       mov       rbx,[rbp+38]
       mov       rcx,21E11000C88
       mov       rcx,[rcx]
       mov       edx,[rbp+64]
       add       edx,edx
       call      qword ptr [7FFE18CDFB48]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rbp+38],rax
       test      rax,rax
       jne       short M05_L14
       xor       ecx,ecx
       xor       edx,edx
       jmp       short M05_L15
M05_L14:
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
M05_L15:
       mov       [rbp+18],rcx
       mov       [rbp+64],edx
       test      rbx,rbx
       je        near ptr M05_L03
       mov       rcx,21E11000C88
       mov       rcx,[rcx]
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [7FFE18CDFB50]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       jmp       near ptr M05_L03
M05_L16:
       cmp       qword ptr [rbp+38],0
       je        short M05_L19
       jmp       short M05_L18
M05_L17:
       xor       ecx,ecx
       mov       [rbp+30],rcx
       jmp       short M05_L19
M05_L18:
       mov       rcx,21E11000C88
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFE18CDFB50]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       nop
M05_L19:
       call      M05_L39
       jmp       short M05_L21
M05_L20:
       xor       edx,edx
       mov       [rbp+0B8],rdx
       lea       rdx,[rbp+0B8]
       call      qword ptr [7FFE1904FD08]
       mov       rsi,[rbp+0B8]
       jmp       near ptr M05_L00
M05_L21:
       mov       rax,[rbp+30]
       mov       r8,0DC1BA4CDD628
       cmp       [rbp],r8
       je        short M05_L22
       call      CORINFO_HELP_FAIL_FAST
M05_L22:
       nop
       lea       rsp,[rbp+0D8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L23:
       sub       rsp,28
       vzeroupper
       cmp       byte ptr [rbp+5C],0
       je        near ptr M05_L36
       mov       rbx,[rbp+8]
       mov       rcx,[rbp+8]
       cmp       [rcx],cl
       mov       esi,[rbx+10]
       test      esi,0FFFFFFFC
       je        short M05_L32
M05_L24:
       mov       ecx,esi
       and       ecx,0FFFFFFFD
       cmp       ecx,4
       jne       short M05_L29
       jmp       short M05_L26
M05_L25:
       mov       esi,[rbx+10]
       test      esi,0FFFFFFFC
       jne       short M05_L24
       jmp       short M05_L32
M05_L26:
       cmp       byte ptr [rbx+14],0
       je        short M05_L29
       mov       rcx,offset MT_Microsoft.Win32.SafeHandles.SafeProcessHandle
       cmp       [rbx],rcx
       jne       short M05_L27
       mov       rcx,rbx
       call      qword ptr [7FFE18B203A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       jmp       short M05_L28
M05_L27:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
M05_L28:
       test      eax,eax
       sete      cl
       movzx     ecx,cl
       jmp       short M05_L30
M05_L29:
       xor       ecx,ecx
M05_L30:
       lea       edx,[rsi-4]
       mov       eax,esi
       and       eax,0FFFFFFFC
       cmp       eax,4
       jne       short M05_L31
       or        edx,1
M05_L31:
       lea       r8,[rbx+10]
       mov       eax,esi
       lock cmpxchg [r8],edx
       cmp       eax,esi
       jne       short M05_L25
       jmp       short M05_L33
M05_L32:
       mov       rcx,rbx
       call      qword ptr [7FFE1904F810]
       int       3
M05_L33:
       test      ecx,ecx
       je        short M05_L36
       call      00007FFE786B1B40
       mov       esi,eax
       mov       rcx,offset MT_Microsoft.Win32.SafeHandles.SafeProcessHandle
       cmp       [rbx],rcx
       jne       short M05_L34
       mov       rcx,[rbx+8]
       call      qword ptr [7FFE19047348]; Interop+Kernel32.CloseHandle(IntPtr)
       jmp       short M05_L35
M05_L34:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
M05_L35:
       mov       ecx,esi
       call      00007FFE786B1B60
M05_L36:
       nop
       add       rsp,28
       ret
M05_L37:
       sub       rsp,28
       vzeroupper
       xor       ecx,ecx
       mov       [rbp+0C8],rcx
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp+38],0
       je        short M05_L38
       mov       rcx,21E11000C88
       mov       rcx,[rcx]
       mov       rdx,[rbp+38]
       xor       r8d,r8d
       call      qword ptr [7FFE18CDFB50]; Precode of System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M05_L38:
       nop
       add       rsp,28
       ret
M05_L39:
       sub       rsp,28
       vzeroupper
       cmp       qword ptr [rbp+40],0
       je        near ptr M05_L49
       mov       rcx,[rbp+40]
       mov       ebx,[rcx+10]
       test      bl,2
       jne       near ptr M05_L48
M05_L40:
       test      ebx,0FFFFFFFC
       jne       short M05_L42
       jmp       short M05_L46
M05_L41:
       mov       ebx,[rcx+10]
       test      bl,2
       mov       rcx,[rbp+40]
       jne       near ptr M05_L48
       jmp       short M05_L40
M05_L42:
       mov       eax,ebx
       and       eax,0FFFFFFFD
       cmp       eax,4
       jne       short M05_L43
       cmp       byte ptr [rcx+14],0
       je        short M05_L43
       call      qword ptr [7FFE18B203A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       sete      cl
       movzx     ecx,cl
       mov       eax,ecx
       mov       rcx,[rbp+40]
       jmp       short M05_L44
M05_L43:
       xor       eax,eax
M05_L44:
       mov       [rbp+0AC],eax
       lea       edx,[rbx-4]
       mov       r8d,ebx
       and       r8d,0FFFFFFFC
       cmp       r8d,4
       jne       short M05_L45
       or        edx,1
M05_L45:
       lea       r8,[rcx+10]
       or        edx,2
       mov       eax,ebx
       lock cmpxchg [r8],edx
       cmp       eax,ebx
       jne       short M05_L41
       jmp       short M05_L47
M05_L46:
       call      qword ptr [7FFE1904F810]
       int       3
M05_L47:
       cmp       dword ptr [rbp+0AC],0
       je        short M05_L48
       call      00007FFE786B1B40
       mov       ebx,eax
       mov       rcx,[rbp+40]
       mov       rcx,[rcx+8]
       call      qword ptr [7FFE19047348]; Interop+Kernel32.CloseHandle(IntPtr)
       mov       ecx,ebx
       call      00007FFE786B1B60
       mov       rcx,[rbp+40]
M05_L48:
       mov       rax,[rcx]
       test      dword ptr [rax],100000
       je        short M05_L49
       call      00007FFE78671A40
M05_L49:
       nop
       add       rsp,28
       ret
M05_L50:
       sub       rsp,28
       vzeroupper
       cmp       dword ptr [rbp+0C4],0
       je        near ptr M05_L62
       cmp       byte ptr [rbp+60],0
       jne       near ptr M05_L62
       mov       rbx,[rbp+10]
       mov       rsi,[rbx]
       mov       rcx,offset MT_Microsoft.Win32.SafeHandles.SafeProcessHandle
       cmp       rsi,rcx
       jne       near ptr M05_L60
       mov       rdi,rbx
       mov       r14d,[rbx+10]
       test      r14b,2
       jne       near ptr M05_L59
M05_L51:
       mov       r15d,r14d
       and       r15d,0FFFFFFFC
       jne       short M05_L53
       jmp       short M05_L57
M05_L52:
       mov       r14d,[rbx+10]
       test      r14b,2
       jne       short M05_L59
       jmp       short M05_L51
M05_L53:
       mov       ecx,r14d
       and       ecx,0FFFFFFFD
       cmp       ecx,4
       jne       short M05_L54
       cmp       byte ptr [rbx+14],0
       je        short M05_L54
       mov       rcx,rbx
       call      qword ptr [7FFE18B203A8]; Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid.get_IsInvalid()
       test      eax,eax
       sete      cl
       movzx     ecx,cl
       jmp       short M05_L55
M05_L54:
       xor       ecx,ecx
M05_L55:
       lea       eax,[r14-4]
       cmp       r15d,4
       jne       short M05_L56
       or        eax,1
M05_L56:
       lea       rdx,[rbx+10]
       mov       r8d,eax
       or        r8d,2
       mov       eax,r14d
       lock cmpxchg [rdx],r8d
       cmp       eax,r14d
       jne       short M05_L52
       jmp       short M05_L58
M05_L57:
       mov       rcx,rdi
       call      qword ptr [7FFE1904F810]
       int       3
M05_L58:
       test      ecx,ecx
       je        short M05_L59
       call      00007FFE786B1B40
       mov       edi,eax
       mov       rcx,[rbx+8]
       call      qword ptr [7FFE19047348]; Interop+Kernel32.CloseHandle(IntPtr)
       mov       ecx,edi
       call      00007FFE786B1B60
M05_L59:
       test      dword ptr [rsi],100000
       je        short M05_L62
       jmp       short M05_L61
M05_L60:
       mov       rcx,rbx
       mov       edx,1
       mov       rax,[rsi+40]
       call      qword ptr [rax+30]
       jmp       short M05_L59
M05_L61:
       mov       rcx,rbx
       call      00007FFE78671A40
M05_L62:
       nop
       add       rsp,28
       ret
; Total bytes of code 1868
```
```assembly
; System.SpanHelpers.LastIndexOfValueType[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       cmp       r8d,8
       jl        short M06_L02
       cmp       r8d,10
       jl        near ptr M06_L19
       vmovd     xmm0,edx
       vpbroadcastw ymm0,xmm0
       add       r8d,0FFFFFFF0
       test      r8d,r8d
       jle       near ptr M06_L17
M06_L00:
       mov       edx,r8d
       vmovups   ymm1,[rcx+rdx*2]
       vpcmpeqw  ymm1,ymm0,ymm1
       vptest    ymm1,ymm1
       je        near ptr M06_L16
       vpshufb   ymm0,ymm1,[7FFE18AC3FA0]
       vpermq    ymm0,ymm0,0D8
       vpmovmskb ecx,xmm0
       xor       edx,edx
       lzcnt     edx,ecx
       neg       edx
       lea       eax,[rdx+r8+1F]
M06_L01:
       vzeroupper
       ret
M06_L02:
       movsxd    rax,r8d
       dec       rax
       cmp       r8d,8
       jl        near ptr M06_L04
M06_L03:
       add       r8d,0FFFFFFF8
       movsx     r10,word ptr [rcx+rax*2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L15
       movsx     r10,word ptr [rcx+rax*2-2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L14
       movsx     r10,word ptr [rcx+rax*2-4]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L13
       movsx     r10,word ptr [rcx+rax*2-6]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L12
       movsx     r10,word ptr [rcx+rax*2-8]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L11
       movsx     r10,word ptr [rcx+rax*2-0A]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L10
       movsx     r10,word ptr [rcx+rax*2-0C]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L09
       movsx     r10,word ptr [rcx+rax*2-0E]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L08
       add       rax,0FFFFFFFFFFFFFFF8
       cmp       r8d,8
       jge       near ptr M06_L03
M06_L04:
       cmp       r8d,4
       jl        short M06_L06
       add       r8d,0FFFFFFFC
       movsx     r10,word ptr [rcx+rax*2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        near ptr M06_L15
       movsx     r10,word ptr [rcx+rax*2-2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M06_L14
       movsx     r10,word ptr [rcx+rax*2-4]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M06_L13
       movsx     r10,word ptr [rcx+rax*2-6]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M06_L12
       add       rax,0FFFFFFFFFFFFFFFC
       test      r8d,r8d
       jle       short M06_L07
M06_L05:
       dec       r8d
       movsx     r10,word ptr [rcx+rax*2]
       movsx     r9,dx
       cmp       r10d,r9d
       je        short M06_L15
       dec       rax
M06_L06:
       test      r8d,r8d
       jg        short M06_L05
M06_L07:
       mov       eax,0FFFFFFFF
       vzeroupper
       ret
M06_L08:
       add       eax,0FFFFFFF9
       jmp       near ptr M06_L01
M06_L09:
       add       eax,0FFFFFFFA
       jmp       near ptr M06_L01
M06_L10:
       add       eax,0FFFFFFFB
       jmp       near ptr M06_L01
M06_L11:
       add       eax,0FFFFFFFC
       jmp       near ptr M06_L01
M06_L12:
       add       eax,0FFFFFFFD
       jmp       near ptr M06_L01
M06_L13:
       add       eax,0FFFFFFFE
       jmp       near ptr M06_L01
M06_L14:
       dec       eax
       jmp       near ptr M06_L01
M06_L15:
       jmp       near ptr M06_L01
M06_L16:
       add       r8d,0FFFFFFF0
       test      r8d,r8d
       jg        near ptr M06_L00
M06_L17:
       vmovups   ymm1,[rcx]
       vpcmpeqw  ymm2,ymm0,ymm1
       vptest    ymm2,ymm2
       je        short M06_L18
       vpcmpeqw  ymm0,ymm0,ymm1
       vpshufb   ymm0,ymm0,[7FFE18AC3FA0]
       vpermq    ymm0,ymm0,0D8
       vpmovmskb eax,xmm0
       xor       edx,edx
       lzcnt     edx,eax
       mov       eax,edx
       neg       eax
       add       eax,1F
       jmp       near ptr M06_L01
M06_L18:
       mov       eax,0FFFFFFFF
       jmp       near ptr M06_L01
M06_L19:
       movsx     rdx,dx
       vzeroupper
       jmp       qword ptr [7FFE18B94468]; System.SpanHelpers.<LastIndexOfValueType>g__SimdImpl|93_0[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
; Total bytes of code 550
```
```assembly
; System.Diagnostics.Process.EnsureState(State)
M07_L00:
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       ebx,edx
       test      bl,20
       jne       short M07_L06
M07_L01:
       test      bl,1
       je        short M07_L02
       cmp       byte ptr [rsi+0E4],0
       je        short M07_L07
M07_L02:
       test      bl,2
       jne       near ptr M07_L09
M07_L03:
       test      bl,8
       jne       near ptr M07_L10
M07_L04:
       test      bl,10
       jne       near ptr M07_L12
M07_L05:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L06:
       mov       rcx,rsi
       call      qword ptr [7FFE190D4540]
       test      eax,eax
       jne       short M07_L01
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1904F9A8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18DA6208]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L07:
       cmp       byte ptr [rsi+0E5],0
       je        short M07_L08
       mov       rcx,[rsi+18]
       call      qword ptr [7FFE1904F9C0]
       mov       [rsi+0D0],eax
       mov       byte ptr [rsi+0E4],1
       jmp       short M07_L02
M07_L08:
       mov       rcx,rsi
       mov       edx,20
       call      qword ptr [7FFE190471B0]
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1904F9D8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18DA6208]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L09:
       cmp       byte ptr [rsi+0E6],0
       je        near ptr M07_L03
       mov       rcx,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1904F9F0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18C477B0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L10:
       cmp       qword ptr [rsi+28],0
       jne       near ptr M07_L04
       mov       ecx,ebx
       not       ecx
       and       ecx,5
       je        short M07_L11
       mov       rcx,rsi
       mov       edx,5
       call      qword ptr [7FFE190471B0]
M07_L11:
       mov       ecx,[rsi+0D0]
       mov       rdx,[rsi+20]
       call      qword ptr [7FFE1904FA08]
       lea       rcx,[rsi+28]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       cmp       qword ptr [rsi+28],0
       jne       near ptr M07_L04
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1904FA20]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18DA6208]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE1904FA38]
       test      eax,eax
       jne       short M07_L13
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1904FA50]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18DA6208]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L13:
       cmp       byte ptr [rsi+0E5],0
       jne       near ptr M07_L05
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1904FA68]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18DA6208]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 507
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.ProcessPath()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rax,135AC800BA0
       mov       rsi,[rax]
       test      rsi,rsi
       je        short M00_L01
M00_L00:
       xor       ecx,ecx
       cmp       dword ptr [rsi+8],0
       cmove     rsi,rcx
       mov       rcx,17641640008
       test      rsi,rsi
       cmove     rsi,rcx
       mov       [rsp+20],rsi
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       call      qword ptr [7FFE1905E298]; System.Environment.GetProcessPath()
       mov       rdx,rax
       mov       rcx,135AC800BA0
       mov       r8,17641640008
       test      rdx,rdx
       cmove     rdx,r8
       xor       r8d,r8d
       call      00007FFE786557D0
       mov       rcx,135AC800BA0
       mov       rsi,[rcx]
       jmp       short M00_L00
; Total bytes of code 159
```
```assembly
; System.Environment.GetProcessPath()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C8
       lea       rbp,[rsp+20]
       xorps     xmm4,xmm4
       movaps    [rbp+80],xmm4
       movaps    [rbp+90],xmm4
       xor       eax,eax
       mov       [rbp+0A0],rax
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       [rbp+20],rax
       test      [rsp],esp
       sub       rsp,210
       lea       rcx,[rsp+20]
       mov       [rbp+98],rcx
       mov       dword ptr [rbp+0A0],104
       xor       ecx,ecx
       mov       [rbp+90],ecx
M01_L00:
       mov       rbx,[rbp+98]
       mov       esi,[rbp+0A0]
       mov       [rbp+80],rbx
       xor       ecx,ecx
       call      qword ptr [7FFE6AC765D0]
       mov       r8d,esi
       mov       [rbp+1C],r8d
       mov       rdx,rbx
       mov       [rbp+14],rdx
       xor       ecx,ecx
       mov       [rbp+0C],rcx
       lea       rcx,[rbp+28]
       call      qword ptr [7FFE6AC49030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8d,[rbp+1C]
       mov       rdx,[rbp+14]
       mov       rcx,[rbp+0C]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rcx,[rbp+28]
       call      qword ptr [7FFE6AC49038]; CORINFO_HELP_JIT_PINVOKE_END
       call      qword ptr [7FFE6AC765A0]
       mov       ecx,eax
       xor       eax,eax
       mov       [rbp+80],rax
       call      qword ptr [7FFE6AC645E8]
       mov       edx,ebx
       mov       ecx,[rbp+0A0]
       movsxd    rax,ecx
       cmp       rdx,rax
       jl        short M01_L01
       lea       edx,[rcx+rcx]
       cmp       edx,ecx
       jbe       near ptr M01_L00
       sub       edx,[rbp+90]
       lea       rcx,[rbp+88]
       call      qword ptr [7FFE6AC63EA8]; Precode of System.Text.ValueStringBuilder.Grow(Int32)
       jmp       near ptr M01_L00
M01_L01:
       test      ebx,ebx
       je        short M01_L03
       mov       [rbp+90],ebx
       lea       rcx,[rbp+88]
       call      qword ptr [7FFE6AC63E60]; Precode of System.Text.ValueStringBuilder.ToString()
       lea       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       cmp       [rbp+20],r8
       je        short M01_L02
       call      qword ptr [7FFE6AC48FE0]; CORINFO_HELP_FAIL_FAST
M01_L02:
       nop
       lea       rsp,[rbp+0A8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L03:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFE6AC67C00]
       mov       rcx,rax
       call      qword ptr [7FFE6AC48FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 358
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.ReferencedAssemblies()
       push      rsi
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,297B3800288
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L01
M00_L00:
       mov       [rsp+20],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+20]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Collections.ObjectModel.ReadOnlyCollection<System.String>>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,7FFE1908AC88
       mov       r9,7FFE1898D0B0
       call      qword ptr [7FFE18A46E98]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rcx,297B3800288
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rsi
       jmp       short M00_L00
; Total bytes of code 145
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       lea       rcx,[rbx+8]
       mov       rdx,rbx
       call      qword ptr [7FFE6AC48FE8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rdi
       mov       [rbx+20],rsi
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 37
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.StackTrace()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       call      qword ptr [7FFE19056FD0]; System.Environment.get_StackTrace()
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```
```assembly
; System.Environment.get_StackTrace()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rcx,offset MT_System.Diagnostics.StackTrace
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       mov       edx,1
       call      qword ptr [7FFE19057000]; System.Diagnostics.StackTrace..ctor(Boolean)
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       dword ptr [rsi+20],7FFFFFFF
       mov       rcx,offset MT_System.Char[]
       mov       edx,100
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[rsi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       mov       r8,rsi
       xor       edx,edx
       call      qword ptr [7FFE1905D3E0]; System.Diagnostics.StackTrace.ToString(TraceFormat, System.Text.StringBuilder)
       mov       rcx,rsi
       call      qword ptr [7FFE18C22200]; System.Text.StringBuilder.ToString()
       nop
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 126
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.AppBenchmark.WorkingSet()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       call      qword ptr [7FFE19036EE0]; System.Environment.get_WorkingSet()
       mov       rcx,[rbx+90]
       mov       [rcx+18],rax
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 31
```
```assembly
; System.Environment.get_WorkingSet()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       vzeroupper
       lea       rbp,[rsp+0E0]
       lea       rcx,[rbp-0B8]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rbx,rax
       mov       rax,rsp
       mov       [rbp-0A0],rax
       mov       rax,rbp
       mov       [rbp-90],rax
       vxorps    ymm1,ymm1,ymm1
       vmovdqu   ymmword ptr [rbp-80],ymm1
       vmovdqu   ymmword ptr [rbp-60],ymm1
       vmovdqu   xmmword ptr [rbp-48],xmm1
       mov       dword ptr [rbp-80],48
       mov       rax,7FFE18B099C8
       mov       [rbp-0A8],rax
       lea       rax,[M01_L00]
       mov       [rbp-98],rax
       lea       rax,[rbp-0B8]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7FFEA0AE4E80
       call      rax
M01_L00:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FFE78973B10],0
       je        short M01_L01
       call      qword ptr [7FFE78962648]; CORINFO_HELP_STOP_FOR_GC
M01_L01:
       mov       rdx,[rbp-0B0]
       mov       [rbx+8],rdx
       mov       rcx,rax
       mov       r8d,[rbp-80]
       lea       rdx,[rbp-80]
       mov       rax,7FFE18B0B4B0
       mov       [rbp-0A8],rax
       lea       rax,[M01_L02]
       mov       [rbp-98],rax
       lea       rax,[rbp-0B8]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7FFEA0AFD1E0
       call      rax
M01_L02:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FFE78973B10],0
       je        short M01_L03
       call      qword ptr [7FFE78962648]; CORINFO_HELP_STOP_FOR_GC
M01_L03:
       mov       rcx,[rbp-0B0]
       mov       [rbx+8],rcx
       xor       ecx,ecx
       test      eax,eax
       mov       rax,rcx
       cmovne    rax,[rbp-70]
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 310
```

