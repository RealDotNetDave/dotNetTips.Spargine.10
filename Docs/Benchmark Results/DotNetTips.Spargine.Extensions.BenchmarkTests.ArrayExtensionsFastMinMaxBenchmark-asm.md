## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L09
       cmp       r8d,10
       jl        near ptr M00_L10
       cmp       r8d,20
       jl        near ptr M00_L13
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        near ptr M00_L18
M00_L01:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
M00_L02:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jl        short M00_L05
M00_L03:
       inc       eax
       cmp       eax,20
       jl        short M00_L02
M00_L04:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB9658C930]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96635278]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L05:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
       jmp       short M00_L03
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFB9615C2A0]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9638D6E0]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFB9658C5B8]
       int       3
M00_L10:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L04
M00_L11:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L12
       movzx     edi,byte ptr [rax+rcx]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L04
M00_L13:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminub   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L04
M00_L16:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L17
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L17:
       inc       eax
       cmp       eax,10
       jl        short M00_L16
       jmp       near ptr M00_L04
M00_L18:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L18
       jmp       near ptr M00_L01
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9663FA50]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20BC6800318
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB967644A8]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB9658C5B8]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L04
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9663FA68]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB9615C6F0]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 741
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L06
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L10
       cmp       r8d,10
       jl        near ptr M01_L11
       cmp       r8d,20
       jl        near ptr M01_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        near ptr M01_L19
M01_L01:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       nop       word ptr [rax+rax]
M01_L02:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jg        short M01_L05
M01_L03:
       inc       eax
       cmp       eax,20
       jl        short M01_L02
M01_L04:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L05:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     esi,byte ptr [rbp+rcx-50]
       jmp       short M01_L03
M01_L06:
       mov       ecx,11
       call      qword ptr [7FFB9615C6F0]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFB9615C2A0]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9638D6E0]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFB9658C5B8]
       int       3
M01_L11:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L04
M01_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L13
       movzx     esi,byte ptr [rax+rcx]
M01_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L12
       jmp       near ptr M01_L04
M01_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L16
M01_L15:
       vpmaxub   xmm0,xmm0,[rax]
M01_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L15
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L04
M01_L17:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L18
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L18:
       inc       eax
       cmp       eax,10
       jl        short M01_L17
       jmp       near ptr M01_L04
M01_L19:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L19
       jmp       near ptr M01_L01
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E81078
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E81080
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB9658C5B8]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E81088
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E81098
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E81090
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E810A0
       call      qword ptr [r11]
       jmp       near ptr M01_L04
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E810A0
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 643
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       jmp       short M00_L06
M00_L03:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB96577FC0]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96624978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L04:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L05:
       inc       eax
       cmp       eax,20
       jge       short M00_L03
M00_L06:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L05
       jmp       short M00_L04
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96147A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96577C48]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L03
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L03
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9662CD50]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20799802288
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB96720F28]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96577C48]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L03
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9662CD68]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 735
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L07
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L08
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L11
       cmp       r8d,10
       jl        near ptr M01_L12
       cmp       r8d,20
       jl        near ptr M01_L15
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       xchg      ax,ax
M01_L03:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jg        short M01_L06
M01_L04:
       inc       eax
       cmp       eax,20
       jl        short M01_L03
M01_L05:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     esi,byte ptr [rbp+rcx-50]
       jmp       short M01_L04
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L09
       call      qword ptr [7FFB96147A08]
       int       3
M01_L09:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFB96577C48]
       int       3
M01_L12:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L05
M01_L13:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L14
       movzx     esi,byte ptr [rax+rcx]
M01_L14:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L13
       jmp       near ptr M01_L05
M01_L15:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L17
M01_L16:
       vpmaxub   xmm0,xmm0,[rax]
M01_L17:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L16
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L05
M01_L18:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L19
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L19:
       inc       eax
       cmp       eax,10
       jl        short M01_L18
       jmp       near ptr M01_L05
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E70FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FE0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96577C48]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FE8
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF8
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E71000
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E71000
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 625
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       xchg      ax,ax
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jl        short M00_L06
M00_L04:
       inc       eax
       cmp       eax,20
       jl        short M00_L03
M00_L05:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB96597F78]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96644948]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L06:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
       jmp       short M00_L04
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96167A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9638CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96597C00]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L05
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L05
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L05
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L05
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9664CD08]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1EB3AC02288
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB96741570]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96597C00]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L05
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9664CD20]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96167E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 747
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L07
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L08
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L11
       cmp       r8d,10
       jl        near ptr M01_L12
       cmp       r8d,20
       jl        near ptr M01_L15
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       jmp       short M01_L06
       nop       dword ptr [rax]
M01_L03:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L04:
       mov       esi,ecx
M01_L05:
       inc       eax
       cmp       eax,20
       jge       short M01_L03
M01_L06:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L05
       jmp       short M01_L04
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFB96167E58]
       int       3
M01_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L09
       call      qword ptr [7FFB96167A08]
       int       3
M01_L09:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9638CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFB96597C00]
       int       3
M01_L12:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L03
M01_L13:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L14
       movzx     esi,byte ptr [rax+rcx]
M01_L14:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L13
       jmp       near ptr M01_L03
M01_L15:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L17
M01_L16:
       vpmaxub   xmm0,xmm0,[rax]
M01_L17:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L16
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L03
M01_L18:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L19
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L19:
       inc       eax
       cmp       eax,10
       jl        short M01_L18
       jmp       near ptr M01_L03
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E90FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E90FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96597C00]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E90FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E90FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E90FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E90FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L03
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E90FF8
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 617
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       xchg      ax,ax
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jl        short M00_L06
M00_L04:
       inc       eax
       cmp       eax,20
       jl        short M00_L03
M00_L05:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB96577FD8]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB966249A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L06:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
       jmp       short M00_L04
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96147A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96577C60]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L05
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L05
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L05
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L05
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9662CD80]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1E610800290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB96722490]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96577C60]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L05
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9662CD98]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 747
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L07
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L08
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L11
       cmp       r8d,10
       jl        near ptr M01_L12
       cmp       r8d,20
       jl        near ptr M01_L15
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       jmp       short M01_L05
M01_L03:
       mov       esi,ecx
M01_L04:
       inc       eax
       cmp       eax,20
       jge       short M01_L06
M01_L05:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L04
       jmp       short M01_L03
M01_L06:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L07:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L09
       call      qword ptr [7FFB96147A08]
       int       3
M01_L09:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFB96577C60]
       int       3
M01_L12:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L06
M01_L13:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L14
       movzx     esi,byte ptr [rax+rcx]
M01_L14:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L13
       jmp       near ptr M01_L06
M01_L15:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L17
M01_L16:
       vpmaxub   xmm0,xmm0,[rax]
M01_L17:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L16
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L06
M01_L18:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L19
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L19:
       inc       eax
       cmp       eax,10
       jl        short M01_L18
       jmp       near ptr M01_L06
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E70FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96577C60]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L06
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF8
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 614
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       jmp       short M00_L05
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L04:
       inc       eax
       cmp       eax,20
       jge       short M00_L06
M00_L05:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L04
       jmp       short M00_L03
M00_L06:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB96587FC0]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB966348A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96157A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9637CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96587C48]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L06
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L06
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L06
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L06
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9663CC18]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,21B10000290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB9671D108]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96587C48]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L06
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9663CC30]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 747
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L06
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L10
       cmp       r8d,10
       jl        near ptr M01_L11
       cmp       r8d,20
       jl        near ptr M01_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       xchg      ax,ax
M01_L03:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jg        near ptr M01_L19
M01_L04:
       inc       eax
       cmp       eax,20
       jl        short M01_L03
M01_L05:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFB96157A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9637CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFB96587C48]
       int       3
M01_L11:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L05
M01_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L13
       movzx     esi,byte ptr [rax+rcx]
M01_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L12
       jmp       near ptr M01_L05
M01_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L16
M01_L15:
       vpmaxub   xmm0,xmm0,[rax]
M01_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L15
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L05
M01_L17:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L18
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L18:
       inc       eax
       cmp       eax,10
       jl        short M01_L17
       jmp       near ptr M01_L05
M01_L19:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     esi,byte ptr [rbp+rcx-50]
       jmp       near ptr M01_L04
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E80F70
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E80F78
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96587C48]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E80F80
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E80F90
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E80F88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E80F98
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E80F98
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 632
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       xchg      ax,ax
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jl        short M00_L06
M00_L04:
       inc       eax
       cmp       eax,20
       jl        short M00_L03
M00_L05:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB965476A8]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB966240C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L06:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
       jmp       short M00_L04
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96147A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96547330]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L05
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L05
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L05
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L05
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9662C468]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,230DAC02288
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB96676030]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96547330]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L05
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9662C480]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 747
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L06
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L10
       cmp       r8d,10
       jl        near ptr M01_L11
       cmp       r8d,20
       jl        near ptr M01_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       xchg      ax,ax
M01_L03:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jg        near ptr M01_L19
M01_L04:
       inc       eax
       cmp       eax,20
       jl        short M01_L03
M01_L05:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFB96147A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFB96547330]
       int       3
M01_L11:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L05
M01_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L13
       movzx     esi,byte ptr [rax+rcx]
M01_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L12
       jmp       near ptr M01_L05
M01_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L16
M01_L15:
       vpmaxub   xmm0,xmm0,[rax]
