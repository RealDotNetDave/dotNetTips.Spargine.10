## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,1C1FC001F78
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D2C7FD8]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,1C1FC001F70
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC66BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1C1FC001F78
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L07
       test      rbx,rbx
       je        near ptr M01_L08
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L06
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D2CC0C0]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FF90CE8C6F0]
       int       3
M01_L08:
       mov       ecx,10
       call      qword ptr [7FF90CE8C6F0]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D36E040]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBB0BA8
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBB0BB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D2CC0C0]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBB0BB8
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0BC8
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0BC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0BD0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0BD0
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D22F468]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,1F93B401F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D2B7678]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,1F93B401F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC56BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1F93B401F60
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L06
       test      rbx,rbx
       je        near ptr M01_L07
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D2B7750]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D357030]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBA0A98
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBA0AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D2B7750]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBA0AA8
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AB8
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AC0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AC0
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D356928]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,16FB4401F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D2B7660]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,16FB4401F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC56BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16FB4401F60
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L06
       test      rbx,rbx
       je        near ptr M01_L07
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D2B7738]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D356FB8]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBA0A90
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBA0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D2B7738]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBA0AA0
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AB0
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AB8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBA0AB8
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D3568C8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,16E9F001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D2C7678]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,16E9F001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC66BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16E9F001F60
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L06
       test      rbx,rbx
       je        near ptr M01_L07
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D2C7750]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D367030]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBB0A90
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBB0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D2C7750]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBB0AA0
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0AB0
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0AB8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0AB8
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D366928]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,16EBA401F38
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D23F9D8]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,16EBA401F30
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC76BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16EBA401F38
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L07
       test      rbx,rbx
       je        near ptr M01_L06
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,10
       call      qword ptr [7FF90CE97E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D23FAB0]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D2CC4B0]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBC0A18
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBC0A20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D23FAB0]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBC0A28
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBC0A38
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBC0A30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBC0A40
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBC0A40
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D3673A8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,25AE4C01F38
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D22F9C0]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,25AE4C01F30
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC66BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,25AE4C01F38
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L07
       test      rbx,rbx
       je        near ptr M01_L06
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,10
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D22FA98]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D2BC498]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBB0A18
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBB0A20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D22FA98]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBB0A28
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0A38
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0A30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0A40
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBB0A40
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D357300]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,23256001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D2A76A8]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,23256001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC46BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,23256001F60
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L07
       test      rbx,rbx
       je        near ptr M01_L06
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,10
       call      qword ptr [7FF90CE67E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D2A7780]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D344138]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CB90AF0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CB90AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D2A7780]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CB90B00
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CB90B10
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CB90B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CB90B18
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CB90B18
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D346970]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,13445801F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF90D2D7258]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,13445801F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FF90CC86BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,13445801F60
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       vmovaps   [rsp+60],xmm6
       vmovaps   [rsp+50],xmm7
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       rbx,rdx
       test      rcx,rcx
       je        near ptr M01_L07
       test      rbx,rbx
       je        near ptr M01_L06
       mov       rdx,offset MT_System.Byte[]
       cmp       [rcx],rdx
       jne       near ptr M01_L12
       mov       edx,[rcx+8]
       mov       rax,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       [rbp-60],rax
       mov       dword ptr [rbp-58],0FFFFFFFF
       mov       [rbp-54],edx
       mov       [rbp-50],rcx
       mov       edx,[rbp-58]
       inc       edx
       cmp       edx,[rbp-54]
       jae       near ptr M01_L08
       mov       [rbp-58],edx
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rdx
       jne       short M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L01:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       near ptr M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       mov       eax,edx
       movzx     edx,byte ptr [rcx+rax+10]
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jb        short M01_L01
M01_L02:
       mov       ecx,[rbp-54]
       mov       [rbp-58],ecx
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
M01_L03:
       vmovaps   xmm6,[rsp+60]
       vmovaps   xmm7,[rsp+50]
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L04:
       mov       [rbp-58],eax
       mov       edx,[rbp-58]
       cmp       edx,[rbp-54]
       jae       short M01_L10
       mov       rcx,[rbp-50]
       cmp       edx,[rcx+8]
       jae       near ptr M01_L17
       movzx     edx,byte ptr [rcx+rdx+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       cmp       [rbx+18],rcx
       jne       short M01_L11
M01_L05:
       movsxd    r14,edx
       add       rsi,r14
       jo        near ptr M01_L18
       inc       rdi
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       jmp       short M01_L04
M01_L06:
       mov       ecx,10
       call      qword ptr [7FF90CEA7E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FF90CEA7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FF90D2D7330]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FF90D2DFB70]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FF90CBD0AF0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FF90CBD0AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FF90D2D7330]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FF90CBD0B00
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    rsi,eax
       mov       edi,1
       jmp       short M01_L16
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBD0B10
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       movsxd    r14,eax
       add       rsi,r14
       jo        short M01_L14
       inc       rdi
M01_L16:
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBD0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,rsi
       vxorps    xmm7,xmm7,xmm7
       vcvtsi2sd xmm7,xmm7,rdi
       vdivsd    xmm0,xmm6,xmm7
       vmovsd    qword ptr [rbp-48],xmm0
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBD0B18
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-48]
       jmp       near ptr M01_L03
M01_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M01_L19
       mov       rcx,[rbp-68]
       mov       r11,7FF90CBD0B18
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       movzx     eax,dl
       ret
; Total bytes of code 4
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
       call      qword ptr [7FF90D386958]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1A8]
       xor       edx,edx
       xor       r8d,r8d
       mov       r10d,[rax+8]
       test      r10d,r10d
       jle       short M00_L01
       nop       word ptr [rax+rax]
M00_L00:
       movzx     r9d,byte ptr [rax+r8+10]
       add       rdx,r9
       inc       r8d
       cmp       r10d,r8d
       jg        short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 84
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L05
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L05
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L10
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jge       near ptr M00_L07
M00_L00:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L15
       cmp       r9d,r11d
       jg        short M00_L02
