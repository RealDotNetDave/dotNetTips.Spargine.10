## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark.FastAverage_Byte_Enumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,23F6E001F40
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77C071E0]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,23F6E001F38
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE775C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,23F6E001F40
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
       call      qword ptr [7FFE77C072B8]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFE777EC6F0]
       int       3
M01_L08:
       mov       ecx,10
       call      qword ptr [7FFE777EC6F0]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77CBDAE8]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE77510BA8
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE77510BB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77C072B8]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE77510BB8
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
       mov       r11,7FFE77510BC8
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
       mov       r11,7FFE77510BC0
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
       mov       r11,7FFE77510BD0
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
       mov       r11,7FFE77510BD0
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
       call      qword ptr [7FFE77CB5308]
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
       mov       rcx,1562A401F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77BE7678]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1562A401F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE77596BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1562A401F60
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
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77BE7750]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77C87018]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE774E0A98
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE774E0AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77BE7750]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE774E0AA8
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
       mov       r11,7FFE774E0AB8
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
       mov       r11,7FFE774E0AB0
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
       mov       r11,7FFE774E0AC0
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
       mov       r11,7FFE774E0AC0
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
       call      qword ptr [7FFE77C86928]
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
       mov       rcx,1EE37001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77BF7228]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1EE37001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE775B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1EE37001F60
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77BF7300]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77CA7000]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE77500A90
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE77500A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77BF7300]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE77500AA0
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
       mov       r11,7FFE77500AB0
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
       mov       r11,7FFE77500AA8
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
       mov       r11,7FFE77500AB8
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
       mov       r11,7FFE77500AB8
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
       call      qword ptr [7FFE77CA6910]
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
       mov       rcx,201C6001F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77BF7678]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,201C6001F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE775A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,201C6001F60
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
       call      qword ptr [7FFE777C7E58]
       int       3
M01_L07:
       mov       ecx,10
       call      qword ptr [7FFE777C7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77BF7750]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77C97018]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE774F0A90
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE774F0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77BF7750]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE774F0AA0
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
       mov       r11,7FFE774F0AB0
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
       mov       r11,7FFE774F0AA8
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
       mov       r11,7FFE774F0AB8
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
       mov       r11,7FFE774F0AB8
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
       call      qword ptr [7FFE77C96928]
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
       mov       rcx,1A21C801F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77BE7120]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1A21C801F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE775B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1A21C801F60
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77BE71F8]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77BEFBE8]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE77500AF0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE77500AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77BE71F8]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE77500B00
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
       mov       r11,7FFE77500B10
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
       mov       r11,7FFE77500B08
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
       mov       r11,7FFE77500B18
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
       mov       r11,7FFE77500B18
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
       call      qword ptr [7FFE77C96340]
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
       mov       rcx,1FC34C01F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77C07648]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1FC34C01F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE775B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1FC34C01F60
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77C07720]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77CA40D8]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE77500AF0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE77500AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77C07720]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE77500B00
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
       mov       r11,7FFE77500B10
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
       mov       r11,7FFE77500B08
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
       mov       r11,7FFE77500B18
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
       mov       r11,7FFE77500B18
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
       call      qword ptr [7FFE77CA6940]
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
       mov       rcx,1F9ABC01F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77C17678]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1F9ABC01F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE775C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1F9ABC01F60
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
       call      qword ptr [7FFE777E7E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77C17750]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77CB4108]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE77510AF0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE77510AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77C17750]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE77510B00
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
       mov       r11,7FFE77510B10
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
       mov       r11,7FFE77510B08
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
       mov       r11,7FFE77510B18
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
       mov       r11,7FFE77510B18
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
       call      qword ptr [7FFE77CB6940]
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
       mov       rcx,1A741801F60
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FFE77BE7690]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int32>)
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
       mov       rdx,1A741801F58
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBenchmark+<>c.<FastAverage_Byte_Enumerable>b__9_0(Byte)
       call      qword ptr [7FFE77596BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1A741801F60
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
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L08:
       mov       eax,[rbp-54]
       mov       [rbp-58],eax
       call      qword ptr [7FFE77BE7768]
       int       3
M01_L09:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       near ptr M01_L00
M01_L10:
       mov       ecx,[rbp-58]
       call      qword ptr [7FFE77BEFE70]
       int       3
M01_L11:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       mov       edx,eax
       jmp       short M01_L05
M01_L12:
       mov       r11,7FFE774E0AF0
       call      qword ptr [r11]
       mov       rsi,rax
       mov       [rbp-68],rsi
       mov       rcx,[rsi]
       mov       rcx,rsi
       mov       r11,7FFE774E0AF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFE77BE7768]
       int       3
