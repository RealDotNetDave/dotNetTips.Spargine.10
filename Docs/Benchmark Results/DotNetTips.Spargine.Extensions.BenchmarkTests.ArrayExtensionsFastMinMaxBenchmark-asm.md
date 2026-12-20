## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       jmp       short M00_L05
M00_L02:
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E567990]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E6243A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
       nop
       vzeroupper
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L03:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     edi,byte ptr [rbp+rcx-70]
M00_L04:
       inc       eax
       cmp       eax,20
       jge       short M00_L02
M00_L05:
       mov       ecx,eax
       vmovups   [rbp-70],ymm0
       movzx     ecx,byte ptr [rbp+rcx-70]
       cmp       ecx,edi
       jge       short M00_L04
       jmp       short M00_L03
M00_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rsi],rdx
       jne       short M00_L08
       mov       edx,[rsi+10]
       mov       rcx,[rsi+8]
       cmp       [rcx+8],edx
       jae       short M00_L07
       call      qword ptr [7FFD6E13C2A0]
       int       3
M00_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E37D710]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFD6E567618]
       int       3
M00_L10:
       movzx     edi,byte ptr [rax]
       mov       ecx,1
       cmp       ecx,r8d
       jge       near ptr M00_L02
M00_L11:
       movzx     edx,byte ptr [rax+rcx]
       cmp       edx,edi
       jge       short M00_L12
       movzx     edi,byte ptr [rax+rcx]
M00_L12:
       inc       ecx
       cmp       ecx,r8d
       jl        short M00_L11
       jmp       near ptr M00_L02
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
       jge       near ptr M00_L02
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
       jmp       near ptr M00_L02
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
       call      qword ptr [7FFD6E62F468]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1DD53402310
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E73DDB0]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E567618]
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
       jmp       near ptr M00_L02
M00_L26:
       mov       ecx,[r14+8]
       call      qword ptr [7FFD6E62F480]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E13C6F0]
       int       3
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 743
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
       call      qword ptr [7FFD6E13C6F0]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFD6E13C2A0]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E37D710]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFD6E567618]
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
       mov       r11,7FFD6DE61078
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE61080
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E567618]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE61088
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE61098
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE61090
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE610A0
       call      qword ptr [r11]
       jmp       near ptr M01_L04
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE610A0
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
       jmp       qword ptr [7FFD6DF15C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E54C018]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E5F48E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E107A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E33CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E547C90]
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
       call      qword ptr [7FFD6E5FCDB0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DEE5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1B95EC00290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E6F2720]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E547C90]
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
       call      qword ptr [7FFD6E5FCDC8]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E107E58]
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
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L09
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L09:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E33CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFD6E547C90]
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
       mov       r11,7FFD6DE30FD8
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE30FE0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E547C90]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE30FE8
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE30FF8
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE30FF0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE31000
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE31000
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
       jmp       qword ptr [7FFD6DEE5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E55C000]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E6048D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E34CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E557C78]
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
       call      qword ptr [7FFD6E60CD80]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,2A4B9000290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E7027F0]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E557C78]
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
       call      qword ptr [7FFD6E60CD98]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E117E58]
       int       3
M01_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L09
       call      qword ptr [7FFD6E117A08]
       int       3
M01_L09:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E34CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFD6E557C78]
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
       mov       r11,7FFD6DE40FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E557C78]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L06
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF8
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
       jmp       qword ptr [7FFD6DEF5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E55C000]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E6048D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E34CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E557C78]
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
       call      qword ptr [7FFD6E60CD80]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1B932402288
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E702E38]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E557C78]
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
       call      qword ptr [7FFD6E60CD98]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E117E58]
       int       3
M01_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L09
       call      qword ptr [7FFD6E117A08]
       int       3