M00_L01:
       test      r9d,r9d
       jl        near ptr M00_L15
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L15
       cmp       r9d,r11d
       jle       short M00_L01
M00_L02:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L15
       mov       r11,r8
M00_L03:
       cmp       r9d,r10d
       jl        near ptr M00_L13
M00_L04:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L05:
       call      qword ptr [7FF90D2A74E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L06
       call      qword ptr [7FF90D347FD8]
       mov       rbx,rax
M00_L06:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,24DC3876FB8
       call      qword ptr [7FF90D3471F8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L07:
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       jmp       near ptr M00_L09
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L15
       mov       r11d,r9d
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       r11d,r9d
       add       r11d,20
       jo        near ptr M00_L15
       test      r11d,r11d
       jl        near ptr M00_L15
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       r11d,r9d
       add       r11d,40
       jo        near ptr M00_L15
       test      r11d,r11d
       jl        near ptr M00_L15
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       r11d,r9d
       add       r11d,60
       jo        near ptr M00_L15
       test      r11d,r11d
       jl        near ptr M00_L15
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L15
M00_L09:
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L15
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
       jmp       near ptr M00_L00
M00_L10:
       cmp       r10d,10
       jl        near ptr M00_L03
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L12
M00_L11:
       test      r9d,r9d
       jl        short M00_L15
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L15
M00_L12:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L15
       cmp       r9d,r8d
       jle       short M00_L11
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L15
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L04
M00_L13:
       cmp       r9d,edx
       jae       short M00_L14
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L15
       add       r9d,1
       jo        short M00_L15
       jmp       near ptr M00_L03
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 663
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L05
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L05
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L10
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jge       near ptr M00_L07
M00_L00:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L15
       cmp       r9d,r11d
       jg        short M00_L02
M00_L01:
       test      r9d,r9d
       jl        near ptr M00_L15
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L15
       cmp       r9d,r11d
       jle       short M00_L01
M00_L02:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L15
       mov       r11,r8
M00_L03:
       cmp       r9d,r10d
       jl        near ptr M00_L13
M00_L04:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L05:
       call      qword ptr [7FF90D2B6BF8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L06
       call      qword ptr [7FF90D367858]
       mov       rbx,rax
M00_L06:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,271072E6FB8
       call      qword ptr [7FF90D366A78]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L07:
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       jmp       near ptr M00_L09
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L15
       mov       r11d,r9d
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       r11d,r9d
       add       r11d,20
       jo        near ptr M00_L15
       test      r11d,r11d
       jl        near ptr M00_L15
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       r11d,r9d
       add       r11d,40
       jo        near ptr M00_L15
       test      r11d,r11d
       jl        near ptr M00_L15
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       r11d,r9d
       add       r11d,60
       jo        near ptr M00_L15
       test      r11d,r11d
       jl        near ptr M00_L15
       vmovups   ymm5,[r8+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L15
M00_L09:
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L15
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
       jmp       near ptr M00_L00
M00_L10:
       cmp       r10d,10
       jl        near ptr M00_L03
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L12
M00_L11:
       test      r9d,r9d
       jl        short M00_L15
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L15
M00_L12:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L15
       cmp       r9d,r8d
       jle       short M00_L11
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L15
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L04
M00_L13:
       cmp       r9d,edx
       jae       short M00_L14
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L15
       add       r9d,1
       jo        short M00_L15
       jmp       near ptr M00_L03
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 663
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L14
       test      r11d,r11d
       jl        near ptr M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       ebx,r9d
       add       ebx,20
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       ebx,r9d
       add       ebx,40
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       ebx,r9d
       add       ebx,60
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L14
       cmp       r9d,r11d
       jle       near ptr M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L14
M00_L03:
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L14
       mov       r11,r8
M00_L04:
       cmp       r9d,r10d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FF90D2A74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FF90D347FC0]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1F7539C6FB8
       call      qword ptr [7FF90D3470C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L14
       jmp       near ptr M00_L03
M00_L09:
       cmp       r10d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L11
M00_L10:
       test      r9d,r9d
       jl        short M00_L14
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L14
M00_L11:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L14
       cmp       r9d,r8d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L14
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L05
M00_L12:
       cmp       r9d,edx
       jae       short M00_L13
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L14
       add       r9d,1
       jo        short M00_L14
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 660
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L14
       test      r11d,r11d
       jl        near ptr M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       ebx,r9d
       add       ebx,20
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       ebx,r9d
       add       ebx,40
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       ebx,r9d
       add       ebx,60
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L14
       cmp       r9d,r11d
       jle       near ptr M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L14
M00_L03:
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L14
       mov       r11,r8
M00_L04:
       cmp       r9d,r10d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FF90D2A74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FF90D347E70]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1A546B26FB8
       call      qword ptr [7FF90D3470A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L14
       jmp       near ptr M00_L03
M00_L09:
       cmp       r10d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L11
M00_L10:
       test      r9d,r9d
       jl        short M00_L14
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L14
M00_L11:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L14
       cmp       r9d,r8d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L14
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L05
M00_L12:
       cmp       r9d,edx
       jae       short M00_L13
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L14
       add       r9d,1
       jo        short M00_L14
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 660
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L14
       test      r11d,r11d
       jl        near ptr M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       ebx,r9d
       add       ebx,20
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       ebx,r9d
       add       ebx,40
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       ebx,r9d
       add       ebx,60
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L14
       cmp       r9d,r11d
       jle       near ptr M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L14
M00_L03:
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L14
       mov       r11,r8
M00_L04:
       cmp       r9d,r10d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FF90D2B74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FF90D357FC0]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2DF14FB6FB8
       call      qword ptr [7FF90D3570C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L14
       jmp       near ptr M00_L03
M00_L09:
       cmp       r10d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L11
M00_L10:
       test      r9d,r9d
       jl        short M00_L14
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L14
M00_L11:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L14
       cmp       r9d,r8d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L14
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L05
M00_L12:
       cmp       r9d,edx
       jae       short M00_L13
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L14
       add       r9d,1
       jo        short M00_L14
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 660
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L14
       test      r11d,r11d
       jl        near ptr M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       ebx,r9d
       add       ebx,20
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       ebx,r9d
       add       ebx,40
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       ebx,r9d
       add       ebx,60
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L14
       cmp       r9d,r11d
       jle       near ptr M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L14
M00_L03:
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L14
       mov       r11,r8
M00_L04:
       cmp       r9d,r10d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FF90D2C7210]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FF90D377F30]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1C457256FB8
       call      qword ptr [7FF90D377030]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L14
       jmp       near ptr M00_L03
M00_L09:
       cmp       r10d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L11
M00_L10:
       test      r9d,r9d
       jl        short M00_L14
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L14
M00_L11:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L14
       cmp       r9d,r8d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L14
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L05
M00_L12:
       cmp       r9d,edx
       jae       short M00_L13
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L14
       add       r9d,1
       jo        short M00_L14
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 660
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L14
       test      r11d,r11d
       jl        near ptr M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       ebx,r9d
       add       ebx,20
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       ebx,r9d
       add       ebx,40
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       ebx,r9d
       add       ebx,60
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L14
       cmp       r9d,r11d
       jle       near ptr M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L14
M00_L03:
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L14
       mov       r11,r8
M00_L04:
       cmp       r9d,r10d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FF90D2E74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FF90D387FC0]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2BE91476FB8
       call      qword ptr [7FF90D3871E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L14
       jmp       near ptr M00_L03
M00_L09:
       cmp       r10d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L11
M00_L10:
       test      r9d,r9d
       jl        short M00_L14
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L14
M00_L11:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L14
       cmp       r9d,r8d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L14
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L05
M00_L12:
       cmp       r9d,edx
       jae       short M00_L13
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L14
       add       r9d,1
       jo        short M00_L14
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 660
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8,rax
       mov       r10d,edx
       xor       r9d,r9d
       xor       r11d,r11d
       cmp       r10d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       add       r8,10
       cmp       r10d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       mov       r11d,r10d
       sub       r11d,80
       jo        near ptr M00_L14
       test      r11d,r11d
       jl        near ptr M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       mov       ebx,r9d
       add       ebx,20
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       mov       ebx,r9d
       add       ebx,40
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       mov       ebx,r9d
       add       ebx,60
       jo        near ptr M00_L14
       test      ebx,ebx
       jl        near ptr M00_L14
       vmovups   ymm5,[r8+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r9d,80
       jo        near ptr M00_L14
       cmp       r9d,r11d
       jle       near ptr M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       mov       r11d,r10d
       sub       r11d,20
       jo        near ptr M00_L14
M00_L03:
       cmp       r9d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        near ptr M00_L14
       mov       r11,r8
M00_L04:
       cmp       r9d,r10d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r11
       vdivsd    xmm0,xmm1,xmm0
       mov       rdx,[rcx+90]
       vmovsd    qword ptr [rdx+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FF90D21F810]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FF90D3448D0]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1DFC9256FB8
       call      qword ptr [7FF90D3448E8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       test      r9d,r9d
       jl        near ptr M00_L14
       mov       ebx,r9d
       vmovups   ymm2,[r8+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r9d,20
       jo        near ptr M00_L14
       jmp       near ptr M00_L03
M00_L09:
       cmp       r10d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r11,[r8+10]
       jmp       short M00_L11
M00_L10:
       test      r9d,r9d
       jl        short M00_L14
       mov       r8d,r9d
       vmovups   xmm1,[r11+r8]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r9d,10
       jo        short M00_L14
M00_L11:
       mov       r8d,r10d
       sub       r8d,10
       jo        short M00_L14
       cmp       r9d,r8d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       test      r8,r8
       jl        short M00_L14
       mov       r11,r8
       cmp       r9d,r10d
       jge       near ptr M00_L05
M00_L12:
       cmp       r9d,edx
       jae       short M00_L13
       mov       r8d,r9d
       movzx     r8d,byte ptr [rax+r8+10]
       add       r11,r8
       jo        short M00_L14
       add       r9d,1
       jo        short M00_L14
       jmp       near ptr M00_L04
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 660
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D2B7BB8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE77A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2B7F30]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2B76F0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBA0B00
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2B76F0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B10
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B20
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B28
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B28
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D2C7C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2C7FA8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2C7768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB0B08
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B10
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2C7768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B18
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B28
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B30
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B30
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D2D7C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE97A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2D7FA8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2D7768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBC0AA8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2D7768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AB8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AC8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AD0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AD0
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D2B7C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE77A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2B7F90]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2B7750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBA0A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2B7750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AA8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AB8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AC0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AC0
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D22FF78]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2B4300]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D22FAB0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB09B8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09C0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D22FAB0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09C8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09D8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09D0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09E0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09E0
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D2B7C48]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE77A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2B7FC0]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2B7780]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBA0A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2B7780]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AA0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AB0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AB8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0AB8
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D22FF60]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2B42E8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D22FA98]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB09B8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09C0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D22FA98]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09C8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09D8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09D0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09E0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB09E0
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FF90D20FFC0]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 39
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vaddsd    xmm0,xmm0,qword ptr [rax+rcx*8]
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE67A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D294348]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D20FAF8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CB909B8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CB909C0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D20FAF8]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CB909C8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CB909D8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CB909D0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CB909E0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CB909E0
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 447
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_ForLoop()
       mov       rax,[rcx+1B0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vaddsd    xmm0,xmm0,qword ptr [rax]
       add       rax,8
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 70
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2C74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D36C6A8]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23D08356FB8
       call      qword ptr [7FF90D367138]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2C7C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2C79D8]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D30F1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2C7C48]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2C7DB0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D30F1D4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2C7768]