M01_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L15
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L05
M01_L17:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L18
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L18:
       inc       eax
       cmp       eax,10
       jl        short M01_L17
       jmp       near ptr M01_L05
M01_L19:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     esi,byte ptr [rbp+rcx-50]
       jmp       near ptr M01_L04
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E70FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96547330]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FF8
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 632
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       xchg      ax,ax
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jl        short M00_L06
M00_L04:
       inc       eax
       cmp       eax,20
       jl        short M00_L03
M00_L05:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB9657C030]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96624900]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L06:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
       jmp       short M00_L04
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96147A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96577CA8]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L05
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L05
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L05
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L05
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9662CD80]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1EE40C00290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB9670FA50]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96577CA8]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L05
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9662CD98]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 747
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L06
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L10
       cmp       r8d,10
       jl        near ptr M01_L11
       cmp       r8d,20
       jl        near ptr M01_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       xchg      ax,ax
M01_L03:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jg        near ptr M01_L19
M01_L04:
       inc       eax
       cmp       eax,20
       jl        short M01_L03
M01_L05:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFB96147A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9636CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFB96577CA8]
       int       3
M01_L11:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L05
M01_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L13
       movzx     esi,byte ptr [rax+rcx]
M01_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L12
       jmp       near ptr M01_L05
M01_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L16
M01_L15:
       vpmaxub   xmm0,xmm0,[rax]
M01_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L15
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L05
M01_L17:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L18
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L18:
       inc       eax
       cmp       eax,10
       jl        short M01_L17
       jmp       near ptr M01_L05
M01_L19:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     esi,byte ptr [rbp+rcx-50]
       jmp       near ptr M01_L04
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E70F78
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70F80
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96577CA8]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70F88
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70F98
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70F90
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FA0
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E70FA0
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 632
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_Enumerable()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L27
       mov       edi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rsi],rdx
       jne       near ptr M00_L07
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L19
       test      r8d,r8d
       je        near ptr M00_L10
       cmp       r8d,10
       jl        near ptr M00_L11
       cmp       r8d,20
       jl        near ptr M00_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L01:
       vpminub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminub   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       xchg      ax,ax
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jl        short M00_L06
M00_L04:
       inc       eax
       cmp       eax,20
       jl        short M00_L03
M00_L05:
       mov       rcx,[rbx+1A8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFB96567FA8]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96614978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L06:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
       jmp       short M00_L04
M00_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L08
       call      qword ptr [7FFB96137A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9635CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFB96567C30]
       int       3
M00_L11:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L05
M00_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L13
       movzx     edi,byte ptr [rax+rcx]
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L12
       jmp       near ptr M00_L05
M00_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M00_L16
M00_L15:
       vpminub   xmm0,xmm0,[rax]
M00_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L15
       vpminub   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       movzx     edi,dil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M00_L05
M00_L17:
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L18
       mov       ecx,eax
       vmovups   [rbp-70],xmm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L18:
       inc       eax
       cmp       eax,10
       jl        short M00_L17
       jmp       near ptr M00_L05
M00_L19:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L20
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9661CD50]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFB95F15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1AAFFC00290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB966FFA20]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96567C30]
       int       3
M00_L23:
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       short M00_L26
       mov       rcx,[r14+10]
       mov       eax,[r14+8]
       cmp       eax,[rcx+8]
       jae       short M00_L28
       movzx     ecx,byte ptr [rcx+rax+10]
       cmp       ecx,edi
       jge       short M00_L24
       mov       edi,ecx
M00_L24:
       mov       ecx,[r14+8]
       inc       ecx
       cmp       ecx,[r14+0C]
       jae       short M00_L25
       mov       [r14+8],ecx
       jmp       short M00_L23
M00_L25:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       xor       ecx,ecx
       jne       short M00_L23
       jmp       near ptr M00_L05
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9661CD68]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 747
```
```assembly
; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,70
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L06
       mov       esi,1
       mov       rdx,offset MT_System.Byte[]
       cmp       [rbx],rdx
       jne       near ptr M01_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L20
       test      r8d,r8d
       je        near ptr M01_L10
       cmp       r8d,10
       jl        near ptr M01_L11
       cmp       r8d,20
       jl        near ptr M01_L14
       add       r8d,0FFFFFFE0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M01_L02
M01_L01:
       vpmaxub   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M01_L01
M01_L02:
       vpmaxub   ymm0,ymm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       xchg      ax,ax
M01_L03:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jg        near ptr M01_L19
M01_L04:
       inc       eax
       cmp       eax,20
       jl        short M01_L03
M01_L05:
       mov       eax,esi
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFB96137A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFB9635CE58]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFB96567C30]
       int       3
M01_L11:
       movzx     esi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M01_L05
M01_L12:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,esi
       jle       short M01_L13
       movzx     esi,byte ptr [rax+rcx]
M01_L13:
       inc       ecx
       cmp       ecx,r8d
       jl        short M01_L12
       jmp       near ptr M01_L05
M01_L14:
       add       r8d,0FFFFFFF0
       movsxd    rcx,r8d
       add       rcx,rax
       vmovups   xmm0,[rax]
       jmp       short M01_L16
M01_L15:
       vpmaxub   xmm0,xmm0,[rax]
M01_L16:
       add       rax,10
       cmp       rax,rcx
       jb        short M01_L15
       vpmaxub   xmm0,xmm0,[rcx]
       vmovd     esi,xmm0
       movzx     esi,sil
       mov       eax,1
       cmp       eax,10
       jge       near ptr M01_L05
M01_L17:
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     ecx,byte ptr [rbp+rcx-50]
       cmp       ecx,esi
       jle       short M01_L18
       mov       ecx,eax
       vmovups   [rbp-50],xmm0
       movzx     esi,byte ptr [rbp+rcx-50]
M01_L18:
       inc       eax
       cmp       eax,10
       jl        short M01_L17
       jmp       near ptr M01_L05
M01_L19:
       mov       ecx,eax
       vmovups   [rbp-50],ymm0
       movzx     esi,byte ptr [rbp+rcx-50]
       jmp       near ptr M01_L04
M01_L20:
       mov       rcx,rbx
       mov       r11,7FFB95E60F70
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E60F78
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFB96567C30]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E60F80
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E60F90
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E60F88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E60F98
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFB95E60F98
       call      qword ptr [r11]
M01_L24:
       nop
       vzeroupper
       add       rsp,28
       ret
; Total bytes of code 632
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rdx]
       mov       edx,[rdx+8]
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       ret
; Total bytes of code 16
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
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFB95F15C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L04
M00_L00:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966349C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
       nop       dword ptr [rax]
M00_L01:
       mov       r8d,r11d
M00_L02:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L03:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L04:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L01
       jmp       short M00_L02
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L03
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 120
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966049A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 113
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L05
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L03
M00_L00:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96644600]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
       nop       dword ptr [rax]
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L04
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L03:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L01
       mov       r8d,r11d
       jmp       short M00_L01
M00_L04:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 120
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L05
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L03
M00_L00:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614888]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
       nop       dword ptr [rax]
M00_L01:
       mov       r8d,r11d
       jmp       short M00_L04
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L03:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L01
M00_L04:
       cmp       r10d,r11d
       jge       short M00_L02
       mov       r10d,r11d
       jmp       short M00_L02
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 120
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB9656CD20]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 113
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96634A08]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 113
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966249D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 113
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1A8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8b
       mov       [rsp+21],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966348A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 113
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966249A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96577798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9662CA80]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2C908E86FB8
       call      qword ptr [7FFB96627BE8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966149A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96567798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9661CA80]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,3178A2F6FB8
       call      qword ptr [7FFB96617BE8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96634990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9663CA80]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1D778A86FB8
       call      qword ptr [7FFB96637BE8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966144E0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96557288]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9661CA20]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2EA75026FB8
       call      qword ptr [7FFB96617B10]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96634990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9663CA68]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,164B7B66FB8
       call      qword ptr [7FFB96637BD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966448B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96597798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9664CA80]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,32F2FBF6FB8
       call      qword ptr [7FFB96647B70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,20
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L28
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
M00_L05:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L05
       mov       ebx,r10d
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L28
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L27
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L09
       mov       ebx,r10d
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L14:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96614990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L28
       cmp       r10d,20
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L28
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L28
       test      ebx,ebx
       jl        near ptr M00_L28
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L28
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96567780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9661CA98]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2034BD96FB8
       call      qword ptr [7FFB96617D20]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L27
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L26
M00_L22:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       ebx,r11d
       jmp       short M00_L24
M00_L23:
       mov       ebx,r8d
M00_L24:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L25
       mov       r10d,r11d
M00_L25:
       add       r9d,1
       jo        short M00_L28
       cmp       edx,r9d
       jg        short M00_L22