M01_L13:
       mov       rcx,rsi
       mov       r11,7FFE774E0B00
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
       mov       r11,7FFE774E0B10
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
       mov       r11,7FFE774E0B08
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
       mov       r11,7FFE774E0B18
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
       mov       r11,7FFE774E0B18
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
       call      qword ptr [7FFE77C86958]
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
       call      qword ptr [7FFE77C17480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L06
       call      qword ptr [7FFE77CB7FA8]
       mov       rbx,rax
M00_L06:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,3073FFE6FB8
       call      qword ptr [7FFE77CB70A8]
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
       call      qword ptr [7FFE77BF74F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L06
       call      qword ptr [7FFE77C9C000]
       mov       rbx,rax
M00_L06:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20B6D9D6FB8
       call      qword ptr [7FFE77C97210]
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
       call      qword ptr [7FFE77C07480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFE77CA7FA8]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2AB2CB26FB8
       call      qword ptr [7FFE77CA7120]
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
       call      qword ptr [7FFE77BE74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFE77C87FA8]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,194A5AE6FB8
       call      qword ptr [7FFE77C871B0]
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
       call      qword ptr [7FFE77BF74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFE77C97FA8]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20AB4306FB8
       call      qword ptr [7FFE77C970A8]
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
       call      qword ptr [7FFE77C06C28]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFE77CA7F18]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23D08BF6FB8
       call      qword ptr [7FFE77CA7030]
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
       call      qword ptr [7FFE77BE74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFE77C87FC0]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1FA46926FB8
       call      qword ptr [7FFE77C87258]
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
       call      qword ptr [7FFE77B4F7F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L07
       call      qword ptr [7FFE77C748B8]
       mov       rbx,rax
M00_L07:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,194DE806FB8
       call      qword ptr [7FFE77C748D0]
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
       call      qword ptr [7FFE77C17C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777E7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777E7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C17FA8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C17768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77510B08
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510B10
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C17768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510B18
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510B28
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510B20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510B30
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
       mov       r11,7FFE77510B30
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
       call      qword ptr [7FFE77BF77E0]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777D7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BF7B58]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BF7318]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77500B08
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500B10
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BF7318]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500B18
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500B28
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500B20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500B30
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
       mov       r11,7FFE77500B30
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
       call      qword ptr [7FFE77C27C30]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777F7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777F7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C27FA8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C27768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77520B08
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77520B10
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C27768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77520B18
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77520B28
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77520B20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77520B30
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
       mov       r11,7FFE77520B30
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
       call      qword ptr [7FFE77BE7C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777B7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BE7F90]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BE7750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE774E0A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BE7750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AA8
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AB8
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AC0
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
       mov       r11,7FFE774E0AC0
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
       call      qword ptr [7FFE77BF7BB8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777D7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BF7F30]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BF76F0]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77500A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BF76F0]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB8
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
       mov       r11,7FFE77500AB8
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
       call      qword ptr [7FFE77C077C8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777E7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777E7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C07B40]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C07300]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77510A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C07300]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AA0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AB0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AB8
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
       mov       r11,7FFE77510AB8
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
       call      qword ptr [7FFE77BF7C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777C7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777C7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BF7F90]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BF7750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE774F0A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BF7750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0AA0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0AB0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0AB8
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
       mov       r11,7FFE774F0AB8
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
       call      qword ptr [7FFE77C07C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777D7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C07F90]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C07750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77500A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C07750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA0
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB0
       call      qword ptr [r11]
       vaddsd    xmm0,xmm0,qword ptr [rbp-28]
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm0
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,rbx
       vmovsd    xmm0,qword ptr [rbp-28]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB8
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
       mov       r11,7FFE77500AB8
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
       call      qword ptr [7FFE77BD6BB0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77C878B8]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,27B463A6FB8
       call      qword ptr [7FFE77C86AD8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77BD7330]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77BD70D8]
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
       mov       rcx,7FFE77C18DF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777C7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BD7348]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BD74B0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C18DFC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BD6E68]