M01_L09:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E34CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L11:
       call      qword ptr [7FFD6E557C78]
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
       mov       r11,7FFD6DE40FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E557C78]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L06
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF8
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
       jmp       qword ptr [7FFD6DEF5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       jmp       short M00_L06
M00_L03:
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E56C000]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E6149A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E127A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E35CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E567C78]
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
       call      qword ptr [7FFD6E61CD80]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DF05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,175D0400290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E712E38]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E567C78]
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
       call      qword ptr [7FFD6E61CD98]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E127E58]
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
       call      qword ptr [7FFD6E127E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFD6E127A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E35CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFD6E567C78]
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
       mov       r11,7FFD6DE50FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E567C78]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FF8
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
       jmp       qword ptr [7FFD6DF05C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E56C000]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E6149C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E127A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E35CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E567C78]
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
       call      qword ptr [7FFD6E61CD80]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DF05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1EA86800290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E713738]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E567C78]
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
       call      qword ptr [7FFD6E61CD98]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E127E58]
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
       call      qword ptr [7FFD6E127E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFD6E127A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E35CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFD6E567C78]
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
       mov       r11,7FFD6DE50FD0
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FD8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E567C78]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FE0
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FF0
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FE8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FF8
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50FF8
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
       jmp       qword ptr [7FFD6DF05C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E55C018]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E6049D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E34CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E557C90]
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
       call      qword ptr [7FFD6E60CD68]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1F677C00290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E702BE0]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E557C90]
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
       call      qword ptr [7FFD6E60CD80]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E117E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFD6E117A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E34CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFD6E557C90]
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
       mov       r11,7FFD6DE40FD8
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FE0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E557C90]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FE8
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF8
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE40FF0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE41000
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE41000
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
       jmp       qword ptr [7FFD6DEF5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteEnumerable()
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
       mov       rsi,[rbx+1B8]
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
       mov       rcx,[rbx+1B8]
       test      rcx,rcx
       je        near ptr M00_L27
       call      qword ptr [7FFD6E56C030]; System.Linq.Enumerable.MinMaxInteger[[System.Byte, System.Private.CoreLib],[System.Linq.Enumerable+MaxCalc`1[[System.Byte, System.Private.CoreLib]], System.Linq]](System.Collections.Generic.IEnumerable`1<Byte>)
       movzx     ecx,dil
       mov       [rbp-38],cl
       mov       [rbp-37],al
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-38]
       call      qword ptr [7FFD6E635188]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E127A08]
       int       3
M00_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E35CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M00_L00
M00_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L00
M00_L10:
       call      qword ptr [7FFD6E567CA8]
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
       call      qword ptr [7FFD6E63D518]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L21
M00_L20:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Byte>
       call      qword ptr [7FFD6DF05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1EA3FC00290
       mov       r14,[rax]
M00_L21:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L22
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E70D2C0]
       mov       edi,eax
       jmp       short M00_L24
M00_L22:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E567CA8]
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
       call      qword ptr [7FFD6E63D530]
       int       3
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFD6E127E58]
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
       call      qword ptr [7FFD6E127E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Byte>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFD6E127A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-30],rcx
       mov       [rbp-28],edx
       lea       rdx,[rbp-30]
       lea       rcx,[rbp-20]
       call      qword ptr [7FFD6E35CE88]; System.Span`1[[System.Byte, System.Private.CoreLib]].op_Implicit(System.Span`1<Byte>)
       mov       rax,[rbp-20]
       mov       r8d,[rbp-18]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFD6E567CA8]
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
       mov       r11,7FFD6DE50F70
       call      qword ptr [r11]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50F78
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L21
       call      qword ptr [7FFD6E567CA8]
       int       3
M01_L21:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50F80
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M01_L23
M01_L22:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50F90
       call      qword ptr [r11]
       cmp       eax,esi
       jle       short M01_L23
       mov       esi,eax