M01_L02:
       mov       rcx,7FF90D30F1D8
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2C7D38]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2C7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2C7D80]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2C7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D30F1E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBB0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D30F2E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBB0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D30F3F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2C7768]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D30F3F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBB0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2C7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D30F500
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D30F508
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBB0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2C7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2C7DC8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D30F610
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBB0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2C7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2C7720]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2C7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D30F82C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D30F718
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D30F720
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBB0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D30F828
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2D74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D377FC0]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2DCE1FE6FB8
       call      qword ptr [7FF90D3771E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2D7C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2D79D8]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D31F1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2D7C48]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2D7DB0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D31F1D4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7768]
M01_L02:
       mov       rcx,7FF90D31F1D8
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2D7D38]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2D7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2D7D80]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2D7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D31F1E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBC0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D31F2E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBC0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D31F3F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7768]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D31F3F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBC0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2D7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D31F500
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D31F508
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBC0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2D7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7DC8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D31F610
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBC0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2D7720]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2D7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D31F82C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D31F718
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D31F720
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBC0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D31F828
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2A74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D347FC0]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,29EC6136FB8
       call      qword ptr [7FF90D3470C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2A7C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2A79D8]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D2EF1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2A7C48]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2A7DB0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D2EF1D4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7768]
M01_L02:
       mov       rcx,7FF90D2EF1D8
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2A7D38]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2A7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2A7D80]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2A7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D2EF1E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CB90768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D2EF2E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CB90770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D2EF3F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7768]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D2EF3F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CB90778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2A7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D2EF500
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D2EF508
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CB90788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2A7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7DC8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D2EF610
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CB90780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2A7720]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2A7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D2EF82C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D2EF718
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D2EF720
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CB90790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D2EF828
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2B7480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D357E40]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,198B99E6FB8
       call      qword ptr [7FF90D357078]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2B7BE8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2B7990]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D2FED40
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2B7C00]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2B7D68]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D2FED44
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7720]
M01_L02:
       mov       rcx,7FF90D2FED48
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2B7CF0]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2B7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2B7D38]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2B7750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D2FED50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBA0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D2FEE58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBA0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D2FEF60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7720]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D2FEF68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBA0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2B7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D2FF070
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D2FF078
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBA0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2B7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2B7D80]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D2FF180
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBA0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2B7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2B76D8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2B7750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D2FF39C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D2FF288
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D2FF290
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBA0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D2FF398
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2D7450]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D377DF8]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,24310026FB8
       call      qword ptr [7FF90D377030]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2D7BB8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2D7960]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D31EBE0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2D7BD0]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2D7D38]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D31EBE4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D76F0]