M01_L02:
       mov       rcx,7FFE77C18E00
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BD7438]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BD7390]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BD7480]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BD6E98]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C18E08
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE774F0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C18F10
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE774F0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C19018
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BD6E68]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C19020
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE774F0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77BD7390]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C19128
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C19130
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE774F0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77BD7390]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BD74C8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C19238
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE774F0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BD7390]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BD6E20]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BD6E98]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C19454
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C19340
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C19348
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE774F0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C19450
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
       call      qword ptr [7FFE77C274F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77CCC048]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2EBFDF96FB8
       call      qword ptr [7FFE77CC7258]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77C27C60]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77C27A08]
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
       mov       rcx,7FFE77C6EE20
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777F7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C27C78]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C27DE0]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C6EE24
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C27798]
M01_L02:
       mov       rcx,7FFE77C6EE28
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C27D68]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C27CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C27DB0]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C277C8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C6EE30
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE77520768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C6EF38
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE77520770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C6F040
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C27798]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C6F048
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE77520778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77C27CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C6F150
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C6F158
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE77520788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77C27CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C27DF8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C6F260
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE77520780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C27CC0]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C27750]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C277C8]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C6F47C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C6F368
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C6F370
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77520790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C6F478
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
       call      qword ptr [7FFE77BE74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77C87E70]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,250F8CF6FB8
       call      qword ptr [7FFE77C870A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77BE7C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77BE79C0]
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
       mov       rcx,7FFE77C2EE20
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777B7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BE7C30]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BE7D98]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C2EE24
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7750]
M01_L02:
       mov       rcx,7FFE77C2EE28
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BE7D20]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BE7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BE7D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BE7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C2EE30
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE774E0768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C2EF38
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE774E0770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C2F040
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C2F048
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE774E0778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77BE7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C2F150
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C2F158
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE774E0788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77BE7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C2F260
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE774E0780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BE7708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BE7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C2F47C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C2F368
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C2F370
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE774E0790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C2F478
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
       call      qword ptr [7FFE77C17480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77CB7FA8]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,283CE676FB8
       call      qword ptr [7FFE77CB70A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77C17BE8]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77C17990]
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
       mov       rcx,7FFE77C5EBB8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C17C00]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C17D68]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5EBBC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17720]
M01_L02:
       mov       rcx,7FFE77C5EBC0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C17CF0]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C17C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C17D38]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C17750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C5EBC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE77510768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C5ECD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE77510770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C5EDD8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17720]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C5EDE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE77510778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77C17C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C5EEE8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C5EEF0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE77510788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77C17C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17D80]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C5EFF8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE77510780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C176D8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C17750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C5F214
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C5F100
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C5F108
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C5F210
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
       call      qword ptr [7FFE77C174E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77CB7F90]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23468406FB8
       call      qword ptr [7FFE77CB7210]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77C17C48]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77C179F0]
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
       mov       rcx,7FFE77C5EBB8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C17C60]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C17DC8]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5EBBC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17780]
M01_L02:
       mov       rcx,7FFE77C5EBC0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C17D50]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C17CA8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C17D98]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C177B0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C5EBC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE77510768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C5ECD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE77510770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C5EDD8
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17780]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C5EDE0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE77510778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77C17CA8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C5EEE8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C5EEF0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE77510788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77C17CA8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17DE0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C5EFF8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE77510780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17CA8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C17738]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C177B0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C5F214
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C5F100
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C5F108
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C5F210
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
       call      qword ptr [7FFE77BF6B08]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77CB68E0]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1BE633F6FB8
       call      qword ptr [7FFE77CB58D8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77BF7288]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77BF7030]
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
       mov       rcx,7FFE77C48DF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777F7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BF72A0]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BF7408]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C48DFC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF6DC0]
M01_L02:
       mov       rcx,7FFE77C48E00
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BF7390]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BF72E8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BF73D8]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BF6DF0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C48E08
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE77520768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C48F10
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE77520770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C49018
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF6DC0]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C49020
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE77520778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77BF72E8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C49128
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C49130
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE77520788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77BF72E8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BF7420]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C49238
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE77520780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BF72E8]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BF6D78]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BF6DF0]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C49454
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C49340
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C49348
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77520790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C49450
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
       call      qword ptr [7FFE77C174B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77CB7E58]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2339B376FB8
       call      qword ptr [7FFE77CB7108]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77C17C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77C179C0]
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
       mov       rcx,7FFE77C5EC90
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C17C30]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C17D98]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5EC94
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L02:
       mov       rcx,7FFE77C5EC98
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C17D20]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C17D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C5ECA0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE77510768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C5EDA8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE77510770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C5EEB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C5EEB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE77510778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C5EFC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C5EFC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE77510788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C5F0D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE77510780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C17708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C5F2EC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C5F1D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C5F1E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C5F2E8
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
       call      qword ptr [7FFE77C174B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L10
       call      qword ptr [7FFE77CB7E58]
       mov       rbx,rax
M00_L10:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2FE778C6FB8
       call      qword ptr [7FFE77CB7108]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rcx,rsi
       call      qword ptr [7FFE77C17C18]; System.Linq.Enumerable.Average[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       jmp       near ptr M00_L06
M00_L12:
       mov       rcx,rsi
       call      qword ptr [7FFE77C179C0]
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
       mov       rcx,7FFE77C5EC90
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C17C30]; System.Linq.Enumerable.TryGetSpan[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>, System.ReadOnlySpan`1<Double> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C17D98]; System.ReadOnlySpan`1[[System.Double, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5EC94
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L02:
       mov       rcx,7FFE77C5EC98
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C17D20]; System.Linq.Enumerable.Sum[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Double>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C17D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C5ECA0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE77510768
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C5EDA8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE77510770
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C5EEB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C5EEB8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE77510778
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-0F0],xmm0
       vmovsd    xmm0,qword ptr [rbp-0F0]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C5EFC0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C5EFC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE77510788
       call      qword ptr [r11]
       vmovsd    qword ptr [rbp-100],xmm0
       vmovsd    xmm0,qword ptr [rbp-100]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C5F0D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE77510780
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C17708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C5F2EC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C5F1D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C5F1E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510790
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C5F2E8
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
       call      qword ptr [7FFE77BFC5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777C7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777C7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BFC720]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BF7750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE774F0B00
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BF7750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0B10
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0B20
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE774F0B28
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
       mov       r11,7FFE774F0B28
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
       call      qword ptr [7FFE77C0C1F8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777E7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777E7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C0C360]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C07348]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77510AA0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C07348]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AC0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AC8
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
       mov       r11,7FFE77510AC8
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
       call      qword ptr [7FFE77BEC5D0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777B7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BEC738]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BE7768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE774E0B00
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0B08
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BE7768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0B10
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0B20
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0B18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0B28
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
       mov       r11,7FFE774E0B28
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
       call      qword ptr [7FFE77C0C5D0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777D7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C0C738]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C07768]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77500A98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C07768]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB8
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AC0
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
       mov       r11,7FFE77500AC0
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
       call      qword ptr [7FFE77C0C1C8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777E7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777E7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C0C330]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C07318]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77510A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C07318]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77510AB8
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
       mov       r11,7FFE77510AB8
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
       call      qword ptr [7FFE77BEC600]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777B7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777B7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BEC768]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BE7798]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE774E0A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BE7798]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE774E0AB8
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
       mov       r11,7FFE774E0AB8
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
       call      qword ptr [7FFE77BFC1F8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777D7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77BFC360]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77BF7348]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77500A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77BF7348]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB8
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
       mov       r11,7FFE77500AB8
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
       call      qword ptr [7FFE77C0C5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M01_L03:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L05
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L04
       call      qword ptr [7FFE777D7A08]
       int       3
M01_L04:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFE77C0C720]
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L05:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L06:
       call      qword ptr [7FFE77C07750]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFE77500A90
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500A98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFE77C07750]
       int       3