M01_L23:
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50F88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L22
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50F98
       call      qword ptr [r11]
       jmp       near ptr M01_L05
       sub       rsp,28
       cmp       qword ptr [rbp-58],0
       je        short M01_L24
       mov       rcx,[rbp-58]
       mov       r11,7FFD6DE50F98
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
       jmp       qword ptr [7FFD6DF05C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E6141B0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E604A08]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E6349F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E634168]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E6249D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E6149D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E6248E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByteForLoop()
       sub       rsp,28
       mov       rax,[rcx+1B8]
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
       call      qword ptr [7FFD6E6451A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E6048E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E5577C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E60CAB0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23A4CB56FB8
       call      qword ptr [7FFD6E607D38]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E5F48D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E5477B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E5FCA98]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,28449D56FB8
       call      qword ptr [7FFD6E5F7C00]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E6245D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E5673C0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E62C510]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,25302CA6FB8
       call      qword ptr [7FFD6E627720]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E54CD38]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E4BFAE0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E5F5500]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,162E88F6FB8
       call      qword ptr [7FFD6E5F5518]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E56CD50]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E4DFB10]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E615380]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,21066F26FB8
       call      qword ptr [7FFD6E615398]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E604120]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E546EC8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E60C498]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1D23EEC6FB8
       call      qword ptr [7FFD6E607720]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E6249C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E5777C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E62CAB0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2A35B0B6FB8
       call      qword ptr [7FFD6E627CC0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxByte()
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
       call      qword ptr [7FFD6E56D4E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Byte, System.Private.CoreLib],[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Byte,Byte> ByRef)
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
       call      qword ptr [7FFD6E4DFAF8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E625AD0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2AB6BA86FB8
       call      qword ptr [7FFD6E565950]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D158]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D278]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E5F49D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D260]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E547C90]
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
       mov       r11,7FFD6DE30C80
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E547C90]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C90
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
       mov       r11,7FFD6DE30CA0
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
       mov       r11,7FFD6DE30C98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30CA8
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
       mov       r11,7FFD6DE30CA8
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
       call      qword ptr [7FFD6E107E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E107A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D260]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E547C90]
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
       mov       r11,7FFD6DE30CB0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E547C90]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CC0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CC8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CD0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CD8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CE0
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CE8
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CE8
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E56CD50]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E56CE70]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E6245D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E137E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E137A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE58]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E567840]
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
       mov       r11,7FFD6DE60C20
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60C28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E567840]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60C30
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
       mov       r11,7FFD6DE60C40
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
       mov       r11,7FFD6DE60C38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60C48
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
       mov       r11,7FFD6DE60C48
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
       call      qword ptr [7FFD6E137E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E137A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE58]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E567840]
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
       mov       r11,7FFD6DE60C50
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C58
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E567840]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C60
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C68
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C70
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C78
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C80
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C88
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C88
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E5654D0]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E5655F0]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E56CD50]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E137E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E137A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E5655D8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E4DFFC0]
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
       mov       r11,7FFD6DE60B38
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60B40
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E4DFFC0]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60B48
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
       mov       r11,7FFD6DE60B58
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
       mov       r11,7FFD6DE60B50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60B60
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
       mov       r11,7FFD6DE60B60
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
       call      qword ptr [7FFD6E137E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E137A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E5655D8]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E4DFFC0]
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
       mov       r11,7FFD6DE60B68
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60B70
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E4DFFC0]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60B78
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60B80
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60B88
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60B90
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60B98
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60BA0
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60BA0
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D140]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D260]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E5F48D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D248]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E547C78]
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
       mov       r11,7FFD6DE30C18
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E547C78]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C28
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
       mov       r11,7FFD6DE30C38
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
       mov       r11,7FFD6DE30C30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C40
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
       mov       r11,7FFD6DE30C40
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
       call      qword ptr [7FFD6E107E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E107A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D248]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E547C78]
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
       mov       r11,7FFD6DE30C48
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E547C78]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C58
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C60
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C68
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomisd  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C70
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C78
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C80
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30C80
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E56CD08]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E56CE28]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E624588]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E5677F8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE60D30
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E5677F8]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D40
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
       mov       r11,7FFD6DE60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D50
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
       mov       r11,7FFD6DE60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D58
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
       call      qword ptr [7FFD6E137E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E137A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE10]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE60D58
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
       call      qword ptr [7FFD6E5677F8]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE60CF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E5677F8]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D10
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D20
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D18
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D28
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
       call      qword ptr [7FFD6E137E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E137A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE10]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE60D28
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D158]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D278]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E5F49D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E547C90]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE30CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E547C90]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30D00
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
       mov       r11,7FFD6DE30D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30D10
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
       mov       r11,7FFD6DE30D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30D18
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
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D260]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE30D18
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
       call      qword ptr [7FFD6E547C90]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE30D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E547C90]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D50
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D58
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
       call      qword ptr [7FFD6E107E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E107A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D260]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE30D58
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D158]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E54D278]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E5F49D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E547C90]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE30CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E547C90]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30D00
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
       mov       r11,7FFD6DE30D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30D10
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
       mov       r11,7FFD6DE30D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30D18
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
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D260]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE30D18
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
       call      qword ptr [7FFD6E547C90]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE30D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E547C90]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D50
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30D58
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
       call      qword ptr [7FFD6E107E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E107A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54D260]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE30D58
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E55D170]; System.Linq.Enumerable.MinFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1C0]
       call      qword ptr [7FFD6E55D290]; System.Linq.Enumerable.MaxFloat[[System.Double, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Double>)
       vmovsd    qword ptr [rsp+20],xmm6
       vmovsd    qword ptr [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+20]
       call      qword ptr [7FFD6E625188]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E557CA8]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE40CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E557CA8]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D00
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
       mov       r11,7FFD6DE40D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D10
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
       mov       r11,7FFD6DE40D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovsd    qword ptr [rbp-38],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D18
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
       call      qword ptr [7FFD6E117E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E117A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E55D278]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE40D18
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
       call      qword ptr [7FFD6E557CA8]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE40D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E557CA8]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomisd  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D50
       call      qword ptr [r11]
       vucomisd  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D58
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
       call      qword ptr [7FFD6E117E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Double>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E117A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E55D278]; System.Span`1[[System.Double, System.Private.CoreLib]].op_Implicit(System.Span`1<Double>)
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
       mov       r11,7FFD6DE40D58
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E6349C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E5F4A08]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E6149C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E6048D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E6045A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E6240F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E6149D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDoubleForLoop()
       sub       rsp,38
       mov       rax,[rcx+1C0]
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
       call      qword ptr [7FFD6E53D4B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E614870]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E567750]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E61CA50]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,21C828E6FB8
       call      qword ptr [7FFD6E617B10]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E56CD98]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E4DFB40]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E615578]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1F440A76FB8
       call      qword ptr [7FFD6E615590]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E6144B0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E547390]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E61C510]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,265950F6FB8
       call      qword ptr [7FFD6E6176F0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E624990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E577798]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E62CAE0]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2EFB4896FB8
       call      qword ptr [7FFD6E627C18]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E614570]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E557318]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E61C960]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2DCFDFE6FB8
       call      qword ptr [7FFD6E617B40]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E6048E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E5577C8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E60CAC8]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2739DB16FB8
       call      qword ptr [7FFD6E607CA8]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E6349F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E5877E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E63CAE0]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,294B5DF6FB8
       call      qword ptr [7FFD6E637BA0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxDouble()
       push      rsi
       push      rbx
       sub       rsp,38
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
       call      qword ptr [7FFD6E614D38]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Double, System.Private.CoreLib],[System.Double, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Double,Double> ByRef)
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
       call      qword ptr [7FFD6E557348]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E61D080]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,258EE516FB8
       call      qword ptr [7FFD6E55D1A0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E54CB28]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E54CE28]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E5F49C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54CE10]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E547C78]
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
       mov       r11,7FFD6DE30C80
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C88
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E547C78]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30C90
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
       mov       r11,7FFD6DE30CA0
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
       mov       r11,7FFD6DE30C98
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30CA8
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
       mov       r11,7FFD6DE30CA8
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
       call      qword ptr [7FFD6E107E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E107A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E54CE10]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E547C78]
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
       mov       r11,7FFD6DE30CB0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CB8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E547C78]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CC0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CC8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CD0
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomiss  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CD8
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CE0
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CE8
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30CE8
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E534EA0]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E5351A0]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E53CC48]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       je        short M01_L06
       nop       dword ptr [rax]
       mov       esi,1
       mov       rdx,offset MT_System.Single[]
       cmp       [rbx],rdx
       jne       short M01_L07
       lea       rax,[rbx+10]
       mov       r8d,[rbx+8]