M01_L02:
       mov       rcx,7FF90D31EBE8
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2D7CC0]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2D7C18]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2D7D08]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2D7720]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D31EBF0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBC0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D31ECF8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBC0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D31EE00
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D76F0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D31EE08
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBC0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2D7C18]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D31EF10
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D31EF18
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBC0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2D7C18]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7D50]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D31F020
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBC0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7C18]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2D76A8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2D7720]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D31F23C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D31F128
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D31F130
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBC0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D31F238
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2E74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D387E88]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,24CC1976FB8
       call      qword ptr [7FF90D3870C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2E7C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2E79C0]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D32F1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CEA7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2E7C30]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2E7D98]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D32F1D4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2E7750]
M01_L02:
       mov       rcx,7FF90D32F1D8
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2E7D20]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2E7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2E7D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2E7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D32F1E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBD0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D32F2E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBD0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D32F3F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2E7750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D32F3F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBD0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2E7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D32F500
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D32F508
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBD0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2E7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2E7DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D32F610
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBD0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2E7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2E7708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2E7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D32F82C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D32F718
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D32F720
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBD0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D32F828
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2A7498]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D347F78]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1EC01956FB8
       call      qword ptr [7FF90D347180]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2A7C00]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2A79A8]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D2EECC8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2A7C18]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2A7D80]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D2EECCC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7738]
M01_L02:
       mov       rcx,7FF90D2EECD0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2A7D08]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2A7C60]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2A7D50]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2A7768]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D2EECD8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CB90768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D2EEDE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CB90770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D2EEEE8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7738]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D2EEEF0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CB90778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2A7C60]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D2EEFF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D2EF000
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CB90788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2A7C60]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7D98]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D2EF108
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CB90780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7C60]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2A76F0]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2A7768]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D2EF324
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D2EF210
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D2EF218
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CB90790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D2EF320
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L09
       mov       ecx,[rsi+8]
       mov       eax,ecx
       test      eax,eax
       setg      al
       movzx     eax,al
       test      eax,eax
       je        near ptr M00_L09
       cmp       ecx,40
       jl        near ptr M00_L11
       mov       eax,ecx
       xor       edx,edx
       lea       r8,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,eax
       sub       r10d,10
       jo        near ptr M00_L14
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       mov       r9d,edx
       add       r9d,4
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm1,ymm1,[r8+r9*8]
       mov       r9d,edx
       add       r9d,8
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm2,ymm2,[r8+r9*8]
       mov       r9d,edx
       add       r9d,0C
       jo        near ptr M00_L14
       test      r9d,r9d
       jl        near ptr M00_L14
       vaddpd    ymm3,ymm3,[r8+r9*8]
       add       edx,10
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       mov       r10d,eax
       sub       r10d,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jg        short M00_L03
       nop       dword ptr [rax]
M00_L02:
       test      edx,edx
       jl        near ptr M00_L14
       mov       r9d,edx
       vaddpd    ymm0,ymm0,[r8+r9*8]
       add       edx,4
       jo        near ptr M00_L14
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L08
M00_L04:
       mov       ecx,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+rcx*8+10]
       add       edx,1
       jo        near ptr M00_L14
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       vmovq     rcx,xmm6
       mov       rax,7FF0000000000000
       andn      rcx,rcx,rax
       je        near ptr M00_L12
M00_L07:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L08:
       cmp       edx,ecx
       jae       near ptr M00_L13
       mov       r8d,edx
       vaddsd    xmm0,xmm0,qword ptr [rsi+r8*8+10]
       add       edx,1
       jo        short M00_L14
       cmp       edx,eax
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FF90D2C73D8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FF90D3779F0]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1BD7E4A6FB8
       call      qword ptr [7FF90D376AF0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FF90D2C7B40]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FF90D2C78E8]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
