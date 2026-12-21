## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1B0]
       mov       rcx,240D7C01F78
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB657C030]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,240D7C01F70
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,240D7C01F78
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB657C108]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFDB613C6F0]
       int       3
M01_L08:
       mov       ecx,10
       call      qword ptr [7FFDB613C6F0]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB661E088]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E60BB0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E60BB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB657C108]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E60BC0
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
       mov       r11,7FFDB5E60BD0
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
       mov       r11,7FFDB5E60BC8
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
       mov       r11,7FFDB5E60BD8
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
       mov       r11,7FFDB5E60BD8
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB64DF540]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,22103401F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB65676F0]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,22103401F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,22103401F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6127E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FFDB6127E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB65677C8]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB6607090]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E50AA0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E50AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB65677C8]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E50AB0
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
       mov       r11,7FFDB5E50AC0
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
       mov       r11,7FFDB5E50AB8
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
       mov       r11,7FFDB5E50AC8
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
       mov       r11,7FFDB5E50AC8
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB66069A0]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,2A831001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB65976D8]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,2A831001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2A831001F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB65977B0]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB6637078]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E80A98
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB65977B0]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E80AA8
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
       mov       r11,7FFDB5E80AB8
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
       mov       r11,7FFDB5E80AB0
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
       mov       r11,7FFDB5E80AC0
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
       mov       r11,7FFDB5E80AC0
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6636988]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,1995F001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB6577780]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1995F001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1995F001F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB6577858]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB66170C0]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E60A98
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E60AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB6577858]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E60AA8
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
       mov       r11,7FFDB5E60AB8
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
       mov       r11,7FFDB5E60AB0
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
       mov       r11,7FFDB5E60AC0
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
       mov       r11,7FFDB5E60AC0
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB66169B8]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,1F5DFC01F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB65876C0]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1F5DFC01F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1F5DFC01F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB6587798]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB6634150]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E80AF8
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E80B00
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB6587798]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E80B08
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
       mov       r11,7FFDB5E80B18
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
       mov       r11,7FFDB5E80B10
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
       mov       r11,7FFDB5E80B20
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
       mov       r11,7FFDB5E80B20
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB66369B8]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,2121EC01F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB65672A0]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,2121EC01F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2121EC01F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB6567378]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB656FD68]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E60AF8
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E60B00
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB6567378]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E60B08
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
       mov       r11,7FFDB5E60B18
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
       mov       r11,7FFDB5E60B10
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
       mov       r11,7FFDB5E60B20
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
       mov       r11,7FFDB5E60B20
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB66169A0]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,1B5E3401F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB65776D8]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1B5E3401F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1B5E3401F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB65777B0]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB6614168]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E60AF8
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E60B00
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB65777B0]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E60B08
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
       mov       r11,7FFDB5E60B18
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
       mov       r11,7FFDB5E60B10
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
       mov       r11,7FFDB5E60B20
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
       mov       r11,7FFDB5E60B20
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB66169A0]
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
       mov       rsi,[rbx+1B0]
       mov       rcx,1F65A001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFDB65776C0]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1F65A001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       call      qword ptr [7FFDB5F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1F65A001F60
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
       cmp       [rbx+18],rcx
       jne       near ptr M01_L09
M01_L00:
       movsxd    rsi,edx
       mov       edi,1
       mov       eax,[rbp-58]
       inc       eax
       cmp       eax,[rbp-54]
       jae       short M01_L02
       mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB6147E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFDB6147E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFDB6577798]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFDB657FEA0]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFDB5E70AF8
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFDB5E70B00
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFDB6577798]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFDB5E70B08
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
       mov       r11,7FFDB5E70B18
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
       mov       r11,7FFDB5E70B10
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
       mov       r11,7FFDB5E70B20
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
       mov       r11,7FFDB5E70B20
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 728
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__5_0(Byte)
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
       call      qword ptr [7FFDB66269B8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_ForLoop()
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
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
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L05
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L05
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L10
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jge       near ptr M00_L07
M00_L00:
       lea       r11d,[r8-20]
       cmp       r10d,r11d
       jg        short M00_L02
M00_L01:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       cmp       r10d,r11d
       jle       short M00_L01
M00_L02:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L03:
       cmp       r10d,r8d
       jl        near ptr M00_L13
M00_L04:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L05:
       call      qword ptr [7FFDB6597528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L06
       call      qword ptr [7FFDB663C018]
       mov       rbx,rax
M00_L06:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,319233C6FB8
       call      qword ptr [7FFDB66372A0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L07:
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       jmp       short M00_L09
M00_L08:
       movsxd    r11,r10d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       r11d,[r10+20]
       movsxd    r11,r11d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       r11d,[r10+40]
       movsxd    r11,r11d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       r11d,[r10+60]
       movsxd    r11,r11d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
M00_L09:
       lea       r11d,[r8-80]
       cmp       r10d,r11d
       jle       short M00_L08
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
       jmp       near ptr M00_L00
M00_L10:
       cmp       r8d,10
       jl        near ptr M00_L03
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L12
M00_L11:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L12:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L11
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L04
M00_L13:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L03
; Total bytes of code 504
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L05
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L05
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L10
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jge       near ptr M00_L07
M00_L00:
       lea       r11d,[r8-20]
       cmp       r10d,r11d
       jg        short M00_L02
M00_L01:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       cmp       r10d,r11d
       jle       short M00_L01
M00_L02:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L03:
       cmp       r10d,r8d
       jl        near ptr M00_L13
M00_L04:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L05:
       call      qword ptr [7FFDB6577528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L06
       call      qword ptr [7FFDB6617EE8]
       mov       rbx,rax
M00_L06:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2AEDBA16FB8
       call      qword ptr [7FFDB6617180]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L07:
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       jmp       short M00_L09
M00_L08:
       movsxd    r11,r10d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       r11d,[r10+20]
       movsxd    r11,r11d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       r11d,[r10+40]
       movsxd    r11,r11d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       r11d,[r10+60]
       movsxd    r11,r11d
       vmovups   ymm5,[r9+r11]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
M00_L09:
       lea       r11d,[r8-80]
       cmp       r10d,r11d
       jle       short M00_L08
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
       jmp       near ptr M00_L00
M00_L10:
       cmp       r8d,10
       jl        near ptr M00_L03
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L12
M00_L11:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L12:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L11
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L04
M00_L13:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L03
; Total bytes of code 504
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       lea       r11d,[r8-80]
       test      r11d,r11d
       jl        short M00_L01
M00_L00:
       movsxd    rbx,r10d
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       ebx,[r10+20]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       ebx,[r10+40]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       ebx,[r10+60]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
       cmp       r10d,r11d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       lea       r11d,[r8-20]
M00_L03:
       cmp       r10d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L04:
       cmp       r10d,r8d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FFDB6567540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFDB660C030]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,220794E6FB8
       call      qword ptr [7FFDB6607198]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       jmp       near ptr M00_L03
M00_L09:
       cmp       r8d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L11
M00_L10:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L11:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L05
M00_L12:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L04
; Total bytes of code 506
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       lea       r11d,[r8-80]
       test      r11d,r11d
       jl        short M00_L01
M00_L00:
       movsxd    rbx,r10d
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       ebx,[r10+20]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       ebx,[r10+40]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       ebx,[r10+60]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
       cmp       r10d,r11d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       lea       r11d,[r8-20]
M00_L03:
       cmp       r10d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L04:
       cmp       r10d,r8d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FFDB6597570]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFDB663C060]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1E8D6896FB8
       call      qword ptr [7FFDB66372E8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       jmp       near ptr M00_L03
M00_L09:
       cmp       r8d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L11
M00_L10:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L11:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L05
M00_L12:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L04
; Total bytes of code 506
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       lea       r11d,[r8-80]
       test      r11d,r11d
       jl        short M00_L01
M00_L00:
       movsxd    rbx,r10d
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       ebx,[r10+20]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       ebx,[r10+40]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       ebx,[r10+60]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
       cmp       r10d,r11d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       lea       r11d,[r8-20]
M00_L03:
       cmp       r10d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L04:
       cmp       r10d,r8d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FFDB6597570]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFDB663C078]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,243375D6FB8
       call      qword ptr [7FFDB6637300]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       jmp       near ptr M00_L03
