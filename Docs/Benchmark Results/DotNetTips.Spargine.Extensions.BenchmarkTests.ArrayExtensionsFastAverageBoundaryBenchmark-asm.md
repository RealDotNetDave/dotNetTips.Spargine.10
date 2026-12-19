## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark.ByteEnumerable()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       rcx,1C300001210
       mov       rdx,[rcx]
       test      rdx,rdx
       je        short M00_L01
M00_L00:
       mov       rcx,rsi
       call      qword ptr [7FF96A287F48]; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int64>)
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,1C300001208
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark+<>c.<ByteEnumerable>b__8_0(Byte)
       call      qword ptr [7FF969C06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1C300001210
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       jmp       short M00_L00
; Total bytes of code 137
```
```assembly
; System.Linq.Enumerable.Average[[System.Byte, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Int64, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Byte>, System.Func`2<Byte,Int64>)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L21
       test      rsi,rsi
       je        near ptr M01_L22
       mov       rcx,offset MT_System.Byte[]
       cmp       [rbx],rcx
       jne       near ptr M01_L24
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L19
       mov       r14,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L00:
       mov       [rbp-30],r14
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       rbx,rcx
       cmp       [r14],rbx
       jne       near ptr M01_L08
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       near ptr M01_L03
       mov       [r14+8],ecx
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       near ptr M01_L09
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       near ptr M01_L13
       movzx     edx,byte ptr [rcx+rax+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark+<>c.<ByteEnumerable>b__8_0(Byte)
       cmp       [rsi+18],rcx
       jne       near ptr M01_L11
       mov       edi,edx
M01_L01:
       mov       r14d,1
       mov       rcx,[rbp-30]
       cmp       [rcx],rbx
       jne       short M01_L05
M01_L02:
       mov       eax,[rcx+8]
       inc       eax
       cmp       eax,[rcx+0C]
       jae       short M01_L06
       mov       [rcx+8],eax
       mov       r11,7FF969B50BE8
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       add       rdi,rax
       jo        near ptr M01_L14
       inc       r14
       mov       rcx,[rbp-30]
       jmp       short M01_L02
M01_L03:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
M01_L04:
       call      qword ptr [7FF96A28C030]
       int       3
M01_L05:
       cmp       [rcx],rbx
       jne       short M01_L12
       mov       eax,[rcx+8]
       inc       eax
       cmp       eax,[rcx+0C]
       jb        near ptr M01_L15
M01_L06:
       mov       r11d,[rcx+0C]
       mov       [rcx+8],r11d
M01_L07:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rdi
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r14
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-28],xmm0
       jmp       near ptr M01_L17
M01_L08:
       mov       rcx,r14
       mov       r11,7FF969B50BD0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L10
       jmp       short M01_L04
M01_L09:
       mov       ecx,[r14+8]
       call      qword ptr [7FF96A33EAC0]
       int       3
M01_L10:
       mov       rcx,r14
       mov       r11,7FF969B50BD8
       call      qword ptr [r11]
       mov       edx,eax
M01_L11:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       mov       rdi,rax
       jmp       near ptr M01_L01
M01_L12:
       mov       r11,7FF969B50BE0
       call      qword ptr [r11]
       test      eax,eax
       mov       rcx,[rbp-30]
       jne       short M01_L16
       jmp       short M01_L07
M01_L13:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L14:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L15:
       mov       [rcx+8],eax
M01_L16:
       mov       r11,7FF969B50BE8
       call      qword ptr [r11]
       mov       edx,eax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       add       rax,rdi
       jo        short M01_L14
       mov       rdi,rax
       inc       r14
       mov       rcx,[rbp-30]
       jmp       near ptr M01_L05
M01_L17:
       cmp       [rcx],rbx
       jne       short M01_L25
M01_L18:
       vmovsd    xmm0,qword ptr [rbp-28]
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L19:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       rcx,r14
       test      byte ptr [7FF96A2BC838],1
       je        short M01_L23
M01_L20:
       mov       rcx,1C300001FD0
       mov       r14,[rcx]
       jmp       near ptr M01_L00
M01_L21:
       mov       ecx,11
       call      qword ptr [7FF969E2C6F0]
       int       3
M01_L22:
       mov       ecx,10
       call      qword ptr [7FF969E2C6F0]
       int       3
M01_L23:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       short M01_L20
M01_L24:
       mov       rcx,rbx
       mov       r11,7FF969B50BC8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M01_L00
M01_L25:
       mov       r11,7FF969B50BF0
       call      qword ptr [r11]
       jmp       short M01_L18
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M01_L26
       mov       rbx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       mov       rcx,[rbp-30]
       cmp       [rcx],rbx
       je        short M01_L26
       mov       r11,7FF969B50BF0
       call      qword ptr [r11]
M01_L26:
       nop
       add       rsp,28
       ret
; Total bytes of code 686
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark+<>c.<ByteEnumerable>b__8_0(Byte)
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
       call      qword ptr [7FF96A1EF780]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark.DoubleEnumerable()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B0]
       test      rax,rax
       jne       short M00_L02
       xor       edx,edx
       xor       r8d,r8d
M00_L00:
       test      r8d,r8d
       je        short M00_L03
       vxorps    xmm0,xmm0,xmm0
       xor       eax,eax
M00_L01:
       vaddsd    xmm0,xmm0,qword ptr [rdx+rax*8]
       add       eax,1
       jo        short M00_L05
       cmp       eax,r8d
       jl        short M00_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L02:
       lea       rdx,[rax+10]
       mov       r8d,[rax+8]
       jmp       short M00_L00
M00_L03:
       call      qword ptr [7FF96A2B6238]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L04
       call      qword ptr [7FF96A2BCD20]; DotNetTips.Spargine.Core.Properties.Resources.get_ErrorArgumentNull()
       mov       rbx,rax
M00_L04:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,25C9F110DD0
       call      qword ptr [7FF96A2BCD38]; System.ArgumentNullException..ctor(System.String, System.String)
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 169
```
```assembly
; DotNetTips.Spargine.Core.Properties.Resources.get_ErrorArgumentNull()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
;                 return ResourceManager.GetString("ErrorArgumentNull", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       call      qword ptr [7FF96A2BCCC0]; DotNetTips.Spargine.Core.Properties.Resources.get_ResourceManager()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       mov       rax,21C0A001EC0
       mov       r8,[rax]
       mov       rdx,25C9F111888
       mov       rax,[rbp-8]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+28]
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 74
```
```assembly
; System.ArgumentNullException..ctor(System.String, System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdx,r8
       test      rdx,rdx
       jne       short M02_L00
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FF9B4CAD9C8]
       mov       rdx,rax
M02_L00:
       mov       rcx,80131500E0434352
       mov       [rbx+68],rcx
       lea       rcx,[rbx+10]
       call      qword ptr [7FF9B4C98FE8]; CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+6C],80131501
       lea       rcx,[rbx+70]
       mov       rdx,rsi
       call      qword ptr [7FF9B4C98FE8]; CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+6C],80004003
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 97
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark.Int32Avx2Widen128()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       vmovaps   [rsp+20],xmm7
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L09
       mov       r8d,[rcx+8]
       test      r8d,r8d
       je        near ptr M00_L09
       cmp       r8d,40
       jl        near ptr M00_L07
       xor       eax,eax
       lea       rdx,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       lea       r10d,[r8-10]
       test      r10d,r10d
       jl        short M00_L01
M00_L00:
       movsxd    r9,eax
       vmovups   xmm4,[rdx+r9*4]
       lea       r9d,[rax+4]
       movsxd    r9,r9d
       vmovups   xmm5,[rdx+r9*4]
       lea       r9d,[rax+8]
       movsxd    r9,r9d
       vmovups   xmm6,[rdx+r9*4]
       lea       r9d,[rax+0C]
       movsxd    r9,r9d
       vmovups   xmm7,[rdx+r9*4]
       vpmovsxdq ymm4,xmm4
       vpaddq    ymm0,ymm4,ymm0
       vpmovsxdq ymm4,xmm5
       vpaddq    ymm1,ymm4,ymm1
       vpmovsxdq ymm4,xmm6
       vpaddq    ymm2,ymm4,ymm2
       vpmovsxdq ymm4,xmm7
       vpaddq    ymm3,ymm4,ymm3
       add       eax,10
       cmp       eax,r10d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       vpaddq    ymm1,ymm2,ymm3
       vpaddq    ymm0,ymm1,ymm0
       lea       r10d,[r8-4]
       cmp       eax,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,eax
       vpmovsxdq ymm1,xmmword ptr [rdx+r9*4]
       vpaddq    ymm0,ymm1,ymm0
       add       eax,4
       cmp       eax,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rdx,xmm0
       cmp       eax,r8d
       jge       short M00_L05
       test      eax,eax
       jl        near ptr M00_L14
M00_L04:
       mov       r10d,eax
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       rdx,r10
       inc       eax
       cmp       eax,r8d
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rdx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+30]
       vmovaps   xmm7,[rsp+20]
       add       rsp,40
       pop       rbx
       ret
M00_L07:
       add       rcx,10
       xor       eax,eax
       xor       edx,edx
M00_L08:
       add       eax,[rcx+rdx*4]
       jo        short M00_L15
       add       edx,1
       jo        short M00_L15
       cmp       edx,r8d
       jl        short M00_L08
       cdq
       idiv      r8d
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,eax
       jmp       short M00_L06
M00_L09:
       mov       rax,rcx
       test      rax,rax
       je        short M00_L10
       mov       r8d,[rax+8]
       test      r8d,r8d
       jne       short M00_L11
M00_L10:
       call      qword ptr [7FF96A287DF8]; DotNetTips.Spargine.Extensions.ArrayExtensions.ValidateAverageArrayArgument[[System.Int32, System.Private.CoreLib]](Int32[])
M00_L11:
       cmp       dword ptr [rax+8],40
       jge       short M00_L13
       mov       rcx,rax
       call      qword ptr [7FF96A287E10]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
M00_L12:
       jmp       short M00_L06
M00_L13:
       mov       rcx,rax
       call      qword ptr [7FF96A287E28]
       vmovaps   xmm6,xmm0
       jmp       short M00_L12
M00_L14:
       mov       r10d,eax
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,rdx
       mov       rdx,r10
       inc       eax
       cmp       eax,r8d
       jl        short M00_L14
       jmp       near ptr M00_L05
M00_L15:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 466
```
```assembly
; DotNetTips.Spargine.Extensions.ArrayExtensions.ValidateAverageArrayArgument[[System.Int32, System.Private.CoreLib]](Int32[])
; 		return array.ArgumentItemsExists();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       mov       rdx,3329A4F0008
       mov       r8,3329A4F6FB8
       call      qword ptr [7FF96A28CE58]; DotNetTips.Spargine.Core.Validator.ArgumentItemsExists[[System.Int32, System.Private.CoreLib]](Int32[], System.String, System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 51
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
M02_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M02_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M02_L01
       mov       rcx,7FF96A2CB930
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF969E27E58]
M02_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF96A287E88]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M02_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF96A2879C0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M02_L02
       mov       rcx,7FF96A2CB934
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF96A2876F0]
M02_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M02_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M02_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M02_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M02_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF96A287EB8]
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF96A287ED0]
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF96A287EE8]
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
       jle       short M02_L05
       mov       rcx,7FF96A2CB938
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
       jmp       short M02_L08
M02_L05:
       mov       rcx,7FF96A2CB93C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M02_L03
M02_L06:
       mov       rcx,7FF96A2CB940
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M02_L08
M02_L07:
       mov       rcx,7FF96A2CB944
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M02_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M02_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M02_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M02_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M02_L07
       mov       rcx,7FF96A2CB948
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
M02_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF96A2CB950
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF969B50748
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF96A2CBA58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF969B50750
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L11
       mov       rcx,7FF96A2CBB60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF96A2876F0]
M02_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF96A2CBB68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF969B50758
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M02_L14
M02_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L13:
       mov       rcx,7FF96A2CBC70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF96A2CBC78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF969B50768
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M02_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M02_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M02_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M02_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF96A2CBD80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF969B50760
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M02_L17
       nop
       mov       rcx,7FF96A2CBF9C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M02_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M02_L18
       mov       rcx,7FF96A2CBE88
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF96A2CBE90
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF969B50770
       call      qword ptr [r11]
M02_L18:
       mov       rcx,7FF96A2CBF98
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark.Int32Enumerable()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        short M00_L02
       lea       rdx,[rax+10]
       mov       r8d,[rax+8]
M00_L00:
       test      r8d,r8d
       je        short M00_L03
       xor       eax,eax
       xor       r10d,r10d
M00_L01:
       add       eax,[rdx+r10*4]
       jo        short M00_L05
       add       r10d,1
       jo        short M00_L05
       cmp       r10d,r8d
       jl        short M00_L01
       cdq
       idiv      r8d
       mov       rcx,[rcx+90]
       mov       [rcx+38],eax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L02:
       xor       edx,edx
       xor       r8d,r8d
       jmp       short M00_L00
M00_L03:
       call      qword ptr [7FF96A295968]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L04
       call      qword ptr [7FF96A29CD08]; DotNetTips.Spargine.Core.Properties.Resources.get_ErrorArgumentNull()
       mov       rbx,rax
M00_L04:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,26B6FE00DD0
       call      qword ptr [7FF96A29CD20]; System.ArgumentNullException..ctor(System.String, System.String)
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 159
```
```assembly
; DotNetTips.Spargine.Core.Properties.Resources.get_ErrorArgumentNull()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
;                 return ResourceManager.GetString("ErrorArgumentNull", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       call      qword ptr [7FF96A29CCA8]; DotNetTips.Spargine.Core.Properties.Resources.get_ResourceManager()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       mov       rax,22ADB001EC0
       mov       r8,[rax]
       mov       rdx,26B6FE01888
       mov       rax,[rbp-8]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+28]
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 74
```
```assembly
; System.ArgumentNullException..ctor(System.String, System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdx,r8
       test      rdx,rdx
       jne       short M02_L00
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FF9B4CAD9C8]
       mov       rdx,rax
M02_L00:
       mov       rcx,80131500E0434352
       mov       [rbx+68],rcx
       lea       rcx,[rbx+10]
       call      qword ptr [7FF9B4C98FE8]; CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+6C],80131501
       lea       rcx,[rbx+70]
       mov       rdx,rsi
       call      qword ptr [7FF9B4C98FE8]; CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+6C],80004003
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 97
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark.Int32TwoAccumulators()
       push      rbx
       sub       rsp,30
       vmovaps   [rsp+20],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L09
       mov       r8d,[rcx+8]
       test      r8d,r8d
       je        near ptr M00_L09
       cmp       r8d,40
       jl        near ptr M00_L07
       xor       eax,eax
       lea       rdx,[rcx+10]
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       lea       r10d,[r8-10]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax]
M00_L00:
       movsxd    r9,eax
       lea       r11d,[rax+8]
       movsxd    r11,r11d
       vmovups   ymm2,[rdx+r9*4]
       vmovups   ymm3,[rdx+r11*4]
       vmovaps   ymm4,ymm2
       vpmovsxdq ymm4,xmm4
       vextracti128 xmm2,ymm2,1
       vpmovsxdq ymm2,xmm2
       vmovaps   ymm5,ymm3
       vpmovsxdq ymm5,xmm5
       vextracti128 xmm3,ymm3,1
       vpmovsxdq ymm3,xmm3
       vpaddq    ymm2,ymm4,ymm2
       vpaddq    ymm0,ymm2,ymm0
       vpaddq    ymm2,ymm5,ymm3
       vpaddq    ymm1,ymm2,ymm1
       add       eax,10
       cmp       eax,r10d
       jle       short M00_L00
M00_L01:
       vpaddq    ymm0,ymm0,ymm1
       lea       r10d,[r8-8]
       cmp       eax,r10d
       jg        short M00_L03
M00_L02:
       movsxd    r9,eax
       vmovups   ymm1,[rdx+r9*4]
       vmovaps   ymm2,ymm1
       vpmovsxdq ymm2,xmm2
       vextracti128 xmm1,ymm1,1
       vpmovsxdq ymm1,xmm1
       vpaddq    ymm1,ymm2,ymm1
       vpaddq    ymm0,ymm1,ymm0
       add       eax,8
       cmp       eax,r10d
       jle       short M00_L02
M00_L03:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddq    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddq    xmm0,xmm1,xmm0
       vmovq     rdx,xmm0
       cmp       eax,r8d
       jge       short M00_L05
       test      eax,eax
       jl        near ptr M00_L14
M00_L04:
       mov       r10d,eax
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       rdx,r10
       inc       eax
       cmp       eax,r8d
       jl        short M00_L04
M00_L05:
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,rdx
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,r8d
       vdivsd    xmm6,xmm0,xmm1
M00_L06:
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm6
       vzeroupper
       vmovaps   xmm6,[rsp+20]
       add       rsp,30
       pop       rbx
       ret
M00_L07:
       add       rcx,10
       xor       eax,eax
       xor       edx,edx
M00_L08:
       add       eax,[rcx+rdx*4]
       jo        short M00_L15
       add       edx,1
       jo        short M00_L15
       cmp       edx,r8d
       jl        short M00_L08
       cdq
       idiv      r8d
       vxorps    xmm6,xmm6,xmm6
       vcvtsi2sd xmm6,xmm6,eax
       jmp       short M00_L06
M00_L09:
       mov       rax,rcx
       test      rax,rax
       je        short M00_L10
       mov       r8d,[rax+8]
       test      r8d,r8d
       jne       short M00_L11
M00_L10:
       call      qword ptr [7FF96A297DF8]; DotNetTips.Spargine.Extensions.ArrayExtensions.ValidateAverageArrayArgument[[System.Int32, System.Private.CoreLib]](Int32[])
M00_L11:
       cmp       dword ptr [rax+8],40
       jge       short M00_L13
       mov       rcx,rax
       call      qword ptr [7FF96A297E10]; System.Linq.Enumerable.Average(System.Collections.Generic.IEnumerable`1<Int32>)
       vmovaps   xmm6,xmm0
M00_L12:
       jmp       short M00_L06
M00_L13:
       mov       rcx,rax
       call      qword ptr [7FF96A297E28]
       vmovaps   xmm6,xmm0
       jmp       short M00_L12
M00_L14:
       mov       r10d,eax
       movsxd    r10,dword ptr [rcx+r10*4+10]
       add       r10,rdx
       mov       rdx,r10
       inc       eax
       cmp       eax,r8d
       jl        short M00_L14
       jmp       near ptr M00_L05
M00_L15:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 460
```
```assembly
; DotNetTips.Spargine.Extensions.ArrayExtensions.ValidateAverageArrayArgument[[System.Int32, System.Private.CoreLib]](Int32[])
; 		return array.ArgumentItemsExists();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       mov       rdx,2A9FB850008
       mov       r8,2A9FB856FB8
       call      qword ptr [7FF96A29CE58]; DotNetTips.Spargine.Core.Validator.ArgumentItemsExists[[System.Int32, System.Private.CoreLib]](Int32[], System.String, System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 51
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
M02_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M02_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-168],3E8
       cmp       qword ptr [rbp+10],0
       jne       short M02_L01
       mov       rcx,7FF96A2CB930
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,11
       call      qword ptr [7FF969E37E58]
M02_L01:
       lea       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FF96A297E88]; System.Linq.Enumerable.TryGetSpan[[System.Int32, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Int32>, System.ReadOnlySpan`1<Int32> ByRef)
       test      eax,eax
       je        near ptr M02_L10
       lea       rcx,[rbp-48]
       call      qword ptr [7FF96A2979C0]; System.ReadOnlySpan`1[[System.Int32, System.Private.CoreLib]].get_IsEmpty()
       test      eax,eax
       je        short M02_L02
       mov       rcx,7FF96A2CB934
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF96A2976F0]
M02_L02:
       xor       eax,eax
       mov       [rbp-50],rax
       xor       eax,eax
       mov       [rbp-54],eax
       cmp       dword ptr [rbp-40],8
       jl        near ptr M02_L06
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-90],ymm0
M02_L03:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M02_L04
       lea       rcx,[rbp-168]
       mov       edx,47
       call      CORINFO_HELP_PATCHPOINT
M02_L04:
       vxorps    ymm0,ymm0,ymm0
       vmovups   [rbp-110],ymm0
       lea       rdx,[rbp-120]
       lea       rcx,[rbp-48]
       mov       r8d,[rbp-54]
       call      qword ptr [7FF96A297EB8]
       vmovdqu   xmm0,xmmword ptr [rbp-120]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-110]
       call      qword ptr [7FF96A297ED0]
       vmovups   ymm0,[rbp-110]
       vmovups   [rbp-1B0],ymm0
       lea       rcx,[rbp-1B0]
       lea       r8,[rbp-0D0]
       lea       rdx,[rbp-0B0]
       call      qword ptr [7FF96A297EE8]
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
       jle       short M02_L05
       mov       rcx,7FF96A2CB938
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
       jmp       short M02_L08