M00_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 565
```
```assembly
; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D31E1D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2C7B58]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2C7CC0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D31E1DC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2C7678]
M01_L02:
       mov       rcx,7FF90D31E1E0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2C7C48]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2C7BA0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2C7C90]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2C76A8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D31E1E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBC0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D31E2F0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBC0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D31E3F8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2C7678]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D31E400
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBC0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FF90D2C7BA0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D31E508
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D31E510
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBC0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FF90D2C7BA0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2C7CD8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D31E618
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBC0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2C7BA0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2C7630]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2C76A8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D31E834
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D31E720
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D31E728
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBC0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D31E830
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2DC5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE97A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2DC720]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2D7750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBC0B00
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2D7750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0B10
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0B20
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0B28
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0B28
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2CC600]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2CC768]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2C7798]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB0B00
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2C7798]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B10
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B20
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B28
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B28
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2BC5A0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE77A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2BC708]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2B7738]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBA0B00
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2B7738]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B10
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B20
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B28
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBA0B28
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2D4960]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CEA7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CEA7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2D4AC8]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D24FAB0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBD09B8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBD09C0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D24FAB0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBD09C8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBD09D8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBD09D0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBD09E0
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBD09E0
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2CC5A0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2CC708]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2C7738]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB0A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2C7738]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AB8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AB8
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2A7CF0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2A7E58]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2A6E50]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB0A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2A6E50]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AB8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AB8
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2DC5D0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE97A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2DC738]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2D7768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBC0A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2D7768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AB8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBC0AB8
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FF90D2B7F18]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 43
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L02
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L03
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L07
       test      r8d,r8d
       je        near ptr M01_L06
       vxorps    xmm0,xmm0,xmm0
       xor       ecx,ecx
       nop       word ptr [rax+rax]
M01_L01:
       vcvtss2sd xmm1,xmm1,dword ptr [rax+rcx*4]
       vaddsd    xmm0,xmm0,xmm1
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FF90CE87A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FF90D2BC090]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FF90D2B7078]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FF90CBB0AF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FF90D2B7078]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B00
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B10
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B18
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-30]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M01_L11
       mov       rcx,[rbp-48]
       mov       r11,7FF90CBB0B18
       call      qword ptr [r11]
M01_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 463
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single_ForLoop()
       mov       rax,[rcx+1C0]
       vxorps    xmm0,xmm0,xmm0
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
       mov       r8d,edx
       nop       dword ptr [rax]
M00_L00:
       vcvtss2sd xmm1,xmm1,dword ptr [rax]
       vaddsd    xmm0,xmm1,xmm0
       add       rax,4
       dec       r8d
       jne       short M00_L00
M00_L01:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm0,xmm0,xmm0
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       ret
; Total bytes of code 78
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2A74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D347FA8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20F5D506FB8
       call      qword ptr [7FF90D3470A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2AC5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D307890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2AC618]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2AC678]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D307894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7750]
M01_L02:
       mov       rcx,7FF90D307898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2AC660]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2A7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2A7D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2A7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D3078A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CB907D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D3079A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CB907E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D307AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D307AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CB907E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2AC648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D307BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D307BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CB907F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2AC648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D307CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CB907F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2A7708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2A7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D307EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D307DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D307DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CB90800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D307EE8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D286F40]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D3379F0]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2B265CE6FB8
       call      qword ptr [7FF90D336B68]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D28C0A8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D2E7B60
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D28C108]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D28C168]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D2E7B64
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2871F8]
M01_L02:
       mov       rcx,7FF90D2E7B68
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D28C150]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D287720]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D287810]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D287228]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D2E7B70
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CB907D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D2E7C78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CB907E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D2E7D80
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2871F8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D2E7D88
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CB907E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D28C138]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D2E7E90
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D2E7E98
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CB907F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D28C138]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D287858]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D2E7FA0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CB907F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D287720]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2871B0]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D287228]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D2E81BC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D2E80A8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D2E80B0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CB90800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D2E81B8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2A7210]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D357E10]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1BFEEB96FB8
       call      qword ptr [7FF90D357048]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2AC318]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D313DB8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2AC378]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2AC3D8]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D313DBC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A74B0]
M01_L02:
       mov       rcx,7FF90D313DC0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2AC3C0]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2A79D8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2A7AC8]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2A74E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D313DC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBA07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D313ED0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBA07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D313FD8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A74B0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D313FE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBA07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2AC3A8]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D3140E8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D3140F0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBA07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2AC3A8]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7B10]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D3141F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBA07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A79D8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2A7468]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2A74E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D314414
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D314300
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D314308
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBA0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D314410
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2D7480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D377FA8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,26B329C6FB8
       call      qword ptr [7FF90D3771C8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2DC588]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D337080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2DC5E8]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2DC648]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D337084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7720]
M01_L02:
       mov       rcx,7FF90D337088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2DC630]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2D7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2D7D38]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2D7750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D337090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBC07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D337198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBC07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D3372A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7720]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D3372A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBC07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2DC618]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D3373B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D3373B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBC07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2DC618]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7D80]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D3374C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBC07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2D76D8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2D7750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D3376DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D3375C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D3375D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBC0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D3376D8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2D74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D377FC0]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,25A7A8B6FB8
       call      qword ptr [7FF90D3770C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2DC5D0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D337890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2DC630]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2DC690]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D337894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7768]
M01_L02:
       mov       rcx,7FF90D337898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2DC678]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2D7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2D7D80]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2D7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D3378A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBC07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D3379A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBC07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D337AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7768]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D337AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBC07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2DC660]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D337BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D337BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBC07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2DC660]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7DC8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D337CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBC07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7C90]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2D7720]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2D7798]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D337EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D337DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D337DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBC0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D337EE8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2A74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D347E88]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2434A826FB8
       call      qword ptr [7FF90D3470A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2AC5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D307890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2AC618]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2AC678]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D307894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7750]