M00_L09:
       cmp       r8d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L11
M00_L10:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L11:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L05
M00_L12:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L04
; Total bytes of code 506
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       lea       r11d,[r8-80]
       test      r11d,r11d
       jl        short M00_L01
M00_L00:
       movsxd    rbx,r10d
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       ebx,[r10+20]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       ebx,[r10+40]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       ebx,[r10+60]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
       cmp       r10d,r11d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       lea       r11d,[r8-20]
M00_L03:
       cmp       r10d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L04:
       cmp       r10d,r8d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FFDB6597540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFDB663C030]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2FD59B96FB8
       call      qword ptr [7FFDB6637228]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       jmp       near ptr M00_L03
M00_L09:
       cmp       r8d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L11
M00_L10:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L11:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L05
M00_L12:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L04
; Total bytes of code 506
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       lea       r11d,[r8-80]
       test      r11d,r11d
       jl        short M00_L01
M00_L00:
       movsxd    rbx,r10d
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       ebx,[r10+20]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       ebx,[r10+40]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       ebx,[r10+60]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
       cmp       r10d,r11d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       lea       r11d,[r8-20]
M00_L03:
       cmp       r10d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L04:
       cmp       r10d,r8d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FFDB65774F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFDB661C018]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1EB77D56FB8
       call      qword ptr [7FFDB6617108]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       jmp       near ptr M00_L03
M00_L09:
       cmp       r8d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L11
M00_L10:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L11:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L05
M00_L12:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L04
; Total bytes of code 506
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L06
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L06
       mov       r8d,edx
       xor       r10d,r10d
       xor       r9d,r9d
       cmp       r8d,20
       jl        near ptr M00_L09
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r9,[rax+10]
       cmp       r8d,100
       jl        near ptr M00_L02
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       vxorps    ymm4,ymm4,ymm4
       lea       r11d,[r8-80]
       test      r11d,r11d
       jl        short M00_L01