M01_L00:
       test      esi,esi
       je        near ptr M01_L12
       test      r8d,r8d
       je        near ptr M01_L10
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
       nop       dword ptr [rax+rax]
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
       jmp       short M01_L11
M01_L06:
       mov       ecx,11
       call      qword ptr [7FFD6E107E58]
       int       3
M01_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L08
       call      qword ptr [7FFD6E107A08]
       int       3
M01_L08:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E535188]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L10:
       call      qword ptr [7FFD6E4AFFA8]
       int       3
M01_L11:
       vmovaps   xmm6,[rsp+50]
       add       rsp,60
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L12:
       mov       rcx,rbx
       mov       r11,7FFD6DE30B38
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30B40
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L13
       call      qword ptr [7FFD6E4AFFA8]
       int       3
M01_L13:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30B48
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M01_L14
       je        short M01_L17
M01_L14:
       vmovss    dword ptr [rbp-34],xmm6
       jmp       short M01_L19
M01_L15:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30B58
       call      qword ptr [r11]
       vucomiss  xmm6,xmm0
       jbe       short M01_L16
       vmovaps   xmm6,xmm0
       jmp       short M01_L17
M01_L16:
       vucomiss  xmm0,xmm0
       jp        short M01_L18
       jne       short M01_L18
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30B50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L15
       jmp       short M01_L14