M01_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    qword ptr [rbp-28],xmm0
       mov       ebx,1
       jmp       short M01_L10
M01_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB0
       call      qword ptr [r11]
       vcvtss2sd xmm0,xmm0,xmm0
       vmovsd    xmm1,qword ptr [rbp-28]
       vaddsd    xmm1,xmm1,xmm0
       inc       rbx
       vmovsd    qword ptr [rbp-28],xmm1
M01_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AA8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L09
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rbx
       vmovsd    xmm1,qword ptr [rbp-28]
       vdivsd    xmm0,xmm1,xmm0
       vmovsd    qword ptr [rbp-30],xmm0
       mov       rcx,[rbp-48]
       mov       r11,7FFE77500AB8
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
       mov       r11,7FFE77500AB8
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
       call      qword ptr [7FFE77C07078]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CB7FC0]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20FC2D36FB8
       call      qword ptr [7FFE77CB7258]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C0C1E0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C6C260
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C0C240]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C0C2A0]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C6C264
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07330]
M01_L02:
       mov       rcx,7FFE77C6C268
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C0C288]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C07858]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C07948]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C07360]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C6C270
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE775107D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C6C378
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE775107E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C6C480
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07330]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C6C488
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE775107E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77C0C270]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C6C590
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C6C598
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE775107F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77C0C270]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C07990]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C6C6A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE775107F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C07858]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C072E8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C07360]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C6C8BC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C6C7A8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C6C7B0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C6C8B8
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
       call      qword ptr [7FFE77BE7048]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C97F90]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,291E6306FB8
       call      qword ptr [7FFE77C971B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BEC1B0]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C4C260
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777C7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BEC210]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BEC270]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C4C264
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7300]
M01_L02:
       mov       rcx,7FFE77C4C268
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BEC258]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BE7828]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BE7918]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BE7330]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C4C270
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE774F07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C4C378
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE774F07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C4C480
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7300]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C4C488
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE774F07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77BEC240]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C4C590
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C4C598
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE774F07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77BEC240]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7960]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C4C6A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE774F07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7828]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BE72B8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BE7330]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C4C8BC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C4C7A8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C4C7B0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE774F0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C4C8B8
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
       call      qword ptr [7FFE77BF7480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C97A38]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2EEBD1F6FB8
       call      qword ptr [7FFE77C96B98]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BFC588]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C57080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777C7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BFC5E8]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BFC648]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C57084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF7720]