M00_L00:
       movsxd    rbx,r10d
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm0,ymm5,ymm0
       lea       ebx,[r10+20]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm2,ymm5,ymm2
       lea       ebx,[r10+40]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm3,ymm5,ymm3
       lea       ebx,[r10+60]
       movsxd    rbx,ebx
       vmovups   ymm5,[r9+rbx]
       vpsadbw   ymm5,ymm5,ymm1
       vpaddq    ymm4,ymm5,ymm4
       add       r10d,80
       cmp       r10d,r11d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm2
       vpaddq    ymm2,ymm3,ymm4
       vpaddq    ymm0,ymm2,ymm0
M00_L02:
       lea       r11d,[r8-20]
M00_L03:
       cmp       r10d,r11d
       jle       near ptr M00_L08
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
M00_L04:
       cmp       r10d,r8d
       jl        near ptr M00_L12
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,edx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r9
       vdivsd    xmm0,xmm1,xmm0
       mov       r10,[rcx+90]
       vmovsd    qword ptr [r10+10],xmm0
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L06:
       call      qword ptr [7FFDB6587558]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFDB662C048]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2225F466FB8
       call      qword ptr [7FFDB6627120]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       movsxd    rbx,r10d
       vmovups   ymm2,[r9+rbx]
       vpsadbw   ymm2,ymm2,ymm1
       vpaddq    ymm0,ymm2,ymm0
       add       r10d,20
       jmp       near ptr M00_L03
M00_L09:
       cmp       r8d,10
       jl        near ptr M00_L04
       vxorps    xmm0,xmm0,xmm0
       lea       r9,[rax+10]
       jmp       short M00_L11
M00_L10:
       movsxd    r11,r10d
       vmovups   xmm1,[r9+r11]
       vxorps    xmm2,xmm2,xmm2
       vpsadbw   xmm1,xmm1,xmm2
       vpaddq    xmm0,xmm1,xmm0
       add       r10d,10
M00_L11:
       lea       r11d,[r8-10]
       cmp       r10d,r11d
       jle       short M00_L10
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r9,xmm0
       cmp       r10d,r8d
       jge       near ptr M00_L05
M00_L12:
       mov       r11d,r10d
       movzx     r11d,byte ptr [rax+r11+10]
       add       r9,r11
       inc       r10d
       jmp       near ptr M00_L04
; Total bytes of code 506
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Double_Enumerable()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6577C48]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6147E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6147A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB6577FC0]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB6577780]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E70B10
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB6577780]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70B20
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70B30
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70B28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70B38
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
       mov       r11,7FFDB5E70B38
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6577C78]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6137A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB657C000]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65777B0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E60AB0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65777B0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AC0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AD0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AC8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AD8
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
       mov       r11,7FFDB5E60AD8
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6577C90]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6137A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB657C018]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65777C8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E60B10
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65777C8]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60B20
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60B30
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60B28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60B38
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
       mov       r11,7FFDB5E60B38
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6597C90]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB659C018]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65977C8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65977C8]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC8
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
       mov       r11,7FFDB5E80AC8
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6587C60]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB6587FD8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB6587798]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB6587798]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC0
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
       mov       r11,7FFDB5E80AC0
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6577CC0]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6137E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6137A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB657C048]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65777F8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E60A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65777F8]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AA8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AB8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E60AC0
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
       mov       r11,7FFDB5E60AC0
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6587840]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB6587BB8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB6587378]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB6587378]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC0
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
       mov       r11,7FFDB5E80AC0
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
       mov       rcx,[rbx+1B8]
       call      qword ptr [7FFDB6557C60]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFDB6127E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6127A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB6557FD8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB6557798]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E50A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB6557798]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50AA8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50AB8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50AC0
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
       mov       r11,7FFDB5E50AC0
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rax,[rcx+1B8]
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB64FF858]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB6624AC8]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20407F36FB8
       call      qword ptr [7FFDB6624AE0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB64FFFC0]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB64FFD68]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB6578DF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB64FFFD8]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6584150]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB6578DFC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB64FFAF8]