M00_L26:
       jmp       near ptr M00_L14
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1045
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Byte()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1A8]
       test      rax,rax
       je        near ptr M00_L19
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L19
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L21
       cmp       r8d,20
       jl        near ptr M00_L22
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,200
       cmovl     r9d,r11d
       cmp       r8d,800
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,20
       cmp       r10d,4
       jne       near ptr M00_L16
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,80
       jo        near ptr M00_L29
       cmp       r10d,20
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L29
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm0,ymm0,ymm8
       vpmaxub   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L29
       test      ebx,ebx
       jl        near ptr M00_L29
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm2,ymm8,ymm2
       vpmaxub   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,40
       jo        near ptr M00_L29
       test      ebx,ebx
       jl        near ptr M00_L29
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm4,ymm8,ymm4
       vpmaxub   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,60
       jo        near ptr M00_L29
       test      ebx,ebx
       jl        near ptr M00_L29
       vmovups   ymm8,[r9+rbx]
       vpminub   ymm6,ymm8,ymm6
       vpmaxub   ymm7,ymm8,ymm7
       add       r11d,80
       jo        near ptr M00_L29
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminub   ymm0,ymm0,ymm2
       vpminub   ymm2,ymm4,ymm6
       vpminub   ymm0,ymm2,ymm0
       vpmaxub   ymm1,ymm1,ymm3
       vpmaxub   ymm2,ymm5,ymm7
       vpmaxub   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,20
       jo        near ptr M00_L29
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L29
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10]
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm2
       add       r11d,20
       jo        near ptr M00_L29
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminub   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxub   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,2
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,2
       vpmaxub   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,1
       vpminub   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,1
       vpmaxub   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       movzx     r10d,r10b
       vmovd     r9d,xmm1
       movzx     r9d,r9b
       cmp       edx,r8d
       jle       short M00_L09
       test      r8d,r8d
       jl        near ptr M00_L14
       jmp       short M00_L08
M00_L05:
       mov       ebx,r10d
M00_L06:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L11
M00_L07:
       add       r8d,1
       jo        near ptr M00_L29
       cmp       edx,r8d
       jle       short M00_L09
M00_L08:
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       jmp       short M00_L06
M00_L09:
       movzx     r8d,r10b
       movzx     r10d,r9b
M00_L10:
       mov       [rsp+28],r8b
       mov       [rsp+29],r10b
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96634978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L11:
       mov       r9d,r11d
       jmp       short M00_L07
M00_L12:
       mov       r10d,ebx
       cmp       r9d,r11d
       jl        short M00_L15
M00_L13:
       add       r8d,1
       jo        near ptr M00_L29
       cmp       edx,r8d
       jle       short M00_L09
M00_L14:
       cmp       r8d,edx
       jae       near ptr M00_L28
       mov       r11d,r8d
       movzx     r11d,byte ptr [rax+r11+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jg        short M00_L12
       mov       ebx,r10d
       jmp       short M00_L12
M00_L15:
       mov       r9d,r11d
       jmp       short M00_L13
M00_L16:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,40
       jo        near ptr M00_L29
       cmp       r10d,20
       jl        short M00_L18
M00_L17:
       test      r11d,r11d
       jl        near ptr M00_L29
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm0,ymm0,ymm4
       vpmaxub   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,20
       jo        near ptr M00_L29
       test      ebx,ebx
       jl        near ptr M00_L29
       vmovups   ymm4,[r9+rbx]
       vpminub   ymm2,ymm4,ymm2
       vpmaxub   ymm3,ymm4,ymm3
       add       r11d,40
       jo        near ptr M00_L29
       cmp       r10d,r11d
       jge       short M00_L17
M00_L18:
       vpminub   ymm0,ymm0,ymm2
       vpmaxub   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L19:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L20
       call      qword ptr [7FFB9663CA80]
       mov       rbx,rax
M00_L20:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1DF57706FB8
       call      qword ptr [7FFB96637B70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L21:
       movzx     r8d,byte ptr [rax+10]
       movzx     r10d,byte ptr [rax+10]
       jmp       near ptr M00_L10
M00_L22:
       test      edx,edx
       je        short M00_L28
       movzx     r8d,byte ptr [rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L27
M00_L23:
       movzx     r11d,byte ptr [rax+r9+10]
       cmp       r8d,r11d
       jle       short M00_L24
       mov       ebx,r11d
       jmp       short M00_L25
M00_L24:
       mov       ebx,r8d
M00_L25:
       mov       r8d,ebx
       cmp       r10d,r11d
       jge       short M00_L26
       mov       r10d,r11d
M00_L26:
       add       r9d,1
       jo        short M00_L29
       cmp       edx,r9d
       jg        short M00_L23
M00_L27:
       jmp       near ptr M00_L10
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L29:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1049
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9655D110]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9655D230]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96604990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       nop       dword ptr [rax]
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L06
       nop       dword ptr [rax]
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop
M01_L02:
       vucomisd  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       jbe       short M01_L02
       vmovaps   xmm6,xmm0
       jmp       short M01_L03
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96127E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96127A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9655D218]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96557C48]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E50C80
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50C88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96557C48]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50C90
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50CA0
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomisd  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50C98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50CA8
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50CA8
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 504
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L07
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L08
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L14
       test      r8d,r8d
       je        near ptr M02_L11
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L12
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L13
       cmp       ecx,r8d
       jae       near ptr M02_L20
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jae       short M02_L05
M02_L03:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       ja        short M02_L06
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jb        short M02_L03
M02_L05:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L06:
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L04
M02_L07:
       mov       ecx,11
       call      qword ptr [7FFB96127E58]
       int       3
M02_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L09
       call      qword ptr [7FFB96127A08]
       int       3
M02_L09:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9655D218]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L11:
       call      qword ptr [7FFB96557C48]
       int       3
M02_L12:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L13:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L14:
       mov       rcx,rbx
       mov       r11,7FFB95E50CB0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       call      qword ptr [7FFB96557C48]
       int       3
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CC0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L16:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CC8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L19
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CD0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L17:
       vucomisd  xmm6,xmm6
       jp        short M02_L16
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CD8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L19
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CE0
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L18
       vmovaps   xmm6,xmm0
       jmp       short M02_L18
M02_L19:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CE8
       call      qword ptr [r11]
       jmp       near ptr M02_L05
M02_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L21
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50CE8
       call      qword ptr [r11]
M02_L21:
       nop
       add       rsp,28
       ret
; Total bytes of code 556
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D110]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D230]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L06
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       jbe       short M01_L03
M01_L01:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       ja        short M01_L04
       vucomisd  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L02:
       inc       ecx
       cmp       ecx,r8d
       jb        short M01_L01
M01_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L04:
       vmovaps   xmm6,xmm0
       jmp       short M01_L02
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96137A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D218]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96567C48]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E60C20
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96567C48]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C40
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomisd  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C48
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C48
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 495
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L06
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L13
       test      r8d,r8d
       je        near ptr M02_L10
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L11
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L12
       cmp       ecx,r8d
       jae       near ptr M02_L19
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jb        short M02_L05
M02_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       dword ptr [rax+rax]
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jae       short M02_L03
M02_L05:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L04
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L04
M02_L06:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFB96137A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D218]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFB96567C48]
       int       3
M02_L11:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L12:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L13:
       mov       rcx,rbx
       mov       r11,7FFB95E60C50
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C58
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFB96567C48]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C60
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C68
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C70
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C78
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C80
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C88
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C88
       call      qword ptr [r11]
M02_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 564
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB965754E8]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB96575608]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB9657CD68]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       nop       dword ptr [rax]
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L06
       nop       dword ptr [rax]
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop
M01_L02:
       vucomisd  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       jbe       short M01_L02
       vmovaps   xmm6,xmm0
       jmp       short M01_L03
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96157A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB965755F0]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB964EFFD8]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E80B38
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80B40
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB964EFFD8]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80B48
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80B58
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomisd  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80B50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80B60
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80B60
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 504
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L06
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L13
       test      r8d,r8d
       je        near ptr M02_L10
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L11
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L12
       cmp       ecx,r8d
       jae       near ptr M02_L19
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jb        short M02_L05
M02_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       dword ptr [rax+rax]
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jae       short M02_L03
M02_L05:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L04
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L04
M02_L06:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFB96157A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB965755F0]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFB964EFFD8]
       int       3
M02_L11:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L12:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L13:
       mov       rcx,rbx
       mov       r11,7FFB95E80B68
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80B70
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFB964EFFD8]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80B78
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80B80
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80B88
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80B90
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80B98
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80BA0
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80BA0
       call      qword ptr [r11]
M02_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 564
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9657D128]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9657D248]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966249A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       short M01_L06
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       jbe       short M01_L03
M01_L01:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       ja        short M01_L04
       vucomisd  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L02:
       inc       ecx
       cmp       ecx,r8d
       jb        short M01_L01
M01_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L04:
       vmovaps   xmm6,xmm0
       jmp       short M01_L02
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96147A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657D230]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96577C60]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E70C18
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96577C60]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C28
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C38
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomisd  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C40
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C40
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 495
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L06
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L13
       test      r8d,r8d
       je        near ptr M02_L10
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L11
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L12
       cmp       ecx,r8d
       jae       near ptr M02_L19
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jb        short M02_L05
M02_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       dword ptr [rax+rax]
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jae       short M02_L03
M02_L05:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L04
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L04
M02_L06:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFB96147A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657D230]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFB96577C60]
       int       3
M02_L11:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L12:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L13:
       mov       rcx,rbx
       mov       r11,7FFB95E70C48
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFB96577C60]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C58
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C60
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C68
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C70
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C78
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C80
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C80
       call      qword ptr [r11]