M01_L02:
       mov       rcx,7FF90D307898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2AC660]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2A7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2A7D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2A7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D3078A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CB907D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D3079A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CB907E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D307AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D307AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CB907E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2AC648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D307BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D307BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CB907F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2AC648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D307CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CB907F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2A7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2A7708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2A7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D307EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D307DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D307DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CB90800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D307EE8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2D74E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D377FA8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20EA0216FB8
       call      qword ptr [7FF90D3770C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2DC5E8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D337080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2DC648]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2DC6A8]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D337084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7780]
M01_L02:
       mov       rcx,7FF90D337088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2DC690]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2D7CA8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2D7D98]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2D77B0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D337090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBC07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D337198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBC07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D3372A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7780]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D3372A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBC07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2DC678]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D3373B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D3373B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBC07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2DC678]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7DE0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D3374C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBC07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2D7CA8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2D7738]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2D77B0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D3376DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D3375C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D3375D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBC0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D3376D8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Single()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop       dword ptr [rax+rax]
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       word ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+rax*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm0,xmm0,xmm1
       vcvtsd2ss xmm6,xmm6,xmm0
M00_L06:
       mov       rax,[rbx+90]
       vmovss    dword ptr [rax+40],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r10d,r8d
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r10*4+10]
       vaddsd    xmm0,xmm1,xmm0
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2C6F58]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D377A08]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2572D6C6FB8
       call      qword ptr [7FF90D376C28]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2CC0C0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 555
```
```assembly
; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       sub       rsp,140
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-0B0],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D327B60
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CEA7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2CC120]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2CC180]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D327B64
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2C7210]
M01_L02:
       mov       rcx,7FF90D327B68
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FF90D2CC168]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FF90D2C7738]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FF90D2C7828]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FF90D2C7240]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FF90D327B70
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FF90CBD07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FF90D327C78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FF90CBD07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FF90D327D80
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2C7210]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FF90D327D88
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FF90CBD07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FF90D2CC150]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FF90D327E90
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FF90D327E98
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FF90CBD07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FF90D2CC150]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2C7870]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       rax,[rbp-60]
       inc       rax
       mov       [rbp-60],rax
M01_L06:
       mov       eax,[rbp-0B0]
       dec       eax
       mov       [rbp-0B0],eax
       cmp       dword ptr [rbp-0B0],0
       jg        short M01_L07
       lea       rcx,[rbp-0B0]
       mov       edx,9F
       call      CORINFO_HELP_PATCHPOINT
M01_L07:
       mov       rax,[rbp-50]
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rdx,7FF90D327FA0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FF90CBD07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FF90D2C7738]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FF90D2C71C8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FF90D2C7240]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FF90D3281BC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FF90D3280A8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FF90D3280B0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FF90CBD0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FF90D3281B8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 1022
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CE97A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D37C030]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2D7798]
       int       3
M00_L10:
       call      qword ptr [7FF90CDE7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CE978D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D37C048]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC75728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,217580022A0
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D45A278]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2D7798]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D37C060]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC75C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CEA7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CEA7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D375758]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2D4300]
       int       3
M00_L10:
       call      qword ptr [7FF90CDF7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CEA78D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D375770]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC85728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E250400270
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D393500]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2D4300]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D375788]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC85C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CE77A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D357FC0]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2B7750]
       int       3
M00_L10:
       call      qword ptr [7FF90CDC7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CE778D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D357FD8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,28C048002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D43A008]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2B7750]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D35C000]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CE97A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D37C000]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2D7780]
       int       3
M00_L10:
       call      qword ptr [7FF90CDE7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CE978D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D37C018]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC75728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1A3D48022A0
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D459AF0]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2D7780]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D37C030]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC75C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CE77A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D357E88]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2B7768]
       int       3
M00_L10:
       call      qword ptr [7FF90CDC7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CE778D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D357EA0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1CE2D0022A0
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D436890]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2B7768]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D357EB8]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CE97A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D377258]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2D7750]
       int       3
M00_L10:
       call      qword ptr [7FF90CDE7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CE978D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D377270]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC75728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,13CEB0002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D3C85B8]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2D7750]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D377288]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC75C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       vmovaps   [rsp+40],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L05
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L14
       test      r8d,r8d
       je        near ptr M00_L09
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        near ptr M00_L13
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L11
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L10
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
       cmp       edi,r8d
       jb        near ptr M00_L12
M00_L03:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L04:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FF90CE77A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D357168]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FF90D2B7750]
       int       3
M00_L10:
       call      qword ptr [7FF90CDC7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FF90CE778D0]
       int       3
M00_L12:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
M00_L13:
       cmp       edi,r8d
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L15
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FF90D357180]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FF90CC55728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E7610002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FF90D3A7AC0]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FF90D2B7750]
       int       3
M00_L18:
       mov       rdx,[r14+10]
       mov       r8d,[r14+8]
       cmp       r8d,[rdx+8]
       jae       short M00_L22
       movsxd    rdx,dword ptr [rdx+r8*4+10]
       add       rcx,rdx
       jo        short M00_L23
       inc       rax
M00_L19:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L20
       mov       [r14+8],edx
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jb        short M00_L18
       jmp       short M00_L21
M00_L20:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L04
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FF90D357198]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 665
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FF90CC55C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_Enumerable()
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vmovaps   [rsp+60],xmm6
       lea       rbp,[rsp+90]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       vmovdqa   xmmword ptr [rbp-40],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L12
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L13
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L08
       test      r8d,r8d
       je        near ptr M00_L07
       xor       esi,esi
       xor       edi,edi
       cmp       r8d,8
       jl        short M00_L03
       vxorps    ymm6,ymm6,ymm6
M00_L01:
       mov       ecx,edi
       lea       rcx,[rax+rcx*4]
       mov       edx,r8d
       sub       edx,edi
       cmp       edx,8
       jl        near ptr M00_L17
       vmovups   ymm0,[rcx]
       vmovaps   ymm1,ymm0
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm1,ymm6
       vextracti128 xmm0,ymm0,1
       vpmovsxdq ymm0,xmm0
       vpaddq    ymm6,ymm0,ymm1
       add       edi,8
       lea       ecx,[r8-8]
       cmp       edi,ecx
       jg        short M00_L02
       cmp       edi,r8d
       jbe       short M00_L01
       jmp       near ptr M00_L16