M01_L18:
       vmovss    dword ptr [rbp-34],xmm0
M01_L19:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30B60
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
       je        short M01_L20
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE30B60
       call      qword ptr [r11]
M01_L20:
       nop
       add       rsp,28
       ret
; Total bytes of code 496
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
       call      qword ptr [7FFD6E107E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E107A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E535188]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E4AFFA8]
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
       mov       r11,7FFD6DE30B68
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30B70
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E4AFFA8]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30B78
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30B80
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30B88
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomiss  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30B90
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30B98
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30BA0
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE30BA0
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56C708]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56CA08]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E624588]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E137E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E137A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56C9F0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E567810]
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
       mov       r11,7FFD6DE60C20
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60C28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E567810]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60C30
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
       mov       r11,7FFD6DE60C40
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
       mov       r11,7FFD6DE60C38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60C48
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
       mov       r11,7FFD6DE60C48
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
       call      qword ptr [7FFD6E137E58]
       int       3
M02_L08:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L10
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L09
       call      qword ptr [7FFD6E137A08]
       int       3
M02_L09:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56C9F0]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L10:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L11:
       call      qword ptr [7FFD6E567810]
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
       mov       r11,7FFD6DE60C50
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C58
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       call      qword ptr [7FFD6E567810]
       int       3
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C60
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L16:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C68
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L19
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C70
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L17:
       vucomiss  xmm6,xmm6
       jp        short M02_L16
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C78
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L19
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C80
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L18
       vmovaps   xmm6,xmm0
       jmp       short M02_L18
M02_L19:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C88
       call      qword ptr [r11]
       jmp       near ptr M02_L05
M02_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L21
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60C88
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56CB28]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56CE28]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E6148D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E127E58]
       int       3
M01_L06:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L08
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L07
       call      qword ptr [7FFD6E127A08]
       int       3
M01_L07:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE10]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M01_L00
M01_L08:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M01_L00
M01_L09:
       call      qword ptr [7FFD6E567C78]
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
       mov       r11,7FFD6DE50C18
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50C20
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L12
       call      qword ptr [7FFD6E567C78]
       int       3
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50C28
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
       mov       r11,7FFD6DE50C38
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
       mov       r11,7FFD6DE50C30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L14
       jmp       short M01_L13
M01_L17:
       vmovss    dword ptr [rbp-34],xmm0
M01_L18:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50C40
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
       mov       r11,7FFD6DE50C40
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
       call      qword ptr [7FFD6E127E58]
       int       3
M02_L07:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L09
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L08
       call      qword ptr [7FFD6E127A08]
       int       3
M02_L08:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE10]
       mov       rax,[rbp-30]
       mov       r8d,[rbp-28]
       jmp       near ptr M02_L00
M02_L09:
       xor       eax,eax
       xor       r8d,r8d
       xor       esi,esi
       jmp       near ptr M02_L00
M02_L10:
       call      qword ptr [7FFD6E567C78]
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
       mov       r11,7FFD6DE50C48
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L14
       call      qword ptr [7FFD6E567C78]
       int       3
M02_L14:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C58
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       jmp       short M02_L16
M02_L15:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C60
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C68
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
M02_L16:
       vucomiss  xmm6,xmm6
       jp        short M02_L15
M02_L17:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C70
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L18
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C78
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       jbe       short M02_L17
       vmovaps   xmm6,xmm0
       jmp       short M02_L17
M02_L18:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C80
       call      qword ptr [r11]
       jmp       near ptr M02_L03