M01_L02:
       mov       rcx,7FFDB6578E00
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB65840D8]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6584030]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6584120]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB64FFB28]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB6578E08
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E80770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB6578F10
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E80778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB6579018
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB64FFAF8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB6579020
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E80780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6584030]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB6579128
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB6579130
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E80790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6584030]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6584168]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB6579238
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E80788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6584030]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB64FFAB0]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB64FFB28]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB6579454
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB6579340
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB6579348
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E80798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB6579450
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB6597540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB663C030]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,218BFC46FB8
       call      qword ptr [7FFDB6637198]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597C90]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597A38]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65DF168
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB6597CA8]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6597E10]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65DF16C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977C8]
M01_L02:
       mov       rcx,7FFDB65DF170
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB6597D98]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597DE0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65977F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65DF178
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E80770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65DF280
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E80778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65DF388
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977C8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65DF390
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E80780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6597CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65DF498
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65DF4A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E80790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6597CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597E28]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65DF5A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E80788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6597780]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65977F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65DF7C4
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65DF6B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65DF6B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E80798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65DF7C0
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB6597528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB663C048]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1F881786FB8
       call      qword ptr [7FFDB6637258]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597C78]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597A20]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65DEC48
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB6597C90]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6597DF8]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65DEC4C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977B0]
M01_L02:
       mov       rcx,7FFDB65DEC50
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB6597D80]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597DC8]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65977E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65DEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E80770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65DED60
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E80778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65DEE68
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977B0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65DEE70
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E80780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6597CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65DEF78
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65DEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E80790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6597CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597E10]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65DF088
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E80788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6597768]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65977E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65DF2A4
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65DF190
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65DF198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E80798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65DF2A0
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB6577558]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB661C048]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1F21E036FB8
       call      qword ptr [7FFDB6617258]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB6577CA8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB6577A50]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65BF168
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB6577CC0]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6577E28]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65BF16C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777E0]
M01_L02:
       mov       rcx,7FFDB65BF170
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB6577DB0]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6577D08]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6577DF8]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB6577810]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65BF178
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E60770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65BF280
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E60778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65BF388
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777E0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65BF390
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E60780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6577D08]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65BF498
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65BF4A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E60790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6577D08]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577E40]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65BF5A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E60788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577D08]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6577798]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB6577810]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65BF7C4
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65BF6B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65BF6B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E60798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65BF7C0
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB6597510]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB664C030]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2210DF36FB8
       call      qword ptr [7FFDB6647120]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597C60]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597A08]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65EEBB8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6167E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB6597C78]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6597DE0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65EEBBC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6597798]
M01_L02:
       mov       rcx,7FFDB65EEBC0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB6597D68]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597DB0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65977C8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65EEBC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E90770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65EECD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E90778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65EEDD8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6597798]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65EEDE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E90780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6597CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65EEEE8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65EEEF0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E90790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6597CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597DF8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65EEFF8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E90788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6597750]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65977C8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65EF214
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65EF100
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65EF108
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E90798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65EF210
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB6577588]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB661C078]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,214D3B46FB8
       call      qword ptr [7FFDB6617300]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB6577CD8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB6577A80]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65BF168
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB6577CF0]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6577E58]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65BF16C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6577810]
M01_L02:
       mov       rcx,7FFDB65BF170
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB6577DE0]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6577D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6577E28]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB6577840]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65BF178
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E60770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65BF280
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E60778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65BF388
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6577810]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65BF390
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E60780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6577D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65BF498
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65BF4A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E60790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6577D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577E70]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65BF5A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E60788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB65777C8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB6577840]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65BF7C4
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65BF6B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65BF6B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E60798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65BF7C0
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB65A7540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB664C048]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,32974AE6FB8
       call      qword ptr [7FFDB6647258]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB65A7C90]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB65A7A38]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65EF168
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6167E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB65A7CA8]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB65A7E10]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65EF16C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65A77C8]
M01_L02:
       mov       rcx,7FFDB65EF170
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB65A7D98]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB65A7CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB65A7DE0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65A77F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65EF178
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E90770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65EF280
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E90778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65EF388
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65A77C8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65EF390
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E90780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB65A7CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65EF498
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65EF4A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E90790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB65A7CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB65A7E28]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65EF5A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E90788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB65A7CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB65A7780]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65A77F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65EF7C4
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65EF6B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65EF6B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E90798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65EF7C0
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
       mov       rsi,[rbx+1B8]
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
       xor       eax,eax
       lea       rdx,[rsi+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r8d,[rcx-10]
       test      r8d,r8d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       lea       r10d,[rax+4]
       movsxd    r10,r10d
       vaddpd    ymm1,ymm1,[rdx+r10*8]
       lea       r10d,[rax+8]
       movsxd    r10,r10d
       vaddpd    ymm2,ymm2,[rdx+r10*8]
       lea       r10d,[rax+0C]
       movsxd    r10,r10d
       vaddpd    ymm3,ymm3,[rdx+r10*8]
       add       eax,10
       cmp       eax,r8d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       vaddpd    ymm1,ymm2,ymm3
       vaddpd    ymm0,ymm1,ymm0
       lea       r8d,[rcx-4]
       cmp       eax,r8d
       jg        short M00_L03
M00_L02:
       movsxd    r10,eax
       vaddpd    ymm0,ymm0,[rdx+r10*8]
       add       eax,4
       cmp       eax,r8d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vpermilpd xmm2,xmm1,1
       vaddpd    xmm1,xmm2,xmm1
       vextractf128 xmm0,ymm0,1
       vpermilpd xmm2,xmm0,1
       vaddpd    xmm0,xmm2,xmm0
       vaddsd    xmm0,xmm1,xmm0
       cmp       eax,ecx
       jge       short M00_L05
       test      eax,eax
       jl        short M00_L08
M00_L04:
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,ecx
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
       mov       edx,eax
       vaddsd    xmm0,xmm0,qword ptr [rsi+rdx*8+10]
       inc       eax
       cmp       eax,ecx
       jl        short M00_L08
       jmp       short M00_L05
M00_L09:
       call      qword ptr [7FFDB65974C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFDB6647EA0]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,24D576A6FB8
       call      qword ptr [7FFDB6647150]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFDB6597C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFDB65979C0]
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L07
; Total bytes of code 436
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
       mov       rcx,7FFDB65EEBB8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6167E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB6597C30]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB6597D98]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65EEBBC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6597750]