M02_L05:
       mov       rcx,7FF96A2CB93C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M02_L03
M02_L06:
       mov       rcx,7FF96A2CB940
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M02_L08
M02_L07:
       mov       rcx,7FF96A2CB944
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-40]
       cmp       [rbp-54],eax
       jae       near ptr M02_L16
       mov       eax,[rbp-54]
       mov       rcx,[rbp-48]
       movsxd    rax,dword ptr [rcx+rax*4]
       add       rax,[rbp-50]
       mov       [rbp-50],rax
       mov       eax,[rbp-54]
       inc       eax
       mov       [rbp-54],eax
M02_L08:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M02_L09
       lea       rcx,[rbp-168]
       mov       edx,0A3
       call      CORINFO_HELP_PATCHPOINT
M02_L09:
       mov       eax,[rbp-54]
       cmp       eax,[rbp-40]
       jb        short M02_L07
       mov       rcx,7FF96A2CB948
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
M02_L10:
       mov       rax,[rbp+10]
       mov       [rbp-138],rax
       mov       rcx,[rbp-138]
       mov       rdx,7FF96A2CB950
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-138]
       mov       [rbp-1B8],rax
       mov       rcx,[rbp-1B8]
       mov       r11,7FF969B60748
       call      qword ptr [r11]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       [rbp-140],rax
       mov       rcx,[rbp-140]
       mov       rdx,7FF96A2CBA58
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-140]
       mov       [rbp-1C0],rax
       mov       rcx,[rbp-1C0]
       mov       r11,7FF969B60750
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L11
       mov       rcx,7FF96A2CBB60
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FF96A2976F0]
M02_L11:
       mov       rax,[rbp-0D8]
       mov       [rbp-148],rax
       mov       rcx,[rbp-148]
       mov       rdx,7FF96A2CBB68
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-1C8],rax
       mov       rcx,[rbp-1C8]
       mov       r11,7FF969B60758
       call      qword ptr [r11]
       cdqe
       mov       [rbp-0E0],rax
       mov       qword ptr [rbp-0E8],1
       jmp       near ptr M02_L14