M02_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 564
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D0F8]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D218]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       ja        short M01_L02
       vucomisd  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96567C30]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E60CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96567C30]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D10
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       ja        short M01_L10
       vucomisd  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96137A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D200]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96567C30]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E60D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96567C30]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D50
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96137A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D200]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D128]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D248]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966149A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       ja        short M01_L02
       vucomisd  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96567C60]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E60CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96567C60]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D10
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       ja        short M01_L10
       vucomisd  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96137A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D230]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96567C60]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E60D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96567C60]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D50
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96137A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D230]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D0F8]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D218]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       ja        short M01_L02
       vucomisd  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96567C30]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E60D30
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96567C30]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D50
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       ja        short M01_L10
       vucomisd  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96137A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D200]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96567C30]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E60CF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96567C30]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D10
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D20
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D28
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96137A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D200]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D28
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D128]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFB9656D248]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovsd    xmm6,qword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       word ptr [rax+rax]
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vucomisd  xmm6,xmm0
       ja        short M01_L02
       vucomisd  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96567C60]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E60D30
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96567C60]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D50
       call      qword ptr [r11]
       vucomisd  xmm6,xmm0
       ja        short M01_L10
       vucomisd  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovsd    qword ptr [rbp-38],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
       vmovsd    xmm0,qword ptr [rbp-38]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96137A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D230]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60D58
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 517
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Double[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovsd    xmm0,qword ptr [rax+rdx*8]
       vucomisd  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovsd    xmm6,qword ptr [rax+rdx*8]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96567C60]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E60CF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96567C60]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D10
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D20
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D18
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D28
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96137A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656D230]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovsd    xmm0,qword ptr [rax+rcx*8]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60D28
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96614990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966348A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966048D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966149A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB9654FF00]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966448B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96644570]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double_ForLoop()
       sub       rsp,38
       mov       rax,[rcx+1B0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966348A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       add       rsp,38
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 189
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB9655CD50]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB964CFAF8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB96605530]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1F8EFE16FB8
       call      qword ptr [7FFB96605548]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96604870]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96557750]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9660C948]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1AFBC2B6FB8
       call      qword ptr [7FFB96607B28]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96624180]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96556F28]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9662C480]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,22EA8F26FB8
       call      qword ptr [7FFB96627540]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966249A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96577798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9662CAE0]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2F606A56FB8
       call      qword ptr [7FFB96627D38]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96634990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9663CA98]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2808C8D6FB8
       call      qword ptr [7FFB96637B58]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96644960]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96597750]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9664CA98]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,255E3C96FB8
       call      qword ptr [7FFB96647BD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96634990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9663CA80]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1F8B1BE6FB8
       call      qword ptr [7FFB96637B40]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Double()
       push      rsi
       push      rbx
       sub       rsp,38
       mov       rax,[rcx+1B0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,4
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,4
       vcmpunordpd ymm2,ymm0,ymm0
       sub       r8d,4
       jo        near ptr M00_L19
       cmp       r8d,4
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*8]
       vminpd    ymm0,ymm0,ymm3
       vmaxpd    ymm1,ymm1,ymm3
       vcmpunordpd ymm3,ymm3,ymm3
       vorpd     ymm2,ymm3,ymm2
       add       r9d,4
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskpd r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqpd  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm0
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm1
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm2,xmm2
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm1,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqpd  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm0
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm0,xmm0
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm0,xmm2
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqpd  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomisd  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       near ptr M00_L08
M00_L06:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovsd    qword ptr [rsp+28],xmm0
       vmovsd    qword ptr [rsp+30],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966348A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       nop
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovsd    xmm2,qword ptr [rax+r10*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9663C930]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,28C5E566FB8
       call      qword ptr [7FFB96637B40]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovsd    xmm0,qword ptr [rax+10]
       vmovsd    xmm1,qword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovsd    xmm0,qword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovsd    xmm2,qword ptr [rax+r8*8+10]
       vmovaps   xmm3,xmm2
       vcmpeqpd  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtq  xmm5,xmm5,xmm0
       vandpd    xmm4,xmm5,xmm4
       vcmpneqpd xmm5,xmm0,xmm0
       vorpd     xmm4,xmm5,xmm4
       vcmpltpd  xmm5,xmm0,xmm3
       vorpd     xmm4,xmm5,xmm4
       vblendvpd xmm0,xmm3,xmm0,xmm4
       vcmpeqpd  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtq  xmm4,xmm4,xmm2
       vandpd    xmm3,xmm4,xmm3
       vcmpneqpd xmm4,xmm1,xmm1
       vorpd     xmm3,xmm4,xmm3
       vcmpltpd  xmm4,xmm2,xmm1
       vorpd     xmm3,xmm4,xmm3
       vblendvpd xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1197
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9658CA20]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9658CD20]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966347C8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       nop       dword ptr [rax]
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L06
       nop       dword ptr [rax]
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop
M01_L02:
       vucomiss  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       jbe       short M01_L02
       vmovaps   xmm6,xmm0
       jmp       short M01_L03
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96157A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9658CD08]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96587B70]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E80C28
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80C30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96587B70]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80C38
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80C48
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomiss  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80C40
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80C50
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80C50
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 504
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L06
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L13
       test      r8d,r8d
       je        near ptr M02_L10
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L11
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L12
       cmp       ecx,r8d
       jae       near ptr M02_L19
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jb        short M02_L05
M02_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       dword ptr [rax+rax]
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jae       short M02_L03
M02_L05:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L04
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L04
M02_L06:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFB96157A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9658CD08]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFB96587B70]
       int       3
M02_L11:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L12:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L13:
       mov       rcx,rbx
       mov       r11,7FFB95E80C58
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C60
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFB96587B70]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C68
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C70
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C78
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomiss  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C80
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C88
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C90
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80C90
       call      qword ptr [r11]
M02_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 564
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9659CAF8]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9659CDF8]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96644978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L06
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       jbe       short M01_L03
M01_L01:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L04
       vucomiss  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L02:
       inc       ecx
       cmp       ecx,r8d
       jb        short M01_L01
M01_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L04:
       vmovaps   xmm6,xmm0
       jmp       short M01_L02
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96167E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96167A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9659CDE0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96597C48]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E90C80
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E90C88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96597C48]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E90C90
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E90CA0
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomiss  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E90C98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E90CA8
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E90CA8
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 495
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L06
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L13
       test      r8d,r8d
       je        near ptr M02_L10
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L11
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L12
       cmp       ecx,r8d
       jae       near ptr M02_L19
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jb        short M02_L05
M02_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       dword ptr [rax+rax]
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jae       short M02_L03
M02_L05:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L04
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L04
M02_L06:
       mov       ecx,11
       call      qword ptr [7FFB96167E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFB96167A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9659CDE0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFB96597C48]
       int       3
M02_L11:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L12:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L13:
       mov       rcx,rbx
       mov       r11,7FFB95E90CB0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFB96597C48]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CC0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CC8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CD0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomiss  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CD8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CE0
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CE8
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E90CE8
       call      qword ptr [r11]
M02_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 564
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9657CAF8]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9657CDF8]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96624990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L06
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       jbe       short M01_L03
M01_L01:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L04
       vucomiss  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L02:
       inc       ecx
       cmp       ecx,r8d
       jb        short M01_L01
M01_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L04:
       vmovaps   xmm6,xmm0
       jmp       short M01_L02
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96147A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657CDE0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96577C48]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E70C20
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96577C48]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C40
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomiss  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C48
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C48
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 495
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L07
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L08
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L14
       test      r8d,r8d
       je        near ptr M02_L11
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L12
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L13
       cmp       ecx,r8d
       jae       near ptr M02_L20
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jae       short M02_L05
M02_L03:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       ja        short M02_L06
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jb        short M02_L03
M02_L05:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L06:
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L04
M02_L07:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M02_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L09
       call      qword ptr [7FFB96147A08]
       int       3
M02_L09:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657CDE0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L11:
       call      qword ptr [7FFB96577C48]
       int       3
M02_L12:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L13:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L14:
       mov       rcx,rbx
       mov       r11,7FFB95E70C50
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C58
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       call      qword ptr [7FFB96577C48]
       int       3
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C60
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L16:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C68
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L19
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C70
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L17:
       vucomiss  xmm6,xmm6
       jp        short M02_L16
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C78
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L19
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C80
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L18
       vmovaps   xmm6,xmm0
       jmp       short M02_L18
M02_L19:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C88
       call      qword ptr [r11]
       jmp       near ptr M02_L05
M02_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L21
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C88
       call      qword ptr [r11]
M02_L21:
       nop
       add       rsp,28
       ret
; Total bytes of code 556
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9656CAC8]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9656CDC8]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96614870]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        short M01_L05
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L06
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L11
       test      r8d,r8d
       je        near ptr M01_L09
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       jbe       short M01_L03
M01_L01:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L04
       vucomiss  xmm0,xmm0
       jp        near ptr M01_L10
       jne       near ptr M01_L10
M01_L02:
       inc       ecx
       cmp       ecx,r8d
       jb        short M01_L01
M01_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L04:
       vmovaps   xmm6,xmm0
       jmp       short M01_L02
M01_L05:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFB96137A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656CDB0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFB96567C18]
       int       3
M01_L10:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L11:
       mov       rcx,rbx
       mov       r11,7FFB95E60C18
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFB96567C18]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C28
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L13
       je        short M01_L16
M01_L13:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L18
M01_L14:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C38
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       jbe       short M01_L15
       vmovaps   xmm6,xmm0
       jmp       short M01_L16
M01_L15:
       vucomiss  xmm0,xmm0
       jp        short M01_L17
       jne       short M01_L17