M01_L02:
       mov       rcx,7FFDB65EEBC0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB6597D20]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB6597780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65EEBC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E90770
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65EECD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E90778
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65EEDD8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6597750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65EEDE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E90780
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFDB6597C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65EEEE8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65EEEF0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E90790
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFDB6597C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65EEFF8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E90788
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6597708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB6597780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65EF214
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65EF100
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65EF108
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E90798
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65EF210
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB656C618]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6127E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6127A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB656C780]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65677B0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E50B08
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50B10
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65677B0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50B18
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50B28
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50B20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E50B30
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
       mov       r11,7FFDB5E50B30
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB656C180]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6147E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6147A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB656C2E8]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65672D0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E70AA8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65672D0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AB8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AC8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AD0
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
       mov       r11,7FFDB5E70AD0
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB659C618]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB659C780]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65977B0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80B08
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80B10
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65977B0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80B18
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80B28
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80B20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80B30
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
       mov       r11,7FFDB5E80B30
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB659C630]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB659C798]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65977C8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65977C8]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC8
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
       mov       r11,7FFDB5E80AC8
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB658C600]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6147E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6147A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB658C768]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB6587798]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E70A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB6587798]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AA8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AB8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AC0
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
       mov       r11,7FFDB5E70AC0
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB659C660]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB659C7C8]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65977F8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65977F8]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC0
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
       mov       r11,7FFDB5E80AC0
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB658C618]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6157E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6157A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB658C780]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB65877B0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E80A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB65877B0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AA8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E80AC0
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
       mov       r11,7FFDB5E80AC0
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
       mov       rcx,[rbx+1C8]
       call      qword ptr [7FFDB657C600]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFDB6147E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFDB6147A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFDB657C768]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFDB6577798]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFDB5E70A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFDB6577798]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AA8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AB8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFDB5E70AC0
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
       mov       r11,7FFDB5E70AC0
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rax,[rcx+1C8]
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6597528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB663C018]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,21D75E06FB8
       call      qword ptr [7FFDB6637108]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB659C618]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65F7080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB659C678]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB659C6D8]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65F7084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977B0]
M01_L02:
       mov       rcx,7FFDB65F7088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB659C6C0]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597DC8]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65977E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65F7090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E807E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65F7198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E807E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65F72A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977B0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65F72A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E807F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB659C6A8]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65F73B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65F73B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E80800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB659C6A8]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597E10]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65F74C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E807F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6597768]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65977E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65F76DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65F75C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65F75D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E80808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65F76D8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6597450]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB6637F30]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,268AF316FB8
       call      qword ptr [7FFDB66370A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB659C540]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65F7080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB659C5A0]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB659C600]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65F7084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65976D8]
M01_L02:
       mov       rcx,7FFDB65F7088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB659C5E8]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597C00]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597CF0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB6597708]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65F7090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E807E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65F7198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E807E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65F72A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65976D8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65F72A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E807F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB659C5D0]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65F73B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65F73B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E80800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB659C5D0]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597D38]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65F74C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E807F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597C00]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6597690]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB6597708]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65F76DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65F75C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65F75D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E80808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65F76D8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6597588]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB663C078]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,254E89E6FB8
       call      qword ptr [7FFDB66371E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB659C678]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65F7890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB659C6D8]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB659C738]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65F7894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6597810]
M01_L02:
       mov       rcx,7FFDB65F7898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB659C720]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6597D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6597E28]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB6597840]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65F78A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E807E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65F79A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E807E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65F7AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6597810]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65F7AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E807F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB659C708]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65F7BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65F7BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E80800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB659C708]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597E70]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65F7CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E807F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6597D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB65977C8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB6597840]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65F7EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65F7DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65F7DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E80808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65F7EE8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB65A7588]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB664C078]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D6DAEC6FB8
       call      qword ptr [7FFDB6647168]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB65AC678]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB6607890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6167E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB65AC6D8]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB65AC738]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB6607894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65A7810]
M01_L02:
       mov       rcx,7FFDB6607898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB65AC720]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB65A7D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB65A7E28]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65A7840]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB66078A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E907E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB66079A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E907E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB6607AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65A7810]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB6607AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E907F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB65AC708]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB6607BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB6607BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E90800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB65AC708]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB65A7E70]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB6607CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E907F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB65A7D38]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB65A77C8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65A7840]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB6607EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB6607DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB6607DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E90808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB6607EE8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB65775A0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB661C018]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1A6D24F6FB8
       call      qword ptr [7FFDB6617180]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB657C690]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65D7890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB657C6F0]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB657C750]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65D7894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6577828]