M02_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L13:
       mov       rcx,7FF96A2CBC70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-150],rax
       mov       rcx,[rbp-150]
       mov       rdx,7FF96A2CBC78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-150]
       mov       [rbp-1D0],rax
       mov       rcx,[rbp-1D0]
       mov       r11,7FF969B60768
       call      qword ptr [r11]
       cdqe
       add       rax,[rbp-0E0]
       jo        short M02_L12
       mov       [rbp-0E0],rax
       mov       rax,[rbp-0E8]
       inc       rax
       mov       [rbp-0E8],rax
M02_L14:
       mov       eax,[rbp-168]
       dec       eax
       mov       [rbp-168],eax
       cmp       dword ptr [rbp-168],0
       jg        short M02_L15
       lea       rcx,[rbp-168]
       mov       edx,0F3
       call      CORINFO_HELP_PATCHPOINT
M02_L15:
       mov       rax,[rbp-0D8]
       mov       [rbp-158],rax
       mov       rcx,[rbp-158]
       mov       rdx,7FF96A2CBD80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-158]
       mov       [rbp-1D8],rax
       mov       rcx,[rbp-1D8]
       mov       r11,7FF969B60760
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L13
       vxorps    xmm0,xmm0,xmm0
       vcvtsi2sd xmm0,xmm0,qword ptr [rbp-0E0]
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2sd xmm1,xmm1,qword ptr [rbp-0E8]
       vdivsd    xmm0,xmm0,xmm1
       vmovsd    qword ptr [rbp-0F0],xmm0
       call      M02_L17
       nop
       mov       rcx,7FF96A2CBF9C
       call      CORINFO_HELP_COUNTPROFILE32
       vmovsd    xmm0,qword ptr [rbp-0F0]
       vzeroupper
       add       rsp,200
       pop       rbp
       ret