M01_L16:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C40
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L19
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E60C40
       call      qword ptr [r11]
M01_L19:
       nop
       add       rsp,28
       ret
; Total bytes of code 495
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L06
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        near ptr M02_L13
       test      r8d,r8d
       je        near ptr M02_L10
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L11
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L12
       cmp       ecx,r8d
       jae       near ptr M02_L19
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jb        short M02_L05
M02_L03:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       nop       dword ptr [rax+rax]
M02_L04:
       inc       ecx
       cmp       ecx,r8d
       jae       short M02_L03
M02_L05:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L04
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L04
M02_L06:
       mov       ecx,11
       call      qword ptr [7FFB96137E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFB96137A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9656CDB0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFB96567C18]
       int       3
M02_L11:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L12:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L13:
       mov       rcx,rbx
       mov       r11,7FFB95E60C48
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFB96567C18]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C58
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C60
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C68
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomiss  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C70
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C78
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C80
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E60C80
       call      qword ptr [r11]
M02_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 564
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9657C738]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9657CA38]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966345D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L02
       vucomiss  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96577840]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E80D30
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96577840]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D50
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       ja        short M01_L10
       vucomiss  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D58
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96157A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657CA20]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E80D58
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96577840]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E80CF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96577840]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D10
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D20
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D18
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D28
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96157A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657CA20]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E80D28
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9657CB40]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9657CE40]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966248E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L02
       vucomiss  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96577C90]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E70CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96577C90]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70D10
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       ja        short M01_L10
       vucomiss  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70D18
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96147A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657CE28]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70D18
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96577C90]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E70D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96577C90]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D50
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D58
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96147A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9657CE28]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70D58
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB96564EA0]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB965651A0]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB9656CC48]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L02
       vucomiss  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB964DFFA8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E70C18
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB964DFFA8]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C28
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C30
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C38
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       ja        short M01_L10
       vucomiss  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C30
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C40
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96147A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB96565188]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E70C40
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB964DFFA8]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E70C48
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB964DFFA8]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C58
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C60
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C68
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C78
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C70
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C70
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C80
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96147A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB96565188]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E70C80
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_Enumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9655CB10]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFB9655CE10]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966049A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vmovaps   xmm6,[rsp+30]
       add       rsp,40
       pop       rbx
       ret
; Total bytes of code 89
```
```assembly
; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L18
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M01_L19
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        short M01_L07
       test      r8d,r8d
       je        short M01_L06
       vmovss    xmm6,dword ptr [rax]
       mov       ecx,1
       cmp       r8d,1
       ja        short M01_L04
M01_L01:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       vmovaps   xmm6,xmm0
M01_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       short M01_L01
M01_L04:
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vucomiss  xmm6,xmm0
       ja        short M01_L02
       vucomiss  xmm0,xmm0
       jp        short M01_L05
       je        short M01_L03
M01_L05:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L06:
       call      qword ptr [7FFB96557C60]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFB95E50CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFB96557C60]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L09
       je        short M01_L15
M01_L09:
       jmp       short M01_L14
M01_L10:
       vmovaps   xmm6,xmm0
M01_L11:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50D10
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       ja        short M01_L10
       vucomiss  xmm0,xmm0
       jp        short M01_L13
       je        short M01_L11
M01_L13:
       jmp       short M01_L16
M01_L14:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L17
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50D18
       call      qword ptr [r11]
       vmovss    xmm0,dword ptr [rbp-34]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L18:
       mov       ecx,11
       call      qword ptr [7FFB96127E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFB96127A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9655CDF8]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L21:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
       sub       rsp,28
       cmp       qword ptr [rbp-50],0
       je        short M01_L22
       mov       rcx,[rbp-50]
       mov       r11,7FFB95E50D18
       call      qword ptr [r11]
M01_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 508
```
```assembly
; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,60
       vmovaps   [rsp+50],xmm6
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M02_L16
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       near ptr M02_L17
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M02_L00:
       test      esi,esi
       je        short M02_L06
       test      r8d,r8d
       je        short M02_L05
       xor       ecx,ecx
M02_L01:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm0
       jp        near ptr M02_L15
M02_L02:
       cmp       ecx,r8d
       je        near ptr M02_L20
       cmp       ecx,r8d
       jae       near ptr M02_L21
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jae       near ptr M02_L14
       jmp       short M02_L04
M02_L03:
       inc       ecx
       cmp       ecx,r8d
       jae       near ptr M02_L14
M02_L04:
       mov       edx,ecx
       vmovss    xmm0,dword ptr [rax+rdx*4]
       vucomiss  xmm0,xmm6
       jbe       short M02_L03
       mov       edx,ecx
       vmovss    xmm6,dword ptr [rax+rdx*4]
       jmp       short M02_L03
M02_L05:
       call      qword ptr [7FFB96557C60]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFB95E50D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFB96557C60]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D50
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D58
       call      qword ptr [r11]
M02_L14:
       vmovaps   xmm0,xmm6
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L15:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M02_L02
       jmp       near ptr M02_L01
M02_L16:
       mov       ecx,11
       call      qword ptr [7FFB96127E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFB96127A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFB9655CDF8]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L19:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L20:
       dec       r8d
       mov       ecx,r8d
       vmovss    xmm0,dword ptr [rax+rcx*4]
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M02_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L22
       mov       rcx,[rbp-48]
       mov       r11,7FFB95E50D58
       call      qword ptr [r11]
M02_L22:
       nop
       add       rsp,28
       ret
; Total bytes of code 586
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96634870]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96624960]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96604990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966249D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96634570]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966248B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966148E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C0]
       mov       edx,[rax+8]
       test      edx,edx
       je        near ptr M00_L02
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,1
       jle       short M00_L01
M00_L00:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       inc       r8d
       cmp       edx,r8d
       jg        short M00_L00
M00_L01:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96624990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       add       rsp,28
       ret
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 187
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB9657CD20]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB964EFAC8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB96625500]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,29D4D196FB8
       call      qword ptr [7FFB96625518]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96624978]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96577780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9662CA98]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1A81D6B6FB8
       call      qword ptr [7FFB96627BD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96567780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9661CA98]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1D94E096FB8
       call      qword ptr [7FFB96617BD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614588]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96557330]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9661CA98]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1E65E0B6FB8
       call      qword ptr [7FFB96617B58]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966249A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96577798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9662C978]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1CD81C36FB8
       call      qword ptr [7FFB96627BE8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614570]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96557318]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9661C948]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1B0A9186FB8
       call      qword ptr [7FFB96617B40]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96634990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96587780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9663CA80]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23E71FB6FB8
       call      qword ptr [7FFB96637B58]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Single()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1C0]
       test      rax,rax
       je        near ptr M00_L12
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L12
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L14
       cmp       r8d,8
       jl        near ptr M00_L15
       mov       r8d,edx
       lea       r10,[rax+10]
       vmovups   ymm0,[r10]
       vmovaps   ymm1,ymm0
       mov       r9d,8
       vcmpunordps ymm2,ymm0,ymm0
       sub       r8d,8
       jo        near ptr M00_L19
       cmp       r8d,8
       jl        short M00_L01
M00_L00:
       test      r9d,r9d
       jl        near ptr M00_L19
       mov       r11d,r9d
       vmovups   ymm3,[r10+r11*4]
       vminps    ymm0,ymm0,ymm3
       vmaxps    ymm1,ymm1,ymm3
       vcmpunordps ymm3,ymm3,ymm3
       vorps     ymm2,ymm3,ymm2
       add       r9d,8
       jo        near ptr M00_L19
       cmp       r8d,r9d
       jge       short M00_L00
M00_L01:
       vmovmskps r8d,ymm2
       test      r8d,r8d
       jne       near ptr M00_L09
       mov       r8d,r9d
       vmovaps   ymm2,ymm0
       vextractf128 xmm0,ymm0,1
       vcmpeqps  xmm3,xmm2,xmm0
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm0
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm0,xmm2,xmm3
       vmovaps   ymm2,ymm1
       vextractf128 xmm1,ymm1,1
       vcmpeqps  xmm3,xmm2,xmm1
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm1
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm2,xmm2
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm1,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm1,xmm2,xmm3
       vpsrldq   xmm2,xmm0,8
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,8
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       vpsrldq   xmm2,xmm0,4
       vcmpeqps  xmm3,xmm0,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm0
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm0,xmm0
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm0,xmm2
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm0,xmm2,xmm0,xmm3
       vpsrldq   xmm2,xmm1,4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       cmp       edx,r8d
       jle       short M00_L03
       nop       dword ptr [rax]
       test      r8d,r8d
       jl        near ptr M00_L11
M00_L02:
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L02
M00_L03:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm0,xmm2
       jp        short M00_L04
       je        short M00_L06
M00_L04:
       vxorps    xmm2,xmm2,xmm2
       vucomiss  xmm1,xmm2
       jp        short M00_L05
       je        short M00_L06
M00_L05:
       jmp       short M00_L08
       nop       dword ptr [rax]
       nop