M00_L02:
       vmovaps   ymm0,ymm6
       vextracti128 xmm1,ymm6,1
       vpaddq    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rsi,xmm0
M00_L03:
       cmp       edi,r8d
       jb        short M00_L06
M00_L04:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rsi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L05:
       mov       rcx,[rbx+90]
       vmovsd    qword ptr [rcx+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+60]
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M00_L06:
       mov       ecx,edi
       movsxd    rcx,dword ptr [rax+rcx*4]
       add       rsi,rcx
       inc       edi
       cmp       edi,r8d
       jb        short M00_L06
       jmp       short M00_L04
M00_L07:
       call      qword ptr [7FF90D2971C8]
       int       3
M00_L08:
       mov       eax,[rsi+8]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       mov       [rbp-58],rcx
       mov       dword ptr [rbp-50],0FFFFFFFF
       mov       [rbp-4C],eax
       mov       [rbp-48],rsi
       mov       eax,[rbp-50]
       inc       eax
       mov       ecx,[rbp-4C]
       cmp       eax,ecx
       jb        short M00_L09
       mov       [rbp-50],ecx
       call      qword ptr [7FF90D2971C8]
       int       3
M00_L09:
       mov       [rbp-50],eax
       mov       ecx,[rbp-50]
       cmp       ecx,[rbp-4C]
       jae       near ptr M00_L18
       mov       rax,[rbp-48]
       cmp       ecx,[rax+8]
       jae       near ptr M00_L19
       movsxd    rcx,dword ptr [rax+rcx*4+10]
       mov       eax,1
       mov       edx,[rbp-50]
       inc       edx
       cmp       edx,[rbp-4C]
       jae       short M00_L11
M00_L10:
       mov       [rbp-50],edx
       mov       edx,[rbp-50]
       mov       r8d,[rbp-4C]
       cmp       edx,r8d
       jae       near ptr M00_L18
       mov       r10,[rbp-48]
       mov       r9d,edx
       cmp       r9d,[r10+8]
       jae       near ptr M00_L19
       movsxd    r10,dword ptr [r10+r9*4+10]
       add       rcx,r10
       jo        near ptr M00_L20
       inc       rax
       inc       edx
       cmp       edx,r8d
       jb        short M00_L10
M00_L11:
       mov       edx,[rbp-4C]
       mov       [rbp-50],edx
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rcx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rax
       vdivsd    xmm6,xmm0,xmm1
       jmp       near ptr M00_L05
M00_L12:
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
       int       3
M00_L13:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L15
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L14
       call      qword ptr [7FF90CE77A08]
       int       3
M00_L14:
       add       rcx,10
       mov       [rbp-68],rcx
       mov       [rbp-60],edx
       lea       rdx,[rbp-68]
       lea       rcx,[rbp-40]
       call      qword ptr [7FF90D346AF0]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L15:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L16:
       call      qword ptr [7FF90CDC7198]
       int       3
M00_L17:
       mov       ecx,6
       call      qword ptr [7FF90CE778D0]
       int       3
M00_L18:
       mov       ecx,[rbp-50]
       call      qword ptr [7FF90D346B08]
       int       3
M00_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L20:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 638
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32_ForLoop()
       mov       rax,[rcx+1B8]
       xor       edx,edx
       mov       r8d,[rax+8]
       test      r8d,r8d
       jle       short M00_L01
       add       rax,10
       mov       r10d,r8d
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,dword ptr [rax]
       add       rdx,r9
       add       rax,4
       dec       r10d
       jne       short M00_L00