M02_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M02_L20
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50C80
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56C720]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56CA20]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E6244C8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E567828]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE60CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E567828]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D00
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
       mov       r11,7FFD6DE60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D10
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
       mov       r11,7FFD6DE60D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE60D18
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
       call      qword ptr [7FFD6E137E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E137A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CA08]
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
       mov       r11,7FFD6DE60D18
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
       call      qword ptr [7FFD6E567828]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE60D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E567828]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D50
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE60D58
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
       call      qword ptr [7FFD6E137E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E137A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CA08]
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
       mov       r11,7FFD6DE60D58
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E55CB28]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E55CE28]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E6049A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E557C78]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE40CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E557C78]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D00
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
       mov       r11,7FFD6DE40D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D10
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
       mov       r11,7FFD6DE40D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D18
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
       call      qword ptr [7FFD6E117E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E117A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E55CE10]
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
       mov       r11,7FFD6DE40D18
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
       call      qword ptr [7FFD6E557C78]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE40D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E557C78]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D50
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D58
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
       call      qword ptr [7FFD6E117E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E117A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E55CE10]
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
       mov       r11,7FFD6DE40D58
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56CB40]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E56CE40]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E6148E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E567C90]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE50CF0
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E567C90]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50D00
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
       mov       r11,7FFD6DE50D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50D10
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
       mov       r11,7FFD6DE50D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE50D18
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
       call      qword ptr [7FFD6E127E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E127A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE28]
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
       mov       r11,7FFD6DE50D18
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
       call      qword ptr [7FFD6E567C90]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE50D20
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D28
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E567C90]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D30
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D38
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D40
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D50
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE50D58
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
       call      qword ptr [7FFD6E127E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E127A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E56CE28]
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
       mov       r11,7FFD6DE50D58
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleEnumerable()
       push      rbx
       sub       rsp,40
       vmovaps   [rsp+30],xmm6
       mov       rbx,rcx
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E55CB40]; System.Linq.Enumerable.MinFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovaps   xmm6,xmm0
       mov       rcx,[rbx+1D0]
       call      qword ptr [7FFD6E55CE40]; System.Linq.Enumerable.MaxFloat[[System.Single, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<Single>)
       vmovss    dword ptr [rsp+28],xmm6
       vmovss    dword ptr [rsp+2C],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFD6E625080]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E557C90]
       int       3
M01_L07:
       mov       rcx,rbx
       mov       r11,7FFD6DE40D30
       call      qword ptr [r11]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D38
       call      qword ptr [r11]
       test      eax,eax
       jne       short M01_L08
       call      qword ptr [7FFD6E557C90]
       int       3
M01_L08:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D40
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
       mov       r11,7FFD6DE40D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
M01_L12:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D50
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
       mov       r11,7FFD6DE40D48
       call      qword ptr [r11]
       test      eax,eax
       je        short M01_L14
       jmp       short M01_L12
M01_L16:
       vmovss    dword ptr [rbp-34],xmm0
M01_L17:
       mov       rcx,[rbp-50]
       mov       r11,7FFD6DE40D58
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
       call      qword ptr [7FFD6E117E58]
       int       3
M01_L19:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M01_L21
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M01_L20
       call      qword ptr [7FFD6E117A08]
       int       3
M01_L20:
       add       rcx,10
       mov       [rbp-48],rcx
       mov       [rbp-40],edx
       lea       rdx,[rbp-48]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E55CE28]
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
       mov       r11,7FFD6DE40D58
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
       call      qword ptr [7FFD6E557C90]
       int       3
M02_L06:
       mov       rcx,rbx
       mov       r11,7FFD6DE40CF0
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40CF8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L07
       call      qword ptr [7FFD6E557C90]
       int       3
M02_L07:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D00
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       je        short M02_L11
M02_L08:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D08
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D10
       call      qword ptr [r11]
       vmovaps   xmm6,xmm0
       vucomiss  xmm6,xmm6
       jp        short M02_L08
       jmp       short M02_L11
M02_L09:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D20
       call      qword ptr [r11]
       vucomiss  xmm0,xmm6
       ja        short M02_L12
M02_L10:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D18
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L09
       jmp       short M02_L13
M02_L11:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D18
       call      qword ptr [r11]
       test      eax,eax
       je        short M02_L13
       jmp       short M02_L09
M02_L12:
       vmovaps   xmm6,xmm0
       jmp       short M02_L10
M02_L13:
       mov       rcx,[rbp-48]
       mov       r11,7FFD6DE40D28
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
       call      qword ptr [7FFD6E117E58]
       int       3
M02_L17:
       mov       rdx,offset MT_System.Collections.Generic.List<System.Single>
       cmp       [rbx],rdx
       jne       short M02_L19
       mov       edx,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],edx
       jae       short M02_L18
       call      qword ptr [7FFD6E117A08]
       int       3