M01_L02:
       mov       rcx,7FFDB65D7898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB657C738]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6577D50]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6577E40]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB6577858]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65D78A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E607E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65D79A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E607E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65D7AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6577828]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65D7AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E607F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB657C720]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65D7BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65D7BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E60800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB657C720]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577E88]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65D7CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E607F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577D50]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB65777E0]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB6577858]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65D7EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65D7DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65D7DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E60808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65D7EE8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6577540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB661C030]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23E4D986FB8
       call      qword ptr [7FFDB6617198]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB657C630]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65D7890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB657C690]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB657C6F0]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65D7894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777C8]
M01_L02:
       mov       rcx,7FFDB65D7898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB657C6D8]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6577CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6577DE0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65777F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65D78A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E607E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65D79A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E607E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65D7AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777C8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65D7AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E607F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB657C6C0]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65D7BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65D7BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E60800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB657C6C0]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577E28]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65D7CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E607F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6577780]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65777F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65D7EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65D7DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65D7DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E60808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65D7EE8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6577540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB6627F18]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,19490AA6FB8
       call      qword ptr [7FFDB66271B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB657C630]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65E7080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6147E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB657C690]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB657C6F0]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65E7084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777C8]
M01_L02:
       mov       rcx,7FFDB65E7088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB657C6D8]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6577CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6577DE0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65777F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65E7090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E707E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65E7198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E707E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65E72A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777C8]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65E72A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E707F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB657C6C0]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65E73B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65E73B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E70800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB657C6C0]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577E28]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65E74C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E707F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6577CF0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6577780]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65777F8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65E76DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65E75C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65E75D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E70808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65E76D8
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
       mov       rcx,[rbx+1C8]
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm0,ymm2,ymm0
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm2,[r8+r9*4]
       vmovaps   ymm3,ymm2
       vcvtps2pd ymm3,xmm3
       vextractf128 xmm2,ymm2,1
       vcvtps2pd ymm2,xmm2
       vaddpd    ymm2,ymm3,ymm2
       vaddpd    ymm1,ymm2,ymm1
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       vaddpd    ymm0,ymm0,ymm1
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm1,[r8+r9*4]
       vmovaps   ymm2,ymm1
       vcvtps2pd ymm2,xmm2
       vextractf128 xmm1,ymm1,1
       vcvtps2pd ymm1,xmm1
       vaddpd    ymm1,ymm2,ymm1
       vaddpd    ymm0,ymm1,ymm0
       add       edx,8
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
       jl        short M00_L07
M00_L04:
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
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
       mov       r8d,edx
       vcvtss2sd xmm1,xmm1,dword ptr [rcx+r8*4+10]
       vaddsd    xmm0,xmm1,xmm0
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6567528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB660C000]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,19F3AB66FB8
       call      qword ptr [7FFDB6607210]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB656C618]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vcvtsd2ss xmm6,xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 437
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
       mov       rcx,7FFDB65C7890
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6127E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB656C678]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB656C6D8]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65C7894
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65677B0]
M01_L02:
       mov       rcx,7FFDB65C7898
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFDB656C6C0]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFDB6567CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFDB6567DC8]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFDB65677E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFDB65C78A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFDB5E507E0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFDB65C79A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFDB5E507E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFDB65C7AB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65677B0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFDB65C7AB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFDB5E507F0
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFDB656C6A8]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFDB65C7BC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFDB65C7BC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFDB5E50800
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFDB656C6A8]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6567E10]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFDB65C7CD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFDB5E507F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFDB6567CD8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFDB6567768]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFDB65677E0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFDB65C7EEC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFDB65C7DD8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFDB65C7DE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFDB5E50808
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFDB65C7EE8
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6167E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6167A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB664C048]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB65A77B0]
       int       3
M00_L10:
       call      qword ptr [7FFDB60B7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61678D0]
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
       call      qword ptr [7FFDB664C060]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1FBF9C002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB672A0D0]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB65A77B0]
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
       call      qword ptr [7FFDB664C078]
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
       jmp       qword ptr [7FFDB5F45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6147E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6147A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB662C0A8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB65877C8]
       int       3
M00_L10:
       call      qword ptr [7FFDB6097198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61478D0]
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
       call      qword ptr [7FFDB662C0C0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,2160FC002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB670A218]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB65877C8]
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
       call      qword ptr [7FFDB662C0D8]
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
       jmp       qword ptr [7FFDB5F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6137E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6137A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB661C030]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB65677B0]
       int       3
M00_L10:
       call      qword ptr [7FFDB6087198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61378D0]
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
       call      qword ptr [7FFDB661C048]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,2976F0002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB66FA038]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB65677B0]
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
       call      qword ptr [7FFDB661C060]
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
       jmp       qword ptr [7FFDB5F15C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6157E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6157A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB6637EE8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB65977B0]
       int       3