M00_L01:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8d
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rdx
       vdivsd    xmm0,xmm1,xmm0
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       ret
; Total bytes of code 82
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2B74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D35C6D8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2CF1A326FB8
       call      qword ptr [7FF90D357168]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2B73F0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D30EB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2BC2A0]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2BC2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D30EB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7750]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2BC2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2BC300]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2BC318]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D30EB38
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D30EB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D30EB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D30EB44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D30EB48
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D30EB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBA0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D30EC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBA07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D30ED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7750]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D30ED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBA07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D30EE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D30EE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBA07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D30EF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBA07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D30F19C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D30F088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D30F090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBA07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D30F198
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2B74F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D35C030]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,29A7BC16FB8
       call      qword ptr [7FF90D357240]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2B7438]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D30EB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2BC2E8]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2BC318]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D30EB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7798]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2BC330]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2BC348]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2BC360]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D30EB38
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D30EB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D30EB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D30EB44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D30EB48
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D30EB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBA0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D30EC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBA07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D30ED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7798]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D30ED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBA07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D30EE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D30EE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBA07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D30EF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBA07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D30F19C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D30F088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D30F090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBA07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D30F198
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2B74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D357FD8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,281FA146FB8
       call      qword ptr [7FF90D3570D8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2B73F0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D30EB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2BC2A0]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2BC2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D30EB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7750]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2BC2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2BC300]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2BC318]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D30EB38
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D30EB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D30EB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D30EB44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D30EB48
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D30EB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBA0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D30EC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBA07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D30ED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7750]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D30ED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBA07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D30EE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D30EE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBA07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D30EF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBA07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D30F19C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D30F088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D30F090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBA07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D30F198
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2A7498]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D347A80]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2A0C74C6FB8
       call      qword ptr [7FF90D346CA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2A73D8]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D2FE0F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE67E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2AC288]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2AC2B8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D2FE0FC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7738]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2AC2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2AC2E8]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2AC300]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D2FE100
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D2FE104
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D2FE108
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D2FE10C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D2FE110
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D2FE118
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CB90798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D2FE220
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CB907A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D2FE328
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2A7738]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D2FE330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CB907A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D2FE438
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D2FE440
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CB907B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D2FE548
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CB907B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D2FE764
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D2FE650
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D2FE658
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CB907C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D2FE760
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2D7468]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D377F78]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1C8DAC76FB8
       call      qword ptr [7FF90D3770F0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2D73A8]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D32DF00
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE97E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2DC258]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2DC288]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D32DF04
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7708]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2DC2A0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2DC2B8]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2DC2D0]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D32DF08
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D32DF0C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D32DF10
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D32DF14
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D32DF18
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D32DF20
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBC0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D32E028
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBC07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D32E130
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2D7708]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D32E138
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBC07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D32E240
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D32E248
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBC07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D32E350
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBC07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D32E56C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D32E458
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D32E460
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBC07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D32E568
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2B74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D357FC0]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1971F6C6FB8
       call      qword ptr [7FF90D3570D8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2B73F0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D30EB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2BC2A0]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2BC2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D30EB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7750]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2BC2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2BC300]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2BC318]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D30EB38
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D30EB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D30EB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D30EB44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D30EB48
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D30EB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBA0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D30EC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBA07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D30ED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7750]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D30ED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBA07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D30EE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D30EE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBA07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D30EF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBA07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D30F19C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D30F088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D30F090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBA07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D30F198
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D2B7480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D35C000]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2143E386FB8
       call      qword ptr [7FF90D3570F0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D2B73C0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D30DF00
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE77E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2BC270]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2BC2A0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D30DF04
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7720]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2BC2B8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2BC2D0]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2BC2E8]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D30DF08
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D30DF0C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D30DF10
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D30DF14
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D30DF18
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D30DF20
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBA0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D30E028
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBA07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D30E130
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D2B7720]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D30E138
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBA07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D30E240
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D30E248
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBA07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D30E350
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBA07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D30E56C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D30E458
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D30E460
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBA07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D30E568
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Int32()
       push      rsi
       push      rbx
       sub       rsp,38
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L08
       mov       eax,[rcx+8]
       mov       edx,eax
       test      edx,edx
       setg      dl
       movzx     edx,dl
       test      edx,edx
       je        near ptr M00_L08
       cmp       eax,40
       jl        near ptr M00_L10
       mov       edx,eax
       xor       r8d,r8d
       lea       r10,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       mov       r9d,edx
       sub       r9d,10
       jo        near ptr M00_L12
       test      r9d,r9d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm0,ymm2,ymm0
       mov       r11d,r8d
       add       r11d,8
       jo        near ptr M00_L12
       test      r11d,r11d
       jl        near ptr M00_L12
       vmovups   ymm2,[r10+r11*4]
       vmovaps   ymm3,ymm2
       vpmovsxdq ymm3,xmm3
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vpaddq    ymm2,ymm3,ymm2
       vpaddq    ymm1,ymm2,ymm1
       add       r8d,10
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       mov       r9d,edx
       sub       r9d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jg        short M00_L03
       nop
M00_L02:
       test      r8d,r8d
       jl        near ptr M00_L12
       mov       r11d,r8d
       vmovups   ymm1,[r10+r11*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       r8d,8
       jo        near ptr M00_L12
       cmp       r8d,r9d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r10,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L07
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L04:
       mov       eax,r8d
       movsxd    rax,dword ptr [rcx+rax*4+10]
       add       r10,rax
       jo        near ptr M00_L12
       add       r8d,1
       jo        near ptr M00_L12
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r10
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,edx
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L07:
       cmp       r8d,eax
       jae       short M00_L11
       mov       r9d,r8d
       movsxd    r9,dword ptr [rcx+r9*4+10]
       add       r9,r10
       jo        short M00_L12
       mov       r10,r9
       add       r8d,1
       jo        short M00_L12
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FF90D22F810]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FF90D354AB0]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2ADA71F6FB8
       call      qword ptr [7FF90D354AC8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FF90D22F750]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 566
```
```assembly
; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       push      rbp
       sub       rsp,200
       lea       rbp,[rsp+200]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-1E0],xmm4
       vmovdqa   xmmword ptr [rbp-1D0],xmm4
       mov       rax,0FFFFFFFFFFFFFE80
M01_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M01_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M01_L01
       mov       rcx,7FF90D2CB498
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF90CE87E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF90D2B4660]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF90D2B4690]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FF90D2CB49C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D22FAC8]
M01_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M01_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M01_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M01_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF90D2B46A8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF90D2B46C0]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF90D2B46D8]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0B0]
       vmovups   [rbp-90],ymm0
       vmovups   ymm0,[rbp-90]
       vpaddq    ymm0,ymm0,[rbp-0D0]
       vmovups   [rbp-90],ymm0
       mov       eax,[rbp-54]
       add       eax,8
       mov       [rbp-54],eax
       mov       eax,[rbp-40]
       add       eax,0FFFFFFF8
       cmp       [rbp-54],eax
       jle       short M01_L05
       mov       rcx,7FF90D2CB4A0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovups   ymm1,[rbp-90]
       vextracti128 xmm1,ymm1,1
       vpaddq    xmm0,xmm1,xmm0
       vmovaps   [rbp-130],xmm0
       vmovaps   xmm0,[rbp-130]
       vpsrldq   xmm0,xmm0,8
       vpaddq    xmm0,xmm0,[rbp-130]
       vmovq     rax,xmm0
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       jmp       short M01_L08
M01_L05:
       mov       rcx,7FF90D2CB4A4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FF90D2CB4A8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FF90D2CB4AC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M01_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M01_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M01_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M01_L07
       mov       rcx,7FF90D2CB4B0
       call      CORINFO_HELP_COUNTPROFILE32
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-50]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,dword ptr [rbp-40]
       vdivsd    xmm0,xmm0,xmm1
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF90D2CB4B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF90CBB0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF90D2CB5C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF90CBB07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FF90D2CB6C8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF90D22FAC8]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF90D2CB6D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF90CBB07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FF90D2CB7D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF90D2CB7E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF90CBB07B8
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M01_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M01_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M01_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M01_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF90D2CB8E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF90CBB07B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M01_L17
       nop
       mov       rcx,7FF90D2CBB04
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M01_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M01_L18
       mov       rcx,7FF90D2CB9F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF90D2CB9F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF90CBB07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FF90D2CBB00
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