M00_L06:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L07:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L07
M00_L08:
       vmovss    dword ptr [rsp+20],xmm0
       vmovss    dword ptr [rsp+24],xmm1
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB96614990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       nop
       vzeroupper
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M00_L09:
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
M00_L10:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L10
       jmp       near ptr M00_L08
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L18
       mov       r10d,r8d
       vmovss    xmm2,dword ptr [rax+r10*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        near ptr M00_L19
       cmp       edx,r8d
       jg        short M00_L11
       jmp       near ptr M00_L03
M00_L12:
       call      qword ptr [7FFB96567780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFB9661CA98]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,22C085A6FB8
       call      qword ptr [7FFB96617CF0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       vmovss    xmm0,dword ptr [rax+10]
       vmovss    xmm1,dword ptr [rax+10]
       jmp       near ptr M00_L08
M00_L15:
       test      edx,edx
       je        near ptr M00_L18
       vmovss    xmm0,dword ptr [rax+10]
       vmovaps   xmm1,xmm0
       mov       r8d,1
       cmp       edx,r8d
       jle       short M00_L17
M00_L16:
       vmovss    xmm2,dword ptr [rax+r8*4+10]
       vmovaps   xmm3,xmm2
       vcmpeqps  xmm4,xmm0,xmm3
       vxorps    xmm5,xmm5,xmm5
       vpcmpgtd  xmm5,xmm5,xmm0
       vandps    xmm4,xmm5,xmm4
       vcmpneqps xmm5,xmm0,xmm0
       vorps     xmm4,xmm5,xmm4
       vcmpltps  xmm5,xmm0,xmm3
       vorps     xmm4,xmm5,xmm4
       vblendvps xmm0,xmm3,xmm0,xmm4
       vcmpeqps  xmm3,xmm1,xmm2
       vxorps    xmm4,xmm4,xmm4
       vpcmpgtd  xmm4,xmm4,xmm2
       vandps    xmm3,xmm4,xmm3
       vcmpneqps xmm4,xmm1,xmm1
       vorps     xmm3,xmm4,xmm3
       vcmpltps  xmm4,xmm2,xmm1
       vorps     xmm3,xmm4,xmm3
       vblendvps xmm1,xmm2,xmm1,xmm3
       add       r8d,1
       jo        short M00_L19
       cmp       edx,r8d
       jg        short M00_L16
M00_L17:
       jmp       near ptr M00_L08
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1280
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       ecx,edi
       cmovl     edi,ecx
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
       nop       word ptr [rax+rax]
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       eax,edi
       cmovg     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       eax,edi
       cmovg     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,3
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       eax,edi
       cmovg     edi,ecx
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB96634870]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96637BA0]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9663CB88]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,21379002288
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB9671CBA0]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96587C18]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9663CBA0]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96157A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96637BA0]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB96587C18]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB9663CB88]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,21379002288
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB9671CBA0]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB96587C18]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB9671CBA0]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1496
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       ecx,edi
       cmovl     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       ecx,edi
       cmovl     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,3
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       ecx,edi
       cmovl     edi,eax
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       eax,edi
       cmovg     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       eax,edi
       cmovg     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,3
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       eax,edi
       cmovg     edi,ecx
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB96624138]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96627660]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9662C558]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,238E6400290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB96676078]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB965573A8]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9662C570]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96147A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96627660]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB965573A8]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB9662C558]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,238E6400290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB96676078]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB965573A8]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB96676078]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1562
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       ecx,edi
       cmovl     edi,ecx
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
       nop       word ptr [rax+rax]
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       eax,edi
       cmovg     edi,eax
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB966349C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96637BB8]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9663CBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1369B800290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB9671D2B8]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96587C78]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9663CBD0]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96157A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96637BB8]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB96587C78]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB9663CBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1369B800290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB9671D2B8]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB96587C78]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB9671D2B8]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1420
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       ecx,edi
       cmovl     edi,ecx
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
       nop       word ptr [rax+rax]
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       eax,edi
       cmovg     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       eax,edi
       cmovg     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       eax,edi
       cmovg     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,3
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       eax,edi
       cmovg     edi,ecx
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB9656CD50]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB966150C8]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB96615560]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,12D43400238
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB965E74F0]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB964DFFC0]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB96615578]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96147E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96147A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB966150C8]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB964DFFC0]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB96615560]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,12D43400238
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB965E74F0]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB964DFFC0]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB965E74F0]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1496
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       ecx,edi
       cmovl     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       ecx,edi
       cmovl     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       ecx,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,3
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       ecx,edi
       cmovl     edi,eax
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       eax,edi
       cmovg     edi,eax
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB966049A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96607BA0]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9660CB88]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,29DC0C00290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB966EBB38]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96557C60]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9660CBA0]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96127E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96127A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96607BA0]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB96557C60]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB9660CB88]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,29DC0C00290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB966EBB38]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB96557C60]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB966EBB38]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1486
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F05C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       ecx,edi
       cmovl     edi,ecx
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
       nop       word ptr [rax+rax]
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       eax,edi
       cmovg     edi,eax
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB96644870]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96647B88]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB9664CB40]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1F5E9400290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB9672B9D0]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96597C18]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB9664CB58]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96167E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96167A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96647B88]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB96597C18]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB9664CB40]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F45728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1F5E9400290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB9672B9D0]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB96597C18]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB9672B9D0]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1420
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F45C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L08
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L18
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L10
       cmp       r8d,8
       jl        near ptr M00_L13
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
       nop       dword ptr [rax+rax]
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       ecx,edi
       cmovl     edi,ecx
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       ecx,edi
       cmovl     edi,ecx
M00_L03:
       mov       r14d,edi
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L26
       mov       edi,1
       mov       rdx,offset MT_System.Int32[]
       cmp       [rsi],rdx
       jne       near ptr M00_L27
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L04:
       test      edi,edi
       je        near ptr M00_L40
       test      r8d,r8d
       je        near ptr M00_L31
       cmp       r8d,4
       jl        near ptr M00_L32
       cmp       r8d,8
       jl        near ptr M00_L35
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
       nop       word ptr [rax+rax]
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovg     edi,eax
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       eax,edi
       cmovg     edi,eax
M00_L07:
       mov       [rbp-50],r14d
       mov       [rbp-4C],edi
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFB96634990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L09
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L28
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96637BA0]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L11:
       cmp       [rax+rcx*4],edi
       jge       short M00_L12
       mov       edi,[rax+rcx*4]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L15
M00_L14:
       vpminsd   xmm0,xmm0,[rax]
M00_L15:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L14
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       ecx,1
       cmp       ecx,4
       jge       near ptr M00_L03
M00_L16:
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       eax,[rbp+rax*4-70]
       cmp       eax,edi
       jge       short M00_L17
       mov       eax,ecx
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rax*4-70]
M00_L17:
       inc       ecx
       cmp       ecx,4
       jl        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L19
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFB96637F30]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1EE54000290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFB9668E980]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFB96587C60]
       int       3
M00_L22:
       mov       edx,[r14+8]
       cmp       edx,[r14+0C]
       jae       short M00_L25
       mov       rdx,[r14+10]
       mov       ecx,[r14+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M00_L47
       mov       edx,[rdx+rcx*4+10]
       cmp       edx,edi
       jge       short M00_L23
       mov       edi,edx
M00_L23:
       mov       edx,[r14+8]
       inc       edx
       cmp       edx,[r14+0C]
       jae       short M00_L24
       mov       [r14+8],edx
       jmp       short M00_L22
M00_L24:
       mov       edx,[r14+0C]
       mov       [r14+8],edx
       xor       edx,edx
       jne       short M00_L22
       jmp       near ptr M00_L03
M00_L25:
       mov       ecx,[r14+8]
       call      qword ptr [7FFB96637F48]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFB96157E58]
       int       3
M00_L27:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L30
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L29
M00_L28:
       call      qword ptr [7FFB96157A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96637BA0]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFB96587C60]
       int       3
M00_L32:
       mov       edi,[rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L33:
       cmp       [rax+rcx*4],edi
       jle       short M00_L34
       mov       edi,[rax+rcx*4]
M00_L34:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L33
       jmp       near ptr M00_L07
M00_L35:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       jmp       short M00_L37
M00_L36:
       vpmaxsd   xmm0,xmm0,[rax]
M00_L37:
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L36
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       mov       eax,1
       cmp       eax,4
       jge       near ptr M00_L07
M00_L38:
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       ecx,[rbp+rcx*4-70]
       cmp       ecx,edi
       jle       short M00_L39
       mov       ecx,eax
       vmovaps   [rbp-70],xmm0
       mov       edi,[rbp+rcx*4-70]
M00_L39:
       inc       eax
       cmp       eax,4
       jl        short M00_L38
       jmp       near ptr M00_L07
M00_L40:
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       edx,edi
       call      qword ptr [7FFB96637F30]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFB95F35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1EE54000290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFB9668E980]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFB96587C60]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFB9668E980]
       cmp       eax,edi
       jle       short M00_L45
       mov       edi,eax
M00_L45:
       mov       ecx,[r15+8]
       inc       ecx
       cmp       ecx,[r15+0C]
       jae       short M00_L46
       mov       [r15+8],ecx
       jmp       short M00_L44
M00_L46:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       xor       ecx,ecx
       jne       short M00_L44
       jmp       near ptr M00_L07
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1420
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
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
       jne       short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFB95F35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_Enumerable()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1B8]
       test      rsi,rsi
       je        near ptr M00_L17
       mov       edi,1
       mov       r14,offset MT_System.Int32[]
       cmp       [rsi],r14
       jne       near ptr M00_L25
       lea       rax,[rsi+10]
       mov       r8d,[rsi+8]