M02_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L17:
       sub       rsp,28
       cmp       qword ptr [rbp-0D8],0
       je        short M02_L18
       mov       rcx,7FF96A2CBE88
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-160],rax
       mov       rcx,[rbp-160]
       mov       rdx,7FF96A2CBE90
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-160]
       mov       [rbp-1E0],rax
       mov       rcx,[rbp-1E0]
       mov       r11,7FF969B60770
       call      qword ptr [r11]
M02_L18:
       mov       rcx,7FF96A2CBF98
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 1421
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastAverageBoundaryBenchmark.SingleEnumerable()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       jne       short M00_L02
       xor       edx,edx
       xor       r8d,r8d
M00_L00:
       test      r8d,r8d
       je        short M00_L03
       vxorps    xmm0,xmm0,xmm0
       xor       eax,eax
M00_L01:
       vaddss    xmm0,xmm0,dword ptr [rdx+rax*4]
       add       eax,1
       jo        short M00_L05
       cmp       eax,r8d
       jl        short M00_L01
       vxorps    xmm1,xmm1,xmm1
       vcvtsi2ss xmm1,xmm1,r8d
       vdivss    xmm0,xmm0,xmm1
       mov       rax,[rcx+90]
       vmovss    dword ptr [rax+40],xmm0
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L02:
       lea       rdx,[rax+10]
       mov       r8d,[rax+8]
       jmp       short M00_L00