M01_L02:
       mov       rcx,7FFE77C57088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BFC630]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BF7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BF7D38]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BF7750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C57090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE774F07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C57198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE774F07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C572A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF7720]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C572A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE774F07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77BFC618]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C573B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C573B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE774F07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77BFC618]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BF7D80]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C574C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE774F07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BF7C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BF76D8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BF7750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C576DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C575C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C575D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE774F0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C576D8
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
       call      qword ptr [7FFE77C174B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CB7FA8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,17F81BC6FB8
       call      qword ptr [7FFE77CB70A8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C1C5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C77080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C1C618]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C1C678]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C77084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L02:
       mov       rcx,7FFE77C77088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C1C660]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C17D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C77090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE775107D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C77198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE775107E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C772A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C772A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE775107E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77C1C648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C773B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C773B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE775107F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77C1C648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C774C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE775107F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C17708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C776DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C775C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C775D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C776D8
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
       call      qword ptr [7FFE77BE6FA0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C97F18]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,282437E6FB8
       call      qword ptr [7FFE77C97018]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BEC108]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C39308
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777C7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BEC168]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BEC1C8]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C3930C
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7258]
M01_L02:
       mov       rcx,7FFE77C39310
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BEC1B0]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BE7780]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BE7870]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BE7288]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C39318
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE774F07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C39420
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE774F07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C39528
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7258]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C39530
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE774F07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77BEC198]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C39638
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C39640
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE774F07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77BEC198]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE78B8]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C39748
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE774F07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7780]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BE7210]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BE7288]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C39964
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C39850
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C39858
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE774F0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C39960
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
       call      qword ptr [7FFE77C174B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CB7FA8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2364D1D6FB8
       call      qword ptr [7FFE77CB7120]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C1C5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C77080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C1C618]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C1C678]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C77084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L02:
       mov       rcx,7FFE77C77088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C1C660]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C17D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C77090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE775107D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C77198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE775107E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C772A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C17750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C772A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE775107E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77C1C648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C773B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C773B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE775107F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77C1C648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C774C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE775107F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C17C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C17708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C17780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C776DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C775C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C775D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77510800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C776D8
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
       call      qword ptr [7FFE77C07480]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CA7FA8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23D321D6FB8
       call      qword ptr [7FFE77CA7240]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C0C588]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C67080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777D7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C0C5E8]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C0C648]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C67084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07720]
M01_L02:
       mov       rcx,7FFE77C67088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77C0C630]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77C07C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77C07D38]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77C07750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C67090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE775007D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C67198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE775007E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C672A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07720]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C672A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE775007E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77C0C618]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C673B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C673B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE775007F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77C0C618]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C07D80]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C674C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE775007F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77C07C48]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77C076D8]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77C07750]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C676DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C675C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C675D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE77500800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C676D8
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
       call      qword ptr [7FFE77BE74B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C87E58]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,302C4CD6FB8
       call      qword ptr [7FFE77C87090]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BEC5B8]; System.Linq.Enumerable.Average[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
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
       mov       rcx,7FFE77C47080
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777B7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BEC618]; System.Linq.Enumerable.TryGetSpan[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>, System.ReadOnlySpan`1<Single> ByRef)
       test      eax,eax
       je        near ptr M01_L03
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BEC678]; System.ReadOnlySpan`1[[System.Single, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C47084
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7750]
M01_L02:
       mov       rcx,7FFE77C47088
       call      CORINFO_HELP_COUNTPROFILE32
       vmovdqu   xmm0,xmmword ptr [rbp-48]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFE77BEC660]; System.Linq.Enumerable.Sum[[System.Single, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Single>)
       vmovsd    qword ptr [rbp-0C8],xmm0
       vmovsd    xmm0,qword ptr [rbp-0C8]
       call      qword ptr [7FFE77BE7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-78],xmm0
       mov       ecx,[rbp-40]
       call      qword ptr [7FFE77BE7D68]; System.Double.CreateChecked[[System.Int32, System.Private.CoreLib]](Int32)
       vmovsd    qword ptr [rbp-0D0],xmm0
       vmovsd    xmm1,qword ptr [rbp-0D0]
       vmovsd    xmm0,qword ptr [rbp-78]
       call      qword ptr [7FFE77BE7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       nop
       add       rsp,140
       pop       rbp
       ret
M01_L03:
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFE77C47090
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rcx,[rbp-0D8]
       mov       r11,7FFE774E07D8
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFE77C47198
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-88]
       mov       [rbp-0E0],rax
       mov       rcx,[rbp-0E0]
       mov       r11,7FFE774E07E0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L04
       mov       rcx,7FFE77C472A0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7750]
M01_L04:
       mov       rax,[rbp-50]
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE77C472A8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0E8],rax
       mov       rcx,[rbp-0E8]
       mov       r11,7FFE774E07E8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0EC],xmm0
       vmovss    xmm0,dword ptr [rbp-0EC]
       call      qword ptr [7FFE77BEC648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-58],xmm0
       mov       qword ptr [rbp-60],1
       jmp       near ptr M01_L06