M00_L10:
       call      qword ptr [7FFDB60A7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61578D0]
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
       call      qword ptr [7FFDB6637F00]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,151CE0002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB6715650]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB65977B0]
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
       call      qword ptr [7FFDB6637F18]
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
       jmp       qword ptr [7FFDB5F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6157E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6157A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB663C048]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB65977F8]
       int       3
M00_L10:
       call      qword ptr [7FFDB60A7198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61578D0]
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
       call      qword ptr [7FFDB663C060]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,240C00022A0
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB6718778]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB65977F8]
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
       call      qword ptr [7FFDB663C078]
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
       jmp       qword ptr [7FFDB5F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6147E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6147A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB66272B8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB6587780]
       int       3
M00_L10:
       call      qword ptr [7FFDB6097198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61478D0]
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
       call      qword ptr [7FFDB66272D0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1B7768002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB66786F8]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB6587780]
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
       call      qword ptr [7FFDB66272E8]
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
       jmp       qword ptr [7FFDB5F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB6137E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFDB6137A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB6617378]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFDB6577858]
       int       3
M00_L10:
       call      qword ptr [7FFDB6087198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFDB61378D0]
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
       call      qword ptr [7FFDB6617390]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFDB5F15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,28C084022A0
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFDB666AEA8]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFDB6577858]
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
       call      qword ptr [7FFDB66173A8]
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
       jmp       qword ptr [7FFDB5F15C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       mov       rsi,[rbx+1C0]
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
       call      qword ptr [7FFDB65677C8]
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
       call      qword ptr [7FFDB65677C8]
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
       call      qword ptr [7FFDB6137E58]
       int       3
M00_L13:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L15
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L14
       call      qword ptr [7FFDB6137A08]
       int       3
M00_L14:
       add       rcx,10
       mov       [rbp-68],rcx
       mov       [rbp-60],edx
       lea       rdx,[rbp-68]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFDB6617300]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L15:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L16:
       call      qword ptr [7FFDB6087198]
       int       3
M00_L17:
       mov       ecx,6
       call      qword ptr [7FFDB61378D0]
       int       3