M02_L18:
       add       rcx,10
       mov       [rbp-40],rcx
       mov       [rbp-38],edx
       lea       rdx,[rbp-40]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFD6E55CE28]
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
       mov       r11,7FFD6DE40D28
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E6349C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E624588]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E614960]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E6249C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E614900]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E5F48E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E6048D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingleForLoop()
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E625140]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E54CD38]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E4BFAF8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E5F5530]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,267D9726FB8
       call      qword ptr [7FFD6E5F5548]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E5F49C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E5477B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E5FCAF8]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1E6EA236FB8
       call      qword ptr [7FFD6E5F7BB8]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E6047C8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E5576A8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E60C4F8]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1ECC48D6FB8
       call      qword ptr [7FFD6E607630]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E604A08]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E5577F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E60CB10]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,23838C66FB8
       call      qword ptr [7FFD6E607CF0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E624990]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E577780]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E62CAC8]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,20680656FB8
       call      qword ptr [7FFD6E627C00]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E604468]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E547210]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E60C4F8]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,305C3466FB8
       call      qword ptr [7FFD6E6075B8]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E604900]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E5577E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E60CAE0]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2DF28546FB8
       call      qword ptr [7FFD6E607C18]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxSingle()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+1D0]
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
       call      qword ptr [7FFD6E635170]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Single, System.Private.CoreLib],[System.Single, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Single,Single> ByRef)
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
       call      qword ptr [7FFD6E5677E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFD6E63D230]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,28DF69E6FB8
       call      qword ptr [7FFD6E56D5F0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E56CD68]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E6150E0]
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
       call      qword ptr [7FFD6E615410]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DF15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,22704400238
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E5E6D28]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E4DFFD8]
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
       call      qword ptr [7FFD6E615428]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E137E58]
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
       call      qword ptr [7FFD6E137A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E6150E0]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E4DFFD8]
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
       call      qword ptr [7FFD6E615410]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DF15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,22704400238
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E5E6D28]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E4DFFD8]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E5E6D28]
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
       jmp       qword ptr [7FFD6DF15C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E6348A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E637BD0]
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
       call      qword ptr [7FFD6E63CBD0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DF25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,258E3C00290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E71EB20]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E587C48]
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
       call      qword ptr [7FFD6E63CBE8]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E147E58]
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
       call      qword ptr [7FFD6E147A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E637BD0]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E587C48]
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
       call      qword ptr [7FFD6E63CBD0]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DF25728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,258E3C00290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E71EB20]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E587C48]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E71EB20]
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
       jmp       qword ptr [7FFD6DF25C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E6045B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E607BB8]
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
       call      qword ptr [7FFD6E60CBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20620C00290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E6EE488]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E547828]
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
       call      qword ptr [7FFD6E60CBD0]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E607BB8]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E547828]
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
       call      qword ptr [7FFD6E60CBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,20620C00290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E6EE488]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E547828]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E6EE488]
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
       jmp       qword ptr [7FFD6DEF5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E6049D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E607CF0]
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
       call      qword ptr [7FFD6E60CBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,19F83400290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E6EECA0]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E557C90]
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
       call      qword ptr [7FFD6E60CBD0]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E607CF0]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E557C90]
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
       call      qword ptr [7FFD6E60CBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,19F83400290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E6EECA0]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E557C90]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E6EECA0]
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
       jmp       qword ptr [7FFD6DEF5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E5F4900]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5F7BE8]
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
       call      qword ptr [7FFD6E5FCBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEE5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,22D77400290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E6DD0E8]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E547CA8]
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
       call      qword ptr [7FFD6E5FCBD0]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E107E58]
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
       call      qword ptr [7FFD6E107A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E5F7BE8]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E547CA8]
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
       call      qword ptr [7FFD6E5FCBB8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEE5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,22D77400290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E6DD0E8]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E547CA8]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E6DD0E8]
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
       jmp       qword ptr [7FFD6DEE5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E5F4948]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5F7C30]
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
       call      qword ptr [7FFD6E5FCBE8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEE5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,21E81000290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E6DD8A0]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E547CF0]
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
       call      qword ptr [7FFD6E5FCC00]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E107E58]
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
       call      qword ptr [7FFD6E107A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E5F7C30]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E547CF0]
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
       call      qword ptr [7FFD6E5FCBE8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEE5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,21E81000290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E6DD8A0]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E547CF0]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E6DD8A0]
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
       jmp       qword ptr [7FFD6DEE5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rsi,[rbx+1C8]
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
       call      qword ptr [7FFD6E6049A8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E607B70]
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
       call      qword ptr [7FFD6E607E28]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L20
M00_L19:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1F6EC800290
       mov       r14,[rax]
M00_L20:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       short M00_L21
       mov       [r14+8],eax
       mov       rcx,r14
       call      qword ptr [7FFD6E65D908]
       mov       edi,eax
       jmp       short M00_L23
M00_L21:
       mov       eax,[r14+0C]
       mov       [r14+8],eax
       call      qword ptr [7FFD6E557C78]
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
       call      qword ptr [7FFD6E607E40]
       int       3
M00_L26:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L29:
       add       rcx,10
       mov       [rbp-60],rcx
       mov       [rbp-58],edx
       lea       rdx,[rbp-60]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E607B70]
       mov       rax,[rbp-48]
       mov       r8d,[rbp-40]
       jmp       near ptr M00_L04