M00_L03:
       call      qword ptr [7FF96A296298]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L04
       call      qword ptr [7FF96A29CD50]; DotNetTips.Spargine.Core.Properties.Resources.get_ErrorArgumentNull()
       mov       rbx,rax
M00_L04:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2466CAE0DD0
       call      qword ptr [7FF96A29CD68]; System.ArgumentNullException..ctor(System.String, System.String)
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 169
```
```assembly
; DotNetTips.Spargine.Core.Properties.Resources.get_ErrorArgumentNull()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
;                 return ResourceManager.GetString("ErrorArgumentNull", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       call      qword ptr [7FF96A29CCF0]; DotNetTips.Spargine.Core.Properties.Resources.get_ResourceManager()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       mov       rax,205D7C01EC0
       mov       r8,[rax]
       mov       rdx,2466CAE1888
       mov       rax,[rbp-8]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+28]
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 74
```
```assembly
; System.ArgumentNullException..ctor(System.String, System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdx,r8
       test      rdx,rdx
       jne       short M02_L00
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FF9B4CAD9C8]
       mov       rdx,rax
M02_L00:
       mov       rcx,80131500E0434352
       mov       [rbx+68],rcx
       lea       rcx,[rbx+10]
       call      qword ptr [7FF9B4C98FE8]; CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+6C],80131501
       lea       rcx,[rbx+70]
       mov       rdx,rsi
       call      qword ptr [7FF9B4C98FE8]; CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+6C],80004003
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 97
```