M01_L05:
       mov       rcx,7FFE77C473B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-98],rax
       mov       rcx,[rbp-98]
       mov       rdx,7FFE77C473B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-98]
       mov       [rbp-0F8],rax
       mov       rcx,[rbp-0F8]
       mov       r11,7FFE774E07F8
       call      qword ptr [r11]
       vmovss    dword ptr [rbp-0FC],xmm0
       vmovss    xmm0,dword ptr [rbp-0FC]
       call      qword ptr [7FFE77BEC648]; System.Double.CreateChecked[[System.Single, System.Private.CoreLib]](Single)
       vmovsd    qword ptr [rbp-108],xmm0
       vmovsd    xmm1,qword ptr [rbp-108]
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7DB0]; System.Numerics.IAdditionOperators`3[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]].op_CheckedAddition(Double, Double)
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
       mov       rdx,7FFE77C474C0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A0]
       mov       [rbp-110],rax
       mov       rcx,[rbp-110]
       mov       r11,7FFE774E07F0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L05
       vmovsd    xmm0,qword ptr [rbp-58]
       call      qword ptr [7FFE77BE7C78]; System.Double.CreateChecked[[System.Double, System.Private.CoreLib]](Double)
       vmovsd    qword ptr [rbp-70],xmm0
       mov       rcx,[rbp-60]
       call      qword ptr [7FFE77BE7708]; System.Double.CreateChecked[[System.Int64, System.Private.CoreLib]](Int64)
       vmovsd    qword ptr [rbp-118],xmm0
       vmovsd    xmm1,qword ptr [rbp-118]
       vmovsd    xmm0,qword ptr [rbp-70]
       call      qword ptr [7FFE77BE7780]; System.Double.System.Numerics.IDivisionOperators<System.Double,System.Double,System.Double>.op_Division(Double, Double)
       vmovsd    qword ptr [rbp-68],xmm0
       call      M01_L08
       nop
       mov       rcx,7FFE77C476DC
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-68]
       add       rsp,140
       pop       rbp
       ret
M01_L08:
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L09
       mov       rcx,7FFE77C475C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0A8],rax
       mov       rcx,[rbp-0A8]
       mov       rdx,7FFE77C475D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0A8]
       mov       [rbp-120],rax
       mov       rcx,[rbp-120]
       mov       r11,7FFE774E0800
       call      qword ptr [r11]
M01_L09:
       mov       rcx,7FFE77C476D8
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
       call      qword ptr [7FFE777C7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777C7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77C878B8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77BE7060]
       int       3
M00_L10:
       call      qword ptr [7FFE77717198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777C78D0]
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
       call      qword ptr [7FFE77C878D0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE775A5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1C46E4002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77CDE148]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77BE7060]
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
       call      qword ptr [7FFE77C878E8]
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
       jmp       qword ptr [7FFE775A5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE777E7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777E7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77CBC018]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77C17780]
       int       3
M00_L10:
       call      qword ptr [7FFE77737198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777E78D0]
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
       call      qword ptr [7FFE77CBC030]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE775C5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E2EA4002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77D9A4F8]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77C17780]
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
       call      qword ptr [7FFE77CBC048]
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
       jmp       qword ptr [7FFE775C5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777D7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77C97510]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77BD6E50]
       int       3
M00_L10:
       call      qword ptr [7FFE77727198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777D78D0]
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
       call      qword ptr [7FFE77C97528]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE775B5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,2A58E0022A0
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77CEDA30]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77BD6E50]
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
       call      qword ptr [7FFE77C97540]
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
       jmp       qword ptr [7FFE775B5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE777B7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777B7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77C87EB8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77BE7768]
       int       3
M00_L10:
       call      qword ptr [7FFE77707198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777B78D0]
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
       call      qword ptr [7FFE77C87ED0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE77595728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,2EB010002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77D65710]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77BE7768]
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
       call      qword ptr [7FFE77C87EE8]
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
       jmp       qword ptr [7FFE77595C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE777C7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777C7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77C97FD8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77BF7768]
       int       3
M00_L10:
       call      qword ptr [7FFE77717198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777C78D0]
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
       call      qword ptr [7FFE77C9C000]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE775A5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,223EC4002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77D79568]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77BF7768]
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
       call      qword ptr [7FFE77C9C018]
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
       jmp       qword ptr [7FFE775A5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE777C7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777C7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77C973A8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77BF7750]
       int       3
M00_L10:
       call      qword ptr [7FFE77717198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777C78D0]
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
       call      qword ptr [7FFE77C973C0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE775A5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,17D1D4002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77CEB558]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77BF7750]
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
       call      qword ptr [7FFE77C973D8]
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
       jmp       qword ptr [7FFE775A5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE777D7E58]
       int       3
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFE777D7A08]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-50],rcx
       mov       [rbp-48],edx
       lea       rdx,[rbp-50]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77CA72B8]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFE77C07750]
       int       3
M00_L10:
       call      qword ptr [7FFE77727198]
       int       3
M00_L11:
       mov       ecx,6
       call      qword ptr [7FFE777D78D0]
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
       call      qword ptr [7FFE77CA72D0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L16
M00_L15:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFE775B5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20520C002A8
       mov       r14,[rax]
M00_L16:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L17
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFE77CFAB00]
       movsxd    rcx,eax
       mov       eax,1
       jmp       short M00_L19
M00_L17:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFE77C07750]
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
       call      qword ptr [7FFE77CA72E8]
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
       jmp       qword ptr [7FFE775B5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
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
       call      qword ptr [7FFE77BF7768]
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
       call      qword ptr [7FFE77BF7768]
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
       call      qword ptr [7FFE777C7E58]
       int       3
M00_L13:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L15
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L14
       call      qword ptr [7FFE777C7A08]
       int       3
M00_L14:
       add       rcx,10
       mov       [rbp-68],rcx
       mov       [rbp-60],edx
       lea       rdx,[rbp-68]
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE77C97270]
       mov       rax,[rbp-40]
       mov       r8d,[rbp-38]
       jmp       near ptr M00_L00
M00_L15:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L16:
       call      qword ptr [7FFE77717198]
       int       3
M00_L17:
       mov       ecx,6
       call      qword ptr [7FFE777C78D0]
       int       3
M00_L18:
       mov       ecx,[rbp-50]
       call      qword ptr [7FFE77C97288]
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
       call      qword ptr [7FFE77C074B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CA7FD8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,14A01B66FB8
       call      qword ptr [7FFE77CA70D8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C073F0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C5E0F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777D7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C0C2A0]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C0C2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5E0FC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07750]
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
       call      qword ptr [7FFE77C0C2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77C0C300]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77C0C318]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C5E100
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
       mov       rcx,7FFE77C5E104
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C5E108
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C5E10C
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
       mov       rcx,7FFE77C5E110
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
       mov       rdx,7FFE77C5E118
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE77500798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C5E220
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE775007A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C5E328
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07750]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C5E330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE775007A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C5E438
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C5E440
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE775007B8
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
       mov       rdx,7FFE77C5E548
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE775007B0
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
       mov       rcx,7FFE77C5E764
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
       mov       rcx,7FFE77C5E650
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C5E658
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE775007C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C5E760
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
       call      qword ptr [7FFE77BF74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C9C000]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1FE6E1C6FB8
       call      qword ptr [7FFE77C97288]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BF7408]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C4E0F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777C7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BFC2B8]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BFC2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C4E0FC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF7768]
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
       call      qword ptr [7FFE77BFC300]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77BFC318]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77BFC330]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C4E100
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
       mov       rcx,7FFE77C4E104
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C4E108
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C4E10C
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
       mov       rcx,7FFE77C4E110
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
       mov       rdx,7FFE77C4E118
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE774F0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C4E220
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE774F07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C4E328
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF7768]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C4E330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE774F07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C4E438
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C4E440
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE774F07B8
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
       mov       rdx,7FFE77C4E548
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE774F07B0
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
       mov       rcx,7FFE77C4E764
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
       mov       rcx,7FFE77C4E650
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C4E658
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE774F07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C4E760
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
       call      qword ptr [7FFE77C07498]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CAC000]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,21ABD596FB8
       call      qword ptr [7FFE77CA7168]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C073D8]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C5E0F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777D7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C0C288]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C0C2B8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5E0FC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07738]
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
       call      qword ptr [7FFE77C0C2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77C0C2E8]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77C0C300]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C5E100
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
       mov       rcx,7FFE77C5E104
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C5E108
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C5E10C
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
       mov       rcx,7FFE77C5E110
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
       mov       rdx,7FFE77C5E118
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE77500798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C5E220
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE775007A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C5E328
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07738]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C5E330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE775007A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C5E438
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C5E440
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE775007B8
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
       mov       rdx,7FFE77C5E548
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE775007B0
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
       mov       rcx,7FFE77C5E764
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
       mov       rcx,7FFE77C5E650
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C5E658
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE775007C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C5E760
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
       call      qword ptr [7FFE77C074C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CAC000]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,22A41BF6FB8
       call      qword ptr [7FFE77CA7168]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C07408]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C5E2C0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777D7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C0C2B8]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C0C2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C5E2C4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07768]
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
       call      qword ptr [7FFE77C0C300]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77C0C318]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77C0C330]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C5E2C8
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
       mov       rcx,7FFE77C5E2CC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C5E2D0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C5E2D4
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
       mov       rcx,7FFE77C5E2D8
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
       mov       rdx,7FFE77C5E2E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE77500798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C5E3E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE775007A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C5E4F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07768]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C5E4F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE775007A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C5E600
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C5E608
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE775007B8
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
       mov       rdx,7FFE77C5E710
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE775007B0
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
       mov       rcx,7FFE77C5E92C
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
       mov       rcx,7FFE77C5E818
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C5E820
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE775007C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C5E928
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
       call      qword ptr [7FFE77C274B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CC7FD8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,264AB8F6FB8
       call      qword ptr [7FFE77CC7270]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C273F0]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C7E0F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777F7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C2C2A0]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C2C2D0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C7E0FC
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C27750]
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
       call      qword ptr [7FFE77C2C2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77C2C300]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77C2C318]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C7E100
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
       mov       rcx,7FFE77C7E104
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C7E108
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C7E10C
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
       mov       rcx,7FFE77C7E110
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
       mov       rdx,7FFE77C7E118
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE77520798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C7E220
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE775207A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C7E328
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C27750]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C7E330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE775207A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C7E438
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C7E440
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE775207B8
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
       mov       rdx,7FFE77C7E548
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE775207B0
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
       mov       rcx,7FFE77C7E764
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
       mov       rcx,7FFE77C7E650
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C7E658
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE775207C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C7E760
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
       call      qword ptr [7FFE77C070D8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77CB7F90]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2CE0A126FB8
       call      qword ptr [7FFE77CB71B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77C07018]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C6A040
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777E7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77C07EB8]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77C07EE8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C6A044
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07378]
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
       call      qword ptr [7FFE77C07F00]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77C07F18]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77C07F30]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C6A048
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
       mov       rcx,7FFE77C6A04C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C6A050
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C6A054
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
       mov       rcx,7FFE77C6A058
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
       mov       rdx,7FFE77C6A060
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE77510798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C6A168
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE775107A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C6A270
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77C07378]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C6A278
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE775107A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C6A380
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C6A388
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE775107B8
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
       mov       rdx,7FFE77C6A490
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE775107B0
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
       mov       rcx,7FFE77C6A6AC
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
       mov       rcx,7FFE77C6A598
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C6A5A0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE775107C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C6A6A8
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
       call      qword ptr [7FFE77BF74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C97EB8]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1B16C3C6FB8
       call      qword ptr [7FFE77C970F0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BF7408]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C4E2C0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777C7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BFC2B8]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BFC2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C4E2C4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF7768]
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
       call      qword ptr [7FFE77BFC300]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77BFC318]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77BFC330]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C4E2C8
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
       mov       rcx,7FFE77C4E2CC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C4E2D0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C4E2D4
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
       mov       rcx,7FFE77C4E2D8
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
       mov       rdx,7FFE77C4E2E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE774F0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C4E3E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE774F07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C4E4F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BF7768]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C4E4F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE774F07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C4E600
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C4E608
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE774F07B8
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
       mov       rdx,7FFE77C4E710
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE774F07B0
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
       mov       rcx,7FFE77C4E92C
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
       mov       rcx,7FFE77C4E818
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C4E820
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE774F07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C4E928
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
       call      qword ptr [7FFE77BE74C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L09
       call      qword ptr [7FFE77C8C000]
       mov       rbx,rax
M00_L09:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1663F786FB8
       call      qword ptr [7FFE77C87288]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       call      qword ptr [7FFE77BE7408]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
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
       mov       rcx,7FFE77C3E2C0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FFE777B7E58]
M01_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE77BEC2B8]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M01_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE77BEC2E8]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M01_L02
       mov       rcx,7FFE77C3E2C4
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7768]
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
       call      qword ptr [7FFE77BEC300]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].Slice(Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FFE77BEC318]; System.Numerics.Vector`1[[System.Int32, System.Private.CoreLib]]..ctor(System.ReadOnlySpan`1<Int32>)
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FFE77BEC330]; System.Numerics.Vector.Widen(System.Numerics.Vector`1<Int32>, System.Numerics.Vector`1<Int64> ByRef, System.Numerics.Vector`1<Int64> ByRef)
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
       mov       rcx,7FFE77C3E2C8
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
       mov       rcx,7FFE77C3E2CC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M01_L03
M01_L06:
       mov       rcx,7FFE77C3E2D0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M01_L08
M01_L07:
       mov       rcx,7FFE77C3E2D4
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
       mov       rcx,7FFE77C3E2D8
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
       mov       rdx,7FFE77C3E2E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FFE774E0798
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FFE77C3E3E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FFE774E07A0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L11
       mov       rcx,7FFE77C3E4F0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFE77BE7768]
M01_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FFE77C3E4F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FFE774E07A8
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M01_L14
M01_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L13:
       mov       rcx,7FFE77C3E600
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FFE77C3E608
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FFE774E07B8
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
       mov       rdx,7FFE77C3E710
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FFE774E07B0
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
       mov       rcx,7FFE77C3E92C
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
       mov       rcx,7FFE77C3E818
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FFE77C3E820
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FFE774E07C0
       call      qword ptr [r11]
M01_L18:
       mov       rcx,7FFE77C3E928
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