M00_L18:
       mov       ecx,[rbp-50]
       call      qword ptr [7FFDB6617318]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       mov       rax,[rcx+1C0]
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6577558]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB661C078]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1D155446FB8
       call      qword ptr [7FFDB66171E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB6577498]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65CEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB657C330]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB657C360]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65CEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777E0]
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
       call      qword ptr [7FFDB657C378]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB657C390]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB657C3A8]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65CEB38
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
       mov       rcx,7FFDB65CEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65CEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65CEB44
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
       mov       rcx,7FFDB65CEB48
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
       mov       rdx,7FFDB65CEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E607A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65CEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E607A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65CED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777E0]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65CED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E607B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65CEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65CEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E607C0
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
       mov       rdx,7FFDB65CEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E607B8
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
       mov       rcx,7FFDB65CF19C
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
       mov       rcx,7FFDB65CF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65CF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E607C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65CF198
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6577570]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB661C090]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1DD237B6FB8
       call      qword ptr [7FFDB6617180]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB65774B0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65CEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB657C348]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB657C378]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65CEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777F8]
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
       call      qword ptr [7FFDB657C390]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB657C3A8]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB657C3C0]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65CEB38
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
       mov       rcx,7FFDB65CEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65CEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65CEB44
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
       mov       rcx,7FFDB65CEB48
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
       mov       rdx,7FFDB65CEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E607A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65CEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E607A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65CED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777F8]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65CED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E607B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65CEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65CEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E607C0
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
       mov       rdx,7FFDB65CEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E607B8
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
       mov       rcx,7FFDB65CF19C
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
       mov       rcx,7FFDB65CF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65CF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E607C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65CF198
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB65A7540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB664C060]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1D970C36FB8
       call      qword ptr [7FFDB66472E8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB65A7480]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65FEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6167E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB65AC318]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB65AC348]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65FEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65A77C8]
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
       call      qword ptr [7FFDB65AC360]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB65AC378]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB65AC390]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65FEB38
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
       mov       rcx,7FFDB65FEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65FEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65FEB44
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
       mov       rcx,7FFDB65FEB48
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
       mov       rdx,7FFDB65FEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E907A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65FEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E907A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65FED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65A77C8]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65FED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E907B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65FEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65FEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E907C0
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
       mov       rdx,7FFDB65FEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E907B8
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
       mov       rcx,7FFDB65FF19C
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
       mov       rcx,7FFDB65FF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65FF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E907C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65FF198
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6587528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB662C048]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,210F73B6FB8
       call      qword ptr [7FFDB66272D0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB6587468]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65DEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6147E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB658C300]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB658C330]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65DEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65877B0]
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
       call      qword ptr [7FFDB658C348]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB658C360]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB658C378]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65DEB38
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
       mov       rcx,7FFDB65DEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65DEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65DEB44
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
       mov       rcx,7FFDB65DEB48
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
       mov       rdx,7FFDB65DEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E707A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65DEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E707A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65DED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65877B0]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65DED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E707B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65DEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65DEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E707C0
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
       mov       rdx,7FFDB65DEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E707B8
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
       mov       rcx,7FFDB65DF19C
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
       mov       rcx,7FFDB65DF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65DF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E707C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65DF198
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6597540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB6637F18]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1AF86706FB8
       call      qword ptr [7FFDB66371C8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB6597480]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65EEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6157E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB659C318]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB659C348]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65EEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977C8]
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
       call      qword ptr [7FFDB659C360]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB659C378]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB659C390]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65EEB38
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
       mov       rcx,7FFDB65EEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65EEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65EEB44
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
       mov       rcx,7FFDB65EEB48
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
       mov       rdx,7FFDB65EEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E807A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65EEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E807A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65EED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65977C8]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65EED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E807B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65EEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65EEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E807C0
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
       mov       rdx,7FFDB65EEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E807B8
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
       mov       rcx,7FFDB65EF19C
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
       mov       rcx,7FFDB65EF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65EF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E807C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65EF198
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB65574F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB660C048]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,255543F6FB8
       call      qword ptr [7FFDB66072D0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB6557438]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65BDE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6127E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB655C2D0]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB655C300]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65BDE74
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6557780]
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
       call      qword ptr [7FFDB655C318]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB655C330]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB655C348]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65BDE78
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
       mov       rcx,7FFDB65BDE7C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65BDE80
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65BDE84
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
       mov       rcx,7FFDB65BDE88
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
       mov       rdx,7FFDB65BDE90
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E507A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65BDF98
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E507A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65BE0A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB6557780]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65BE0A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E507B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65BE1B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65BE1B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E507C0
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
       mov       rdx,7FFDB65BE2C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E507B8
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
       mov       rcx,7FFDB65BE4DC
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
       mov       rcx,7FFDB65BE3C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65BE3D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E507C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65BE4D8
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6577540]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB661C060]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1C60C696FB8
       call      qword ptr [7FFDB6617150]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB6577480]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65CEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6137E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB657C318]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB657C348]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65CEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777C8]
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
       call      qword ptr [7FFDB657C360]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB657C378]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB657C390]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65CEB38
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
       mov       rcx,7FFDB65CEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65CEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65CEB44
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
       mov       rcx,7FFDB65CEB48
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
       mov       rdx,7FFDB65CEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E607A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65CEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E607A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65CED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65777C8]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65CED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E607B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65CEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65CEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E607C0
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
       mov       rdx,7FFDB65CEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E607B8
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
       mov       rcx,7FFDB65CF19C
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
       mov       rcx,7FFDB65CF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65CF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E607C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65CF198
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
       sub       rsp,48
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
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
       xor       edx,edx
       lea       r8,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[rax-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       lea       r9d,[rdx+8]
       movsxd    r9,r9d
       vmovups   ymm6,[r8+r9*4]
       vmovaps   ymm7,ymm6
       vpmovsxdq ymm7,xmm7
       vextracti128 xmm6,ymm6,1
       vpmovsxdq ymm6,xmm6
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       vpaddq    ymm2,ymm7,ymm2
       vpaddq    ymm3,ymm6,ymm3
       add       edx,10
       cmp       edx,r10d
       jle       short M00_L00
M00_L01:
       lea       r10d,[rax-8]
       cmp       edx,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,edx
       vmovups   ymm4,[r8+r9*4]
       vmovaps   ymm5,ymm4
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm4,ymm4,1
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm5,ymm0
       vpaddq    ymm1,ymm4,ymm1
       add       edx,8
       cmp       edx,r10d
       jle       short M00_L02
M00_L03:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     r8,xmm0
       cmp       edx,eax
       jge       short M00_L05
       test      edx,edx
       jl        short M00_L07
       xchg      ax,ax
M00_L04:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,r8
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,eax
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,48
       pop       rbx
       pop       rsi
       ret
M00_L07:
       mov       r10d,edx
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,r8
       mov       r8,r10
       inc       edx
       cmp       edx,eax
       jl        short M00_L07
       jmp       short M00_L05
M00_L08:
       call      qword ptr [7FFDB6567528]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFDB660C030]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1C5B3016FB8
       call      qword ptr [7FFDB6607138]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFDB6567468]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
; Total bytes of code 469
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
       mov       rcx,7FFDB65BEB30
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFDB6127E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFDB656C300]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFDB656C330]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFDB65BEB34
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65677B0]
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
       call      qword ptr [7FFDB656C348]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFDB656C360]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFDB656C378]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFDB65BEB38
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
       mov       rcx,7FFDB65BEB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFDB65BEB40
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFDB65BEB44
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
       mov       rcx,7FFDB65BEB48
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
       mov       rdx,7FFDB65BEB50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFDB5E507A0
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFDB65BEC58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFDB5E507A8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFDB65BED60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFDB65677B0]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFDB65BED68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFDB5E507B0
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFDB65BEE70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFDB65BEE78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFDB5E507C0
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
       mov       rdx,7FFDB65BEF80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFDB5E507B8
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
       mov       rcx,7FFDB65BF19C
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
       mov       rcx,7FFDB65BF088
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFDB65BF090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFDB5E507C8
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFDB65BF198
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