M00_L00:
       test      edi,edi
       je        near ptr M00_L24
       test      r8d,r8d
       je        near ptr M00_L15
       cmp       r8d,4
       jl        near ptr M00_L21
       cmp       r8d,8
       jl        near ptr M00_L18
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L02
M00_L01:
       vpminsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L01
M00_L02:
       vpminsd   ymm0,ymm0,[rcx]
       vmovd     edi,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovl     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovl     edi,eax
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       cmp       eax,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       cmp       eax,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       cmp       eax,edi
       cmovl     edi,eax
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       cmp       eax,edi
       cmovl     edi,eax
       vextracti128 xmm0,ymm0,1
       vpextrd   eax,xmm0,3
       cmp       eax,edi
       cmovl     edi,eax
M00_L03:
       mov       esi,edi
       mov       rdi,[rbx+1B8]
       test      rdi,rdi
       je        near ptr M00_L17
       mov       r15d,1
       cmp       [rdi],r14
       jne       near ptr M00_L33
       lea       rax,[rdi+10]
       mov       r8d,[rdi+8]
M00_L04:
       test      r15d,r15d
       je        near ptr M00_L16
       test      r8d,r8d
       je        near ptr M00_L15
       cmp       r8d,4
       jl        near ptr M00_L11
       cmp       r8d,8
       jl        near ptr M00_L08
       add       r8d,0FFFFFFF8
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jae       short M00_L06
M00_L05:
       vpmaxsd   ymm0,ymm0,[rax]
       add       rax,20
       cmp       rax,rcx
       jb        short M00_L05
M00_L06:
       vpmaxsd   ymm0,ymm0,[rcx]
       vmovd     r14d,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,1
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,1
       cmp       eax,r14d
       cmovg     r14d,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,2
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,2
       cmp       eax,r14d
       cmovg     r14d,ecx
       vmovaps   ymm1,ymm0
       vpextrd   eax,xmm1,3
       vmovaps   ymm1,ymm0
       vpextrd   ecx,xmm1,3
       cmp       eax,r14d
       cmovg     r14d,ecx
       vextracti128 xmm1,ymm0,1
       vmovd     eax,xmm1
       vextracti128 xmm1,ymm0,1
       vmovd     ecx,xmm1
       cmp       eax,r14d
       cmovg     r14d,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,1
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,1
       cmp       eax,r14d
       cmovg     r14d,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,2
       vextracti128 xmm1,ymm0,1
       vpextrd   ecx,xmm1,2
       cmp       eax,r14d
       cmovg     r14d,ecx
       vextracti128 xmm1,ymm0,1
       vpextrd   eax,xmm1,3
       vextracti128 xmm0,ymm0,1
       vpextrd   ecx,xmm0,3
       cmp       eax,r14d
       cmovg     r14d,ecx
M00_L07:
       mov       [rbp-50],esi
       mov       [rbp-4C],r14d
       mov       rcx,[rbx+90]
       lea       rdx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFB966046C0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       add       rsp,88
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       add       rax,10
       cmp       rax,rcx
       jae       short M00_L10
M00_L09:
       vpmaxsd   xmm0,xmm0,[rax]
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L09
M00_L10:
       vpmaxsd   xmm0,xmm0,[rcx]
       vmovd     r14d,xmm0
       vpextrd   eax,xmm0,1
       cmp       eax,r14d
       cmovg     r14d,eax
       vpextrd   eax,xmm0,2
       cmp       eax,r14d
       cmovg     r14d,eax
       vpextrd   eax,xmm0,3
       cmp       eax,r14d
       cmovg     r14d,eax
       jmp       near ptr M00_L07
M00_L11:
       mov       r14d,[rax]
       mov       ecx,1
       cmp       r8d,1
       jle       near ptr M00_L07
       jmp       short M00_L14
M00_L12:
       mov       r14d,edx
M00_L13:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M00_L07
M00_L14:
       mov       edx,[rax+rcx*4]
       cmp       edx,r14d
       jle       short M00_L13
       jmp       short M00_L12
M00_L15:
       call      qword ptr [7FFB965479C0]
       int       3
M00_L16:
       mov       eax,[rdi+8]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       mov       [rbp-80],rcx
       mov       dword ptr [rbp-78],0FFFFFFFF
       mov       [rbp-74],eax
       mov       [rbp-70],rdi
       mov       eax,[rbp-78]
       inc       eax
       mov       ecx,[rbp-74]
       cmp       eax,ecx
       jb        near ptr M00_L37
       mov       [rbp-78],ecx
       call      qword ptr [7FFB965479C0]
       int       3
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFB96127E58]
       int       3
M00_L18:
       add       r8d,0FFFFFFFC
       movsxd    rcx,r8d
       lea       rcx,[rax+rcx*4]
       vmovups   xmm0,[rax]
       add       rax,10
       cmp       rax,rcx
       jae       short M00_L20
M00_L19:
       vpminsd   xmm0,xmm0,[rax]
       add       rax,10
       cmp       rax,rcx
       jb        short M00_L19
M00_L20:
       vpminsd   xmm0,xmm0,[rcx]
       vmovd     edi,xmm0
       vpextrd   eax,xmm0,1
       cmp       eax,edi
       cmovl     edi,eax
       vpextrd   eax,xmm0,2
       cmp       eax,edi
       cmovl     edi,eax
       vpextrd   eax,xmm0,3
       cmp       eax,edi
       cmovl     edi,eax
       jmp       near ptr M00_L03
M00_L21:
       mov       edi,[rax]
       mov       ecx,1
       cmp       r8d,1
       jle       near ptr M00_L03
       jmp       short M00_L23
M00_L22:
       inc       ecx
       cmp       ecx,r8d
       jge       near ptr M00_L03
M00_L23:
       mov       edx,[rax+rcx*4]
       cmp       edx,edi
       jge       short M00_L22
       mov       edi,edx
       jmp       short M00_L22
M00_L24:
       mov       eax,[rsi+8]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       mov       [rbp-68],rcx
       mov       dword ptr [rbp-60],0FFFFFFFF
       mov       [rbp-5C],eax
       mov       [rbp-58],rsi
       mov       eax,[rbp-60]
       inc       eax
       mov       ecx,[rbp-5C]
       cmp       eax,ecx
       jb        short M00_L27
       mov       [rbp-60],ecx
       call      qword ptr [7FFB965479C0]
       int       3
M00_L25:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rsi],rdx
       jne       short M00_L26
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jb        near ptr M00_L34
       add       rcx,10
       mov       [rbp-90],rcx
       mov       [rbp-88],edx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-38]
       call      qword ptr [7FFB96607B40]
       mov       rax,[rbp-38]
       mov       r8d,[rbp-30]
       jmp       near ptr M00_L00
M00_L26:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L27:
       mov       [rbp-60],eax
       mov       edx,[rbp-60]
       cmp       edx,[rbp-5C]
       jae       short M00_L29
       mov       rcx,[rbp-58]
       cmp       edx,[rcx+8]
       jae       near ptr M00_L43
       mov       edi,[rcx+rdx*4+10]
       mov       edx,[rbp-60]
       inc       edx
       cmp       edx,[rbp-5C]
       jae       short M00_L32
M00_L28:
       mov       [rbp-60],edx
       mov       edx,[rbp-60]
       mov       ecx,[rbp-5C]
       cmp       edx,ecx
       jb        short M00_L30
M00_L29:
       mov       ecx,[rbp-60]
       call      qword ptr [7FFB96607DC8]
       int       3
M00_L30:
       mov       rax,[rbp-58]
       mov       r8d,edx
       cmp       r8d,[rax+8]
       jae       near ptr M00_L43
       mov       eax,[rax+r8*4+10]
       cmp       eax,edi
       jge       short M00_L31
       mov       edi,eax
M00_L31:
       inc       edx
       cmp       edx,ecx
       jb        short M00_L28
M00_L32:
       mov       edx,[rbp-5C]
       mov       [rbp-60],edx
       jmp       near ptr M00_L03
M00_L33:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rdi],rdx
       jne       short M00_L36
       mov       edx,[rdi+10]
       mov       rcx,[rdi+8]
       cmp       [rcx+8],edx
       jae       short M00_L35
M00_L34:
       call      qword ptr [7FFB96127A08]
       int       3
M00_L35:
       add       rcx,10
       mov       [rbp-90],rcx
       mov       [rbp-88],edx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFB96607B40]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L36:
       xor       eax,eax
       xor       r8d,r8d
       xor       r15d,r15d
       jmp       near ptr M00_L04
M00_L37:
       mov       [rbp-78],eax
       mov       ecx,[rbp-78]
       cmp       ecx,[rbp-74]
       jae       short M00_L39
       mov       rdx,[rbp-70]
       cmp       ecx,[rdx+8]
       jae       short M00_L43
       mov       r14d,[rdx+rcx*4+10]
       mov       ecx,[rbp-78]
       inc       ecx
       cmp       ecx,[rbp-74]
       jae       short M00_L42
M00_L38:
       mov       [rbp-78],ecx
       mov       ecx,[rbp-78]
       mov       edx,[rbp-74]
       cmp       ecx,edx
       jb        short M00_L40
M00_L39:
       mov       ecx,[rbp-78]
       call      qword ptr [7FFB96607DC8]
       int       3
M00_L40:
       mov       rax,[rbp-70]
       mov       r8d,ecx
       cmp       r8d,[rax+8]
       jae       short M00_L43
       mov       eax,[rax+r8*4+10]
       cmp       eax,r14d
       jle       short M00_L41
       mov       r14d,eax
