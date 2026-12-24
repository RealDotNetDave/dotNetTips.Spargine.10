## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark.MeasureActionPrintFalse()
       push      rsi
       push      rbx
       sub       rsp,38
       vzeroupper
       mov       rbx,[rcx+1A8]
       mov       rcx,1E138400228
       mov       rsi,[rcx]
       test      rsi,rsi
       mov       [rsp+20],rsi
       je        near ptr M00_L04
M00_L00:
       cmp       [rbx],bl
       lea       rcx,[rsp+30]
       mov       rax,7FFD85715D00
       call      rax
       mov       rbx,[rsp+30]
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L05
M00_L01:
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark+<>c.<MeasureActionPrintFalse>b__1_0()
       mov       rsi,[rsp+20]
       cmp       [rsi+18],rcx
       jne       near ptr M00_L06
M00_L02:
       lea       rcx,[rsp+28]
       mov       rax,7FFD85715D00
       call      rax
       mov       rax,[rsp+28]
       sub       rax,rbx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rax
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       rax,7FFFFFFFFFFFFFFF
       vcvttsd2si rcx,xmm1
       vucomisd  xmm0,qword ptr [7FFC89753740]
       cmovb     rax,rcx
       mov       rbx,rax
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M00_L07
M00_L03:
       mov       rax,rbx
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L04:
       mov       rcx,offset MT_System.Action
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1E138400220
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark+<>c.<MeasureActionPrintFalse>b__1_0()
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E138400228
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rsi
       jmp       near ptr M00_L00
M00_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L01
M00_L06:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       jmp       near ptr M00_L02
M00_L07:
       call      CORINFO_HELP_POLL_GC
       jmp       short M00_L03
; Total bytes of code 304
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark+<>c.<MeasureActionPrintFalse>b__1_0()
       ret
; Total bytes of code 1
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
       call      qword ptr [7FFC89D84FD8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark.MeasureActionPrintTrue()
       push      rsi
       push      rbx
       sub       rsp,38
       vzeroupper
       mov       rbx,[rcx+1A8]
       mov       rcx,1A59C000258
       mov       rsi,[rcx]
       test      rsi,rsi
       mov       [rsp+20],rsi
       je        near ptr M00_L04
M00_L00:
       cmp       [rbx],bl
       lea       rcx,[rsp+30]
       mov       rax,7FFD85715D00
       call      rax
       mov       rbx,[rsp+30]
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L05
M00_L01:
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark+<>c.<MeasureActionPrintTrue>b__2_0()
       mov       rsi,[rsp+20]
       cmp       [rsi+18],rcx
       jne       near ptr M00_L06
M00_L02:
       lea       rcx,[rsp+28]
       mov       rax,7FFD85715D00
       call      rax
       mov       rax,[rsp+28]
       sub       rax,rbx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rax
       vcmpordsd xmm1,xmm0,xmm0
       vandpd    xmm1,xmm1,xmm0
       mov       rax,7FFFFFFFFFFFFFFF
       vcvttsd2si rcx,xmm1
       vucomisd  xmm0,qword ptr [7FFC89DF12F0]
       cmovb     rax,rcx
       mov       rbx,rax
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M00_L07
M00_L03:
       mov       rax,rbx
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L04:
       mov       rcx,offset MT_System.Action
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1A59C000248
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark+<>c.<MeasureActionPrintTrue>b__2_0()
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1A59C000258
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rsi
       jmp       near ptr M00_L00
M00_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L01
M00_L06:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       jmp       near ptr M00_L02
M00_L07:
       call      CORINFO_HELP_POLL_GC
       jmp       short M00_L03
; Total bytes of code 304
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.UnitTesterBenchmark+<>c.<MeasureActionPrintTrue>b__2_0()
       ret
; Total bytes of code 1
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
       call      qword ptr [7FFC89D85BA8]
       int       3
; Total bytes of code 44
```