M00_L30:
       xor       eax,eax
       xor       r8d,r8d
       xor       edi,edi
       jmp       near ptr M00_L04
M00_L31:
       call      qword ptr [7FFD6E557C78]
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
       call      qword ptr [7FFD6E607E28]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFD6DEF5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,1F6EC800290
       mov       r15,[rax]
M00_L42:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       short M00_L43
       mov       [r15+8],eax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E65D908]
       mov       edi,eax
       jmp       short M00_L45
M00_L43:
       mov       eax,[r15+0C]
       mov       [r15+8],eax
       call      qword ptr [7FFD6E557C78]
       int       3
M00_L44:
       mov       rcx,r15
       call      qword ptr [7FFD6E65D908]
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
       jmp       qword ptr [7FFD6DEF5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32Enumerable()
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
       mov       rsi,[rbx+1C8]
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
       mov       rdi,[rbx+1C8]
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
       call      qword ptr [7FFD6E625158]; BenchmarkDotNet.Engines.Consumer.Consume[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E557CC0]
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
       call      qword ptr [7FFD6E557CC0]
       int       3
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFD6E117E58]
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
       call      qword ptr [7FFD6E557CC0]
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
       call      qword ptr [7FFD6E62C3D8]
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
       call      qword ptr [7FFD6E62C528]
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
       call      qword ptr [7FFD6E117A08]
       int       3
M00_L35:
       add       rcx,10
       mov       [rbp-90],rcx
       mov       [rbp-88],edx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-48]
       call      qword ptr [7FFD6E62C3D8]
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
       call      qword ptr [7FFD6E62C528]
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
       jmp       qword ptr [7FFD6E6251A0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
; Total bytes of code 9
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6249D8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6148E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6049F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6348E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6245B8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E604A08]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E624090]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32ForLoop()
       sub       rsp,28
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E635140]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6044F8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5472A0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E60C3C0]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,19D81736FB8
       call      qword ptr [7FFD6E6075D0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E5F49C0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5477B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E5FCB10]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,25312226FB8
       call      qword ptr [7FFD6E5F7D98]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E56CC78]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E4DFB10]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E615398]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,25A041B6FB8
       call      qword ptr [7FFD6E6153B0]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E5F4900]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5477E0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E5FCAF8]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,28726B66FB8
       call      qword ptr [7FFD6E5F7D80]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E624960]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E577750]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E62CA50]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1D4A5A26FB8
       call      qword ptr [7FFD6E627C60]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E6148D0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5677B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E61CAC8]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,210D05A6FB8
       call      qword ptr [7FFD6E617BB8]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E614918]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5677F8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E61CB10]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,22679FD6FB8
       call      qword ptr [7FFD6E617D20]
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
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastMinMaxBenchmark.FastMinMaxInt32()
       push      rsi
       push      rbx
       sub       rsp,68
       vmovaps   [rsp+50],xmm6
       vmovaps   [rsp+40],xmm7
       vmovaps   [rsp+30],xmm8
       mov       rax,[rcx+1C8]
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
       call      qword ptr [7FFD6E615158]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<Int32,Int32> ByRef)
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
       call      qword ptr [7FFD6E5477B0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L19
       call      qword ptr [7FFD6E61D248]
       mov       rbx,rax
M00_L19:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2BB6B066FB8
       call      qword ptr [7FFD6E54D5C0]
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