M00_L41:
       inc       ecx
       cmp       ecx,edx
       jb        short M00_L38
M00_L42:
       mov       ecx,[rbp-74]
       mov       [rbp-78],ecx
       jmp       near ptr M00_L07
M00_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1459
```
```assembly
; BenchmarkDotNet.Engines.Consumer.Consume[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       mov       rcx,rdx
       jmp       qword ptr [7FFB96604708]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
; Total bytes of code 9
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L05
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L03
M00_L00:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB9657CD38]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L04
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L03:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L01
       mov       r8d,r11d
       jmp       short M00_L01
M00_L04:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L05
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L03
M00_L00:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966149D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L04
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L03:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L01
       mov       r8d,r11d
       jmp       short M00_L01
M00_L04:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L05
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L03
M00_L00:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966340D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L04
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L03:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L01
       mov       r8d,r11d
       jmp       short M00_L01
M00_L04:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L05
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jg        short M00_L03
M00_L00:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966148B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L01:
       mov       r8d,r11d
       jmp       short M00_L04
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jle       short M00_L00
M00_L03:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jg        short M00_L01
M00_L04:
       cmp       r10d,r11d
       jge       short M00_L02
       mov       r10d,r11d
       jmp       short M00_L02
M00_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966349A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966449A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966149A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32_ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
       mov       edx,[rax+8]
       test      edx,edx
       je        short M00_L06
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,1
       jle       short M00_L03
M00_L00:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jg        short M00_L04
M00_L01:
       cmp       r10d,r11d
       jl        short M00_L05
M00_L02:
       inc       r9d
       cmp       edx,r9d
       jg        short M00_L00
M00_L03:
       mov       [rsp+20],r8d
       mov       [rsp+24],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFB966149A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       add       rsp,28
       ret
M00_L04:
       mov       r8d,r11d
       jmp       short M00_L01
M00_L05:
       mov       r10d,r11d
       jmp       short M00_L02
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 111
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966348B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96587798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9663CAB0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,27CF8156FB8
       call      qword ptr [7FFB96637BA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96624990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96577780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9662CAB0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,22AB0826FB8
       call      qword ptr [7FFB96627BA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966248B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96577798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9662CAB0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,18145266FB8
       call      qword ptr [7FFB96627CC0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB9654CCF0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB964BFAB0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB965F5338]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1E39ABC6FB8
       call      qword ptr [7FFB965F5350]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966349A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96587798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9663CAB0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,282BF6E6FB8
       call      qword ptr [7FFB96637BA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966342A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96577048]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9663C468]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1C727856FB8
       call      qword ptr [7FFB96637558]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB96624960]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96577750]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9662C960]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,21CAB726FB8
       call      qword ptr [7FFB96627B88]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMax_Int32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1B8]
       test      rax,rax
       je        near ptr M00_L18
       mov       edx,[rax+8]
       mov       r8d,edx
       test      r8d,r8d
       setg      r8b
       movzx     r8d,r8b
       test      r8d,r8d
       je        near ptr M00_L18
       mov       r8d,edx
       cmp       r8d,1
       je        near ptr M00_L20
       cmp       r8d,8
       jl        near ptr M00_L21
       mov       r10d,4
       mov       r9d,2
       mov       r11d,1
       cmp       r8d,18
       cmovl     r9d,r11d
       cmp       r8d,100
       cmovl     r10d,r9d
       mov       r8d,edx
       lea       r9,[rax+10]
       vmovups   ymm0,[r9]
       vmovaps   ymm1,ymm0
       mov       r11d,8
       cmp       r10d,4
       jne       near ptr M00_L15
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm2
       vmovaps   ymm4,ymm2
       vmovaps   ymm5,ymm2
       vmovaps   ymm6,ymm2
       vmovaps   ymm7,ymm2
       mov       r10d,r8d
       sub       r10d,20
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        near ptr M00_L01
M00_L00:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm8
       vpmaxsd   ymm1,ymm1,ymm8
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm2,ymm8,ymm2
       vpmaxsd   ymm3,ymm8,ymm3
       mov       ebx,r11d
       add       ebx,10
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm4,ymm8,ymm4
       vpmaxsd   ymm5,ymm8,ymm5
       mov       ebx,r11d
       add       ebx,18
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm8,[r9+rbx*4]
       vpminsd   ymm6,ymm8,ymm6
       vpmaxsd   ymm7,ymm8,ymm7
       add       r11d,20
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       near ptr M00_L00
M00_L01:
       vpminsd   ymm0,ymm0,ymm2
       vpminsd   ymm2,ymm4,ymm6
       vpminsd   ymm0,ymm2,ymm0
       vpmaxsd   ymm1,ymm1,ymm3
       vpmaxsd   ymm2,ymm5,ymm7
       vpmaxsd   ymm1,ymm2,ymm1
M00_L02:
       sub       r8d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jl        short M00_L04
M00_L03:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       r10d,r11d
       vmovups   ymm2,[r9+r10*4]
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm2
       add       r11d,8
       jo        near ptr M00_L27
       cmp       r8d,r11d
       jge       short M00_L03
M00_L04:
       mov       r8d,r11d
       vmovaps   ymm2,ymm0
       vextracti128 xmm0,ymm0,1
       vpminsd   xmm0,xmm0,xmm2
       vmovaps   ymm2,ymm1
       vextracti128 xmm1,ymm1,1
       vpmaxsd   xmm1,xmm1,xmm2
       vpsrldq   xmm2,xmm0,8
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,8
       vpmaxsd   xmm1,xmm2,xmm1
       vpsrldq   xmm2,xmm0,4
       vpminsd   xmm0,xmm2,xmm0
       vpsrldq   xmm2,xmm1,4
       vpmaxsd   xmm1,xmm2,xmm1
       vmovd     r10d,xmm0
       vmovd     r9d,xmm1
       cmp       edx,r8d
       jle       short M00_L13
       test      r8d,r8d
       jl        short M00_L11
       jmp       short M00_L07
       nop
M00_L05:
       cmp       r9d,r11d
       jl        short M00_L08
M00_L06:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L07:
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L05
       mov       r10d,ebx
       jmp       short M00_L05
M00_L08:
       mov       r9d,r11d
       jmp       short M00_L06
M00_L09:
       cmp       r9d,r11d
       jl        short M00_L12
M00_L10:
       add       r8d,1
       jo        near ptr M00_L27
       cmp       edx,r8d
       jle       short M00_L13
M00_L11:
       cmp       r8d,edx
       jae       near ptr M00_L26
       mov       r11d,r8d
       mov       r11d,[rax+r11*4+10]
       mov       ebx,r11d
       cmp       r10d,ebx
       jle       short M00_L09
       mov       r10d,ebx
       jmp       short M00_L09
M00_L12:
       mov       r9d,r11d
       jmp       short M00_L10
M00_L13:
       mov       r8d,r10d
       mov       r10d,r9d
M00_L14:
       mov       [rsp+28],r8d
       mov       [rsp+2C],r10d
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFB966449A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       nop
       vzeroupper
       vmovaps   xmm6,[rsp+50]
       vmovaps   xmm7,[rsp+40]
       vmovaps   xmm8,[rsp+30]
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M00_L15:
       cmp       r10d,2
       jne       near ptr M00_L02
       vmovaps   ymm2,ymm0
       vmovaps   ymm3,ymm0
       mov       r10d,r8d
       sub       r10d,10
       jo        near ptr M00_L27
       cmp       r10d,8
       jl        short M00_L17
M00_L16:
       test      r11d,r11d
       jl        near ptr M00_L27
       mov       ebx,r11d
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm0,ymm0,ymm4
       vpmaxsd   ymm1,ymm1,ymm4
       mov       ebx,r11d
       add       ebx,8
       jo        near ptr M00_L27
       test      ebx,ebx
       jl        near ptr M00_L27
       vmovups   ymm4,[r9+rbx*4]
       vpminsd   ymm2,ymm4,ymm2
       vpmaxsd   ymm3,ymm4,ymm3
       add       r11d,10
       jo        near ptr M00_L27
       cmp       r10d,r11d
       jge       short M00_L16
M00_L17:
       vpminsd   ymm0,ymm0,ymm2
       vpmaxsd   ymm1,ymm1,ymm3
       jmp       near ptr M00_L02
M00_L18:
       call      qword ptr [7FFB96597798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFB9664CA98]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1E5B71E6FB8
       call      qword ptr [7FFB96647BA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       r8d,[rax+10]
       mov       r10d,[rax+10]
       jmp       near ptr M00_L14
M00_L21:
       test      edx,edx
       je        short M00_L26
       mov       r8d,[rax+10]
       mov       r10d,r8d
       mov       r9d,1
       cmp       edx,r9d
       jle       short M00_L25
M00_L22:
       mov       r11d,[rax+r9*4+10]
       cmp       r8d,r11d
       jle       short M00_L23
       mov       r8d,r11d
M00_L23:
       cmp       r10d,r11d
       jge       short M00_L24
       mov       r10d,r11d
M00_L24:
       add       r9d,1
       jo        short M00_L27
       cmp       edx,r9d
       jg        short M00_L22
M00_L25:
       jmp       near ptr M00_L14
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 997
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
       ret
; Total bytes of code 1
```

