## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L34
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L21
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L31
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L27
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L30
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L29
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L25
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA6B138],1
       je        near ptr M00_L28
M00_L01:
       mov       rax,2CAC0C02C28
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L07
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L07
M00_L03:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L08
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L16
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        near ptr M00_L09
       test      r15,r15
       je        near ptr M00_L10
       test      rdx,rdx
       je        near ptr M00_L10
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L10
       add       r15,0C
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r15
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       test      eax,eax
       je        near ptr M00_L03
       jmp       near ptr M00_L15
M00_L05:
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L16
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        near ptr M00_L13
       test      r15,r15
       je        near ptr M00_L12
       test      rdx,rdx
       je        near ptr M00_L12
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L12
       lea       r8,[r15+0C]
       mov       rax,r8
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L06:
       test      eax,eax
       jne       near ptr M00_L15
M00_L07:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       short M00_L11
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        near ptr M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L17
M00_L09:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L10:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L11:
       mov       rcx,rdi
       mov       r11,7FFE3A170EB0
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L17
       mov       rcx,rdi
       mov       r11,7FFE3A170EB8
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       short M00_L06
M00_L12:
       xor       eax,eax
       jmp       near ptr M00_L06
M00_L13:
       mov       eax,1
       jmp       near ptr M00_L06
M00_L14:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AAC6520]
       int       3
M00_L15:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L33
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L17:
       cmp       rbx,rsi
       jne       near ptr M00_L32
M00_L18:
       xor       r14d,r14d
M00_L19:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L20:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L26
       add       rdi,10
       jmp       short M00_L22
M00_L21:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L22:
       xor       ebx,ebx
       cmp       ebx,r14d
       jge       short M00_L18
M00_L23:
       mov       rdx,[rdi+rbx*8]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L24
       inc       ebx
       cmp       ebx,r14d
       jl        short M00_L23
       jmp       short M00_L18
M00_L24:
       mov       r14d,1
       jmp       short M00_L19
M00_L25:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L26:
       call      qword ptr [7FFE3A44C2A0]
       int       3
M00_L27:
       mov       rcx,r11
       mov       r11,7FFE3A170EC8
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L30
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,rdi
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L29:
       mov       rcx,rbx
       mov       r11,7FFE3A170ED0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2CAC0C02C28
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rbx
       mov       r11,7FFE3A170EA8
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L32:
       mov       rcx,rdi
       mov       r11,7FFE3A170EC0
       call      qword ptr [r11]
       jmp       near ptr M00_L18
M00_L33:
       call      M00_L35
       nop
       mov       r14d,[rbp-2C]
       jmp       near ptr M00_L19
M00_L34:
       xor       r14d,r14d
       jmp       near ptr M00_L19
M00_L35:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L36
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L36
       mov       rcx,rdi
       mov       r11,7FFE3A170EC0
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,28
       ret
; Total bytes of code 1063
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L03
       cmp       rcx,rdx
       je        near ptr M01_L12
       cmp       r8,20
       jb        short M01_L01
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        near ptr M01_L08
       vmovups   ymm0,[rcx]
       vpcmpeqb  ymm0,ymm0,[rdx]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        near ptr M01_L07
M01_L00:
       xor       eax,eax
       vzeroupper
       ret
M01_L01:
       cmp       r8,10
       jae       near ptr M01_L09
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M01_L02:
       vzeroupper
       ret
M01_L03:
       cmp       r8,4
       jae       short M01_L06
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L04
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L04:
       test      r8b,1
       je        short M01_L05
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L05:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L02
M01_L06:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
       jmp       short M01_L02
M01_L07:
       add       rax,20
       cmp       r8,rax
       jbe       short M01_L08
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       jne       near ptr M01_L00
       jmp       short M01_L07
M01_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       near ptr M01_L00
       jmp       short M01_L12
M01_L09:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L11
       vmovups   xmm0,[rcx]
       vpcmpeqb  xmm0,xmm0,[rdx]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L00
M01_L10:
       add       rax,10
       cmp       r8,rax
       jbe       short M01_L11
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L00
       jmp       short M01_L10
M01_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L00
M01_L12:
       mov       eax,1
       vzeroupper
       ret
; Total bytes of code 357
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L02
       test      rdx,rdx
       je        short M02_L02
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L02
       add       r8,0C
       mov       rax,r8
       add       ecx,ecx
       mov       r8d,ecx
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M02_L00:
       nop
       add       rsp,28
       ret
M02_L01:
       mov       eax,1
       jmp       short M02_L00
M02_L02:
       xor       eax,eax
       jmp       short M02_L00
; Total bytes of code 82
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
       jmp       qword ptr [7FFE3A225C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L26
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L29
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L28
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L24
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3A9FC2F0],1
       je        near ptr M00_L27
M00_L01:
       mov       rax,2260DC00B38
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L10
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L10
       jmp       short M00_L05
M00_L03:
       mov       eax,1
M00_L04:
       test      eax,eax
       jne       near ptr M00_L14
M00_L05:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L11
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L13
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L03
       test      r15,r15
       je        short M00_L06
       test      rdx,rdx
       je        short M00_L06
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L06
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L04
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L07:
       xor       eax,eax
       jmp       short M00_L09
M00_L08:
       mov       eax,1
M00_L09:
       test      eax,eax
       jne       near ptr M00_L14
M00_L10:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L12
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L11
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L13
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L08
       test      r15,r15
       je        short M00_L07
       test      rdx,rdx
       je        short M00_L07
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L07
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L11:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L16
M00_L12:
       mov       rcx,rdi
       mov       r11,7FFE3A170B60
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L16
       mov       rcx,rdi
       mov       r11,7FFE3A170B68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       near ptr M00_L09
M00_L13:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA1C390]
       int       3
M00_L14:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L32
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       cmp       rbx,rsi
       jne       near ptr M00_L31
M00_L17:
       xor       r14d,r14d
M00_L18:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L25
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       xor       ebx,ebx
       cmp       ebx,r14d
       jge       short M00_L17
M00_L22:
       mov       rdx,[rdi+rbx*8]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L23
       inc       ebx
       cmp       ebx,r14d
       jl        short M00_L22
       jmp       short M00_L17
M00_L23:
       mov       r14d,1
       jmp       short M00_L18
M00_L24:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L25:
       call      qword ptr [7FFE3A447A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A170B78
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L29
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,rdi
       call      qword ptr [7FFE3A225728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A170B80
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L29:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      qword ptr [7FFE3A225728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2260DC00B38
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A170B58
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A170B70
       call      qword ptr [r11]
       jmp       near ptr M00_L17
M00_L32:
       call      M00_L34
       nop
       mov       r14d,[rbp-2C]
       jmp       near ptr M00_L18
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L18
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L35
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A170B70
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1032
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L02
       cmp       rcx,rdx
       je        near ptr M01_L12
       cmp       r8,20
       jb        near ptr M01_L09
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M01_L08
M01_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        short M01_L07
M01_L01:
       xor       eax,eax
       vzeroupper
       ret
M01_L02:
       cmp       r8,4
       jae       short M01_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L03:
       test      r8b,1
       je        short M01_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L06
M01_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M01_L06:
       vzeroupper
       ret
M01_L07:
       add       rax,20
       cmp       r8,rax
       ja        short M01_L00
M01_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M01_L01
       jmp       short M01_L12
M01_L09:
       cmp       r8,10
       jb        short M01_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L11
M01_L10:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L01
M01_L12:
       mov       eax,1
       vzeroupper
       ret
M01_L13:
       lea       rax,[r8-8]
       mov       r8,[rcx]
       sub       r8,[rdx]
       mov       rcx,[rcx+rax]
       sub       rcx,[rdx+rax]
       or        rcx,r8
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L06
; Total bytes of code 297
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L00
       test      rdx,rdx
       je        short M02_L00
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L00
       lea       rcx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M02_L02
M02_L00:
       xor       eax,eax
       jmp       short M02_L02
M02_L01:
       mov       eax,1
M02_L02:
       add       rsp,28
       ret
; Total bytes of code 77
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
       jmp       qword ptr [7FFE3A225C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L26
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L29
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L28
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L24
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3A9EC8D8],1
       je        near ptr M00_L27
M00_L01:
       mov       rax,1C59DC00B38
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L10
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L10
       jmp       short M00_L06
M00_L03:
       xor       eax,eax
       jmp       short M00_L05
M00_L04:
       mov       eax,1
M00_L05:
       test      eax,eax
       jne       near ptr M00_L14
M00_L06:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L11
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L13
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L04
       test      r15,r15
       je        short M00_L03
       test      rdx,rdx
       je        short M00_L03
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L03
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L05
M00_L07:
       xor       eax,eax
       jmp       short M00_L09
M00_L08:
       mov       eax,1
M00_L09:
       test      eax,eax
       jne       near ptr M00_L14
M00_L10:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L12
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L11
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L13
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L08
       test      r15,r15
       je        short M00_L07
       test      rdx,rdx
       je        short M00_L07
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L07
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L11:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L16
M00_L12:
       mov       rcx,rdi
       mov       r11,7FFE3A160B60
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L16
       mov       rcx,rdi
       mov       r11,7FFE3A160B68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       near ptr M00_L09
M00_L13:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA0C420]
       int       3
M00_L14:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L32
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       cmp       rbx,rsi
       jne       near ptr M00_L31
M00_L17:
       xor       r14d,r14d
M00_L18:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L25
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       xor       ebx,ebx
       cmp       ebx,r14d
       jge       short M00_L17
M00_L22:
       mov       rdx,[rdi+rbx*8]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L23
       inc       ebx
       cmp       ebx,r14d
       jl        short M00_L22
       jmp       short M00_L17
M00_L23:
       mov       r14d,1
       jmp       short M00_L18
M00_L24:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L25:
       call      qword ptr [7FFE3A437A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A160B78
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L29
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,rdi
       call      qword ptr [7FFE3A215728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A160B80
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L29:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      qword ptr [7FFE3A215728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1C59DC00B38
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A160B58
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A160B70
       call      qword ptr [r11]
       jmp       near ptr M00_L17
M00_L32:
       call      M00_L34
       nop
       mov       r14d,[rbp-2C]
       jmp       near ptr M00_L18
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L18
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L35
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A160B70
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1029
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L02
       cmp       rcx,rdx
       je        near ptr M01_L12
       cmp       r8,20
       jb        near ptr M01_L09
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M01_L08
M01_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        short M01_L07
M01_L01:
       xor       eax,eax
       vzeroupper
       ret
M01_L02:
       cmp       r8,4
       jae       short M01_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L03:
       test      r8b,1
       je        short M01_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L06
M01_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M01_L06:
       vzeroupper
       ret
M01_L07:
       add       rax,20
       cmp       r8,rax
       ja        short M01_L00
M01_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M01_L01
       jmp       short M01_L12
M01_L09:
       cmp       r8,10
       jb        short M01_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L11
M01_L10:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L01
M01_L12:
       mov       eax,1
       vzeroupper
       ret
M01_L13:
       lea       rax,[r8-8]
       mov       r8,[rcx]
       sub       r8,[rdx]
       mov       rcx,[rcx+rax]
       sub       rcx,[rdx+rax]
       or        rcx,r8
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L06
; Total bytes of code 297
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L00
       test      rdx,rdx
       je        short M02_L00
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L00
       lea       rcx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M02_L02
M02_L00:
       xor       eax,eax
       jmp       short M02_L02
M02_L01:
       mov       eax,1
M02_L02:
       add       rsp,28
       ret
; Total bytes of code 77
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
       jmp       qword ptr [7FFE3A215C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L26
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L29
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L28
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L24
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA6F8E0],1
       je        near ptr M00_L27
M00_L01:
       mov       rax,1C992802BB8
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L10
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L10
       jmp       short M00_L06
M00_L03:
       xor       eax,eax
       jmp       short M00_L05
M00_L04:
       mov       eax,1
M00_L05:
       test      eax,eax
       jne       near ptr M00_L14
M00_L06:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L11
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L13
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L04
       test      r15,r15
       je        short M00_L03
       test      rdx,rdx
       je        short M00_L03
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L03
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L05
M00_L07:
       xor       eax,eax
       jmp       short M00_L09
M00_L08:
       mov       eax,1
M00_L09:
       test      eax,eax
       jne       near ptr M00_L14
M00_L10:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L12
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L11
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L13
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L08
       test      r15,r15
       je        short M00_L07
       test      rdx,rdx
       je        short M00_L07
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L07
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L11:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L16
M00_L12:
       mov       rcx,rdi
       mov       r11,7FFE3A180C68
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L16
       mov       rcx,rdi
       mov       r11,7FFE3A180C70
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       near ptr M00_L09
M00_L13:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA3FA38]
       int       3
M00_L14:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L32
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       cmp       rbx,rsi
       jne       near ptr M00_L31
M00_L17:
       xor       r14d,r14d
M00_L18:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L25
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       xor       ebx,ebx
       cmp       ebx,r14d
       jge       short M00_L17
M00_L22:
       mov       rdx,[rdi+rbx*8]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L23
       inc       ebx
       cmp       ebx,r14d
       jl        short M00_L22
       jmp       short M00_L17
M00_L23:
       mov       r14d,1
       jmp       short M00_L18
M00_L24:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L25:
       call      qword ptr [7FFE3A457A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A180C80
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L29
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,rdi
       call      qword ptr [7FFE3A235728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A180C88
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L29:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      qword ptr [7FFE3A235728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1C992802BB8
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A180C60
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A180C78
       call      qword ptr [r11]
       jmp       near ptr M00_L17
M00_L32:
       call      M00_L34
       nop
       mov       r14d,[rbp-2C]
       jmp       near ptr M00_L18
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L18
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L35
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A180C78
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1029
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L02
       cmp       rcx,rdx
       je        near ptr M01_L12
       cmp       r8,20
       jb        near ptr M01_L09
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M01_L08
M01_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        short M01_L07
M01_L01:
       xor       eax,eax
       vzeroupper
       ret
M01_L02:
       cmp       r8,4
       jae       short M01_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L03:
       test      r8b,1
       je        short M01_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L06
M01_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M01_L06:
       vzeroupper
       ret
M01_L07:
       add       rax,20
       cmp       r8,rax
       ja        short M01_L00
M01_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M01_L01
       jmp       short M01_L12
M01_L09:
       cmp       r8,10
       jb        short M01_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L11
M01_L10:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L01
M01_L12:
       mov       eax,1
       vzeroupper
       ret
M01_L13:
       lea       rax,[r8-8]
       mov       r8,[rcx]
       sub       r8,[rdx]
       mov       rcx,[rcx+rax]
       sub       rcx,[rdx+rax]
       or        rcx,r8
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L06
; Total bytes of code 297
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L00
       test      rdx,rdx
       je        short M02_L00
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L00
       lea       rcx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M02_L02
M02_L00:
       xor       eax,eax
       jmp       short M02_L02
M02_L01:
       mov       eax,1
M02_L02:
       add       rsp,28
       ret
; Total bytes of code 77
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L31
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L27
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L30
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L29
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L25
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA0C8D8],1
       je        near ptr M00_L28
M00_L01:
       mov       rax,25E16000B38
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L11
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L11
       jmp       short M00_L06
M00_L03:
       xor       eax,eax
       jmp       short M00_L05
M00_L04:
       mov       eax,1
M00_L05:
       test      eax,eax
       jne       short M00_L07
M00_L06:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L12
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L04
       test      r15,r15
       je        short M00_L03
       test      rdx,rdx
       je        short M00_L03
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L03
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L05
M00_L07:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L16
M00_L08:
       xor       eax,eax
       jmp       short M00_L10
M00_L09:
       mov       eax,1
M00_L10:
       test      eax,eax
       jne       short M00_L07
M00_L11:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L13
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L12
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L09
       test      r15,r15
       je        short M00_L08
       test      rdx,rdx
       je        short M00_L08
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L08
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L12:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L18
M00_L13:
       mov       rcx,rdi
       mov       r11,7FFE3A180B60
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L18
       mov       rcx,rdi
       mov       r11,7FFE3A180B68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       near ptr M00_L10
M00_L14:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA2C4E0]
       int       3
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       call      M00_L34
       nop
       mov       r14d,[rbp-2C]
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L18:
       cmp       rbx,rsi
       je        short M00_L23
       jmp       near ptr M00_L32
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L26
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       test      r14d,r14d
       jle       short M00_L23
       xor       ebx,ebx
M00_L22:
       mov       rdx,[rdi+rbx]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L24
       add       rbx,8
       dec       r14d
       jne       short M00_L22
M00_L23:
       xor       r14d,r14d
       jmp       short M00_L17
M00_L24:
       mov       r14d,1
       jmp       short M00_L17
M00_L25:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L26:
       call      qword ptr [7FFE3A457A08]
       int       3
M00_L27:
       mov       rcx,r11
       mov       r11,7FFE3A180B78
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L30
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,rdi
       call      qword ptr [7FFE3A235728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L29:
       mov       rcx,rbx
       mov       r11,7FFE3A180B80
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      qword ptr [7FFE3A235728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,25E16000B38
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rbx
       mov       r11,7FFE3A180B58
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L32:
       mov       rcx,rdi
       mov       r11,7FFE3A180B70
       call      qword ptr [r11]
       jmp       near ptr M00_L23
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L35
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A180B70
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1019
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L02
       cmp       rcx,rdx
       je        near ptr M01_L12
       cmp       r8,20
       jb        near ptr M01_L09
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M01_L08
M01_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        short M01_L07
M01_L01:
       xor       eax,eax
       vzeroupper
       ret
M01_L02:
       cmp       r8,4
       jae       short M01_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L03:
       test      r8b,1
       je        short M01_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L06
M01_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M01_L06:
       vzeroupper
       ret
M01_L07:
       add       rax,20
       cmp       r8,rax
       ja        short M01_L00
M01_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M01_L01
       jmp       short M01_L12
M01_L09:
       cmp       r8,10
       jb        short M01_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L11
M01_L10:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L01
M01_L12:
       mov       eax,1
       vzeroupper
       ret
M01_L13:
       lea       rax,[r8-8]
       mov       r8,[rcx]
       sub       r8,[rdx]
       mov       rcx,[rcx+rax]
       sub       rcx,[rdx+rax]
       or        rcx,r8
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L06
; Total bytes of code 297
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L00
       test      rdx,rdx
       je        short M02_L00
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L00
       lea       rcx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M02_L02
M02_L00:
       xor       eax,eax
       jmp       short M02_L02
M02_L01:
       mov       eax,1
M02_L02:
       add       rsp,28
       ret
; Total bytes of code 77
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L31
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L27
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L30
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L29
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L25
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA3E720],1
       je        near ptr M00_L28
M00_L01:
       mov       rax,22284C02BB8
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L06
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L06
M00_L03:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L08
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        near ptr M00_L09
       test      r15,r15
       je        near ptr M00_L10
       test      rdx,rdx
       je        near ptr M00_L10
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L10
       add       r15,0C
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r15
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       test      eax,eax
       je        near ptr M00_L03
M00_L05:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L16
M00_L06:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L11
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L08
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        near ptr M00_L13
       test      r15,r15
       je        near ptr M00_L12
       test      rdx,rdx
       je        near ptr M00_L12
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L12
       add       r15,0C
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r15
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L07:
       test      eax,eax
       je        near ptr M00_L06
       jmp       near ptr M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       near ptr M00_L18
M00_L09:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L10:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L11:
       mov       rcx,rdi
       mov       r11,7FFE3A170C60
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L18
       mov       rcx,rdi
       mov       r11,7FFE3A170C68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       short M00_L07
M00_L12:
       xor       eax,eax
       jmp       short M00_L07
M00_L13:
       mov       eax,1
       jmp       short M00_L07
M00_L14:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA1F9A8]
       int       3
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       call      M00_L34
       nop
       mov       r14d,[rbp-2C]
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L18:
       cmp       rbx,rsi
       je        short M00_L23
       jmp       near ptr M00_L32
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L26
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       test      r14d,r14d
       jle       short M00_L23
       xor       ebx,ebx
M00_L22:
       mov       rdx,[rdi+rbx]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L24
       add       rbx,8
       dec       r14d
       jne       short M00_L22
M00_L23:
       xor       r14d,r14d
       jmp       short M00_L17
M00_L24:
       mov       r14d,1
       jmp       short M00_L17
M00_L25:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L26:
       call      qword ptr [7FFE3A447A08]
       int       3
M00_L27:
       mov       rcx,r11
       mov       r11,7FFE3A170C78
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L30
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,rdi
       call      qword ptr [7FFE3A225728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L29:
       mov       rcx,rbx
       mov       r11,7FFE3A170C80
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      qword ptr [7FFE3A225728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,22284C02BB8
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rbx
       mov       r11,7FFE3A170C58
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L32:
       mov       rcx,rdi
       mov       r11,7FFE3A170C70
       call      qword ptr [r11]
       jmp       near ptr M00_L23
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L35
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A170C70
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1053
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L02
       cmp       rcx,rdx
       je        near ptr M01_L12
       cmp       r8,20
       jb        near ptr M01_L09
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M01_L08
M01_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        short M01_L07
M01_L01:
       xor       eax,eax
       vzeroupper
       ret
M01_L02:
       cmp       r8,4
       jae       short M01_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L03:
       test      r8b,1
       je        short M01_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L06
M01_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M01_L06:
       vzeroupper
       ret
M01_L07:
       add       rax,20
       cmp       r8,rax
       ja        short M01_L00
M01_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M01_L01
       jmp       short M01_L12
M01_L09:
       cmp       r8,10
       jb        short M01_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L11
M01_L10:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
       add       rax,10
       cmp       r8,rax
       ja        short M01_L10
M01_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L01
M01_L12:
       mov       eax,1
       vzeroupper
       ret
M01_L13:
       lea       rax,[r8-8]
       mov       r8,[rcx]
       sub       r8,[rdx]
       mov       rcx,[rcx+rax]
       sub       rcx,[rdx+rax]
       or        rcx,r8
       sete      al
       movzx     eax,al
       jmp       near ptr M01_L06
; Total bytes of code 297
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L02
       test      rdx,rdx
       je        short M02_L02
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L02
       add       r8,0C
       mov       rax,r8
       add       ecx,ecx
       mov       r8d,ecx
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M02_L00:
       nop
       add       rsp,28
       ret
M02_L01:
       mov       eax,1
       jmp       short M02_L00
M02_L02:
       xor       eax,eax
       jmp       short M02_L00
; Total bytes of code 82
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
       jmp       qword ptr [7FFE3A225C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L31
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L27
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L30
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L29
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L25
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA8DF50],1
       je        near ptr M00_L28
M00_L01:
       mov       rax,19CB6802C50
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-38],rdi
       cmp       qword ptr [rbp-38],0
       je        near ptr M00_L06
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L06
M00_L03:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L08
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        near ptr M00_L09
       test      r15,r15
       je        near ptr M00_L10
       test      rdx,rdx
       je        near ptr M00_L10
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L10
       add       r15,0C
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r15
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       test      eax,eax
       je        near ptr M00_L03
M00_L05:
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L16
M00_L06:
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L11
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L08
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        near ptr M00_L13
       test      r15,r15
       je        near ptr M00_L12
       test      rdx,rdx
       je        near ptr M00_L12
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L12
       add       r15,0C
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r15
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L07:
       test      eax,eax
       je        near ptr M00_L06
       jmp       near ptr M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       near ptr M00_L18
M00_L09:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L10:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L11:
       mov       rcx,rdi
       mov       r11,7FFE3A161040
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L18
       mov       rcx,rdi
       mov       r11,7FFE3A161048
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       jmp       short M00_L07
M00_L12:
       xor       eax,eax
       jmp       short M00_L07
M00_L13:
       mov       eax,1
       jmp       short M00_L07
M00_L14:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AAD4D68]
       int       3
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       call      M00_L34
       nop
       mov       r14d,[rbp-2C]
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L18:
       cmp       rbx,rsi
       je        short M00_L23
       jmp       near ptr M00_L32
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L26
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       test      r14d,r14d
       jle       short M00_L23
       xor       ebx,ebx
M00_L22:
       mov       rdx,[rdi+rbx]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L24
       add       rbx,8
       dec       r14d
       jne       short M00_L22
M00_L23:
       xor       r14d,r14d
       jmp       short M00_L17
M00_L24:
       mov       r14d,1
       jmp       short M00_L17
M00_L25:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L26:
       call      qword ptr [7FFE3A437A08]
       int       3
M00_L27:
       mov       rcx,r11
       mov       r11,7FFE3A161058
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L30
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,rdi
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L29:
       mov       rcx,rbx
       mov       r11,7FFE3A161060
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,19CB6802C50
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rbx
       mov       r11,7FFE3A161038
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L32:
       mov       rcx,rdi
       mov       r11,7FFE3A161050
       call      qword ptr [r11]
       jmp       near ptr M00_L23
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L35
       mov       rdi,[rbp-38]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A161050
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1051
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L04
       cmp       rcx,rdx
       je        near ptr M01_L13
       cmp       r8,20
       jb        short M01_L02
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        near ptr M01_L09
M01_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        near ptr M01_L08
M01_L01:
       xor       eax,eax
       vzeroupper
       ret
M01_L02:
       cmp       r8,10
       jae       near ptr M01_L10
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M01_L03:
       vzeroupper
       ret
M01_L04:
       cmp       r8,4
       jae       short M01_L07
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L05
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L05:
       test      r8b,1
       je        short M01_L06
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L06:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L03
M01_L07:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
       jmp       short M01_L03
M01_L08:
       add       rax,20
       cmp       r8,rax
       ja        near ptr M01_L00
M01_L09:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       near ptr M01_L01
       jmp       short M01_L13
M01_L10:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L12
       vmovups   xmm0,[rcx]
       vpcmpeqb  xmm0,xmm0,[rdx]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
M01_L11:
       add       rax,10
       cmp       r8,rax
       jbe       short M01_L12
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M01_L01
       jmp       short M01_L11
M01_L12:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M01_L01
M01_L13:
       mov       eax,1
       vzeroupper
       ret
; Total bytes of code 337
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       je        short M02_L01
       test      r8,r8
       je        short M02_L02
       test      rdx,rdx
       je        short M02_L02
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L02
       add       r8,0C
       mov       rax,r8
       add       ecx,ecx
       mov       r8d,ecx
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M02_L00:
       nop
       add       rsp,28
       ret
M02_L01:
       mov       eax,1
       jmp       short M02_L00
M02_L02:
       xor       eax,eax
       jmp       short M02_L00
; Total bytes of code 82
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
       jmp       qword ptr [7FFE3A215C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyFound()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rsi
       je        near ptr M00_L20
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L31
       mov       r11,[rbx+8]
       cmp       [r11],rsi
       jne       near ptr M00_L27
       mov       edi,[r11+8]
       test      edi,edi
       je        near ptr M00_L30
M00_L00:
       mov       rbx,[rbx+8]
       cmp       [rbx],rsi
       jne       near ptr M00_L29
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L25
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AAE6E58],1
       je        near ptr M00_L28
M00_L01:
       mov       rax,207E5400C58
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-40],rdi
       cmp       qword ptr [rbp-40],0
       je        near ptr M00_L09
       mov       rdi,[rbp-40]
       mov       rbx,[rdi]
       mov       r8,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rsi,r8
       cmp       rbx,rsi
       jne       near ptr M00_L09
       jmp       short M00_L05
M00_L03:
       mov       r13d,1
M00_L04:
       test      r13d,r13d
       jne       near ptr M00_L12
M00_L05:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L11
       mov       [rdi+8],eax
       mov       r10d,[rdi+8]
       cmp       r10d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L03
       test      r15,r15
       je        short M00_L06
       test      rdx,rdx
       je        short M00_L06
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L06
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r13d,eax
       jmp       near ptr M00_L04
M00_L06:
       xor       r13d,r13d
       jmp       near ptr M00_L04
M00_L07:
       mov       r13d,1
M00_L08:
       test      r13d,r13d
       jne       near ptr M00_L12
M00_L09:
       mov       rdi,[rbp-40]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       jne       near ptr M00_L13
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L11
       mov       [rdi+8],eax
       mov       r8d,[rdi+8]
       cmp       r8d,[rdi+0C]
       jae       near ptr M00_L14
       mov       r14,[rdi+10]
       mov       r10d,[rdi+8]
       cmp       r10d,[r14+8]
       jae       near ptr M00_L15
       mov       r8d,r10d
       mov       rdx,[r14+r8*8+10]
       mov       r15,[rdx+28]
       mov       rcx,[rbp+10]
       mov       r8,[rcx+50]
       mov       rdx,[r8+28]
       cmp       r15,rdx
       je        short M00_L07
       test      r15,r15
       je        short M00_L10
       test      rdx,rdx
       je        short M00_L10
       mov       r8d,[r15+8]
       cmp       r8d,[rdx+8]
       jne       short M00_L10
       lea       r9,[r15+0C]
       mov       r8d,[r15+8]
       add       r8d,r8d
       add       rdx,0C
       mov       rcx,r9
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r13d,eax
       jmp       near ptr M00_L08
M00_L10:
       xor       r13d,r13d
       jmp       near ptr M00_L08
M00_L11:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       near ptr M00_L18
M00_L12:
       mov       dword ptr [rbp-34],1
       jmp       short M00_L16
M00_L13:
       mov       rcx,rdi
       mov       r11,7FFE3A1610F8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L18
       mov       rcx,rdi
       mov       r11,7FFE3A161100
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       mov       r13d,eax
       jmp       near ptr M00_L08
M00_L14:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AB74F30]
       int       3
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L16:
       call      M00_L34
       nop
       mov       r14d,[rbp-34]
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r14b
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L18:
       cmp       rbx,rsi
       je        short M00_L23
       jmp       near ptr M00_L32
M00_L19:
       mov       r14d,[rbx+10]
       mov       rdi,[rbx+8]
       cmp       [rdi+8],r14d
       jb        short M00_L26
       add       rdi,10
       jmp       short M00_L21
M00_L20:
       lea       rdi,[rbx+10]
       mov       r14d,[rbx+8]
M00_L21:
       test      r14d,r14d
       jle       short M00_L23
       xor       ebx,ebx
M00_L22:
       mov       rdx,[rdi+rbx]
       mov       rcx,[rbp+10]
       mov       rax,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      rax
       test      eax,eax
       jne       short M00_L24
       add       rbx,8
       dec       r14d
       jne       short M00_L22
M00_L23:
       xor       r14d,r14d
       jmp       short M00_L17
M00_L24:
       mov       r14d,1
       jmp       short M00_L17
M00_L25:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L26:
       call      qword ptr [7FFE3A437A08]
       int       3
M00_L27:
       mov       rcx,r11
       mov       r11,7FFE3A161110
       call      qword ptr [r11]
       mov       edi,eax
       test      edi,edi
       je        short M00_L30
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,rdi
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L29:
       mov       rcx,rbx
       mov       r11,7FFE3A161118
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rdi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,rdi
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,207E5400C58
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L31:
       mov       rcx,rbx
       mov       r11,7FFE3A1610F0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L32:
       mov       rcx,rdi
       mov       r11,7FFE3A161108
       call      qword ptr [r11]
       jmp       near ptr M00_L23
M00_L33:
       xor       r14d,r14d
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L35
       mov       rdi,[rbp-40]
       mov       rbx,[rdi]
       mov       rsi,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbx,rsi
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A161108
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 1053
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M01_L01
       cmp       rcx,rdx
       je        near ptr M01_L11
       cmp       r8,20
       jae       near ptr M01_L05
       cmp       r8,10
       jae       near ptr M01_L08
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
M01_L00:
       vzeroupper
       ret
M01_L01:
       cmp       r8,4
       jae       short M01_L04
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M01_L02
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M01_L02:
       test      r8b,1
       je        short M01_L03
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M01_L03:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M01_L00
M01_L04:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
       jmp       short M01_L00
M01_L05:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M01_L07
M01_L06:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       jne       short M01_L12
       add       rax,20
       cmp       r8,rax
       ja        short M01_L06
M01_L07:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb eax,ymm0
       cmp       eax,0FFFFFFFF
       jne       short M01_L12
       jmp       short M01_L11
M01_L08:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M01_L10
M01_L09:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       short M01_L12
       add       rax,10
       cmp       r8,rax
       ja        short M01_L09
M01_L10:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M01_L12
M01_L11:
       mov       eax,1
       vzeroupper
       ret
M01_L12:
       xor       eax,eax
       vzeroupper
       ret
; Total bytes of code 291
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.<IsNotEmptyFound>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       sub       rsp,28
       mov       r8,[rdx+28]
       mov       rdx,[rcx+50]
       mov       rdx,[rdx+28]
       cmp       r8,rdx
       jne       short M02_L01
       mov       eax,1
M02_L00:
       add       rsp,28
       ret
M02_L01:
       test      r8,r8
       je        short M02_L02
       test      rdx,rdx
       je        short M02_L02
       mov       ecx,[r8+8]
       cmp       ecx,[rdx+8]
       jne       short M02_L02
       lea       rcx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFE3A21FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M02_L00
M02_L02:
       xor       eax,eax
       jmp       short M02_L00
; Total bytes of code 77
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
       jmp       qword ptr [7FFE3A215C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,16B1C000B30
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA5FF18],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,16B1C000BD0
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       ecx,[rdi+8]
       cmp       ecx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       mov       edx,[rdi+8]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A170DE8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A170DF0
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA2FA08]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       xor       ebx,ebx
       cmp       ebx,edi
       jge       short M00_L16
M00_L21:
       mov       rdx,[r14+rbx*8]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       inc       ebx
       cmp       ebx,edi
       jl        short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,16B1C000B28
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A226BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16B1C000B30
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A447A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A170E00
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A170E08
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,16B1C000BD0
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A170DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A170DF8
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A170DF8
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 929
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA2E0D0]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A225C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,1CF13C00B18
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA4E850],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,1CF13C00BD0
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       ecx,[rdi+8]
       cmp       ecx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       mov       edx,[rdi+8]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A180DE8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A180DF0
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA2F948]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       xor       ebx,ebx
       cmp       ebx,edi
       jge       short M00_L16
M00_L21:
       mov       rdx,[r14+rbx*8]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       inc       ebx
       cmp       ebx,edi
       jl        short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1CF13C00B10
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A236BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1CF13C00B18
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A457A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A180E00
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A180E08
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1CF13C00BD0
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A180DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A180DF8
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A180DF8
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 929
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA2DEF0]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,178B7800B18
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3A9EC9F8],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,178B7800B48
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A160B60
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A160B68
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA1C4F8]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       xor       ebx,ebx
       cmp       ebx,edi
       jge       short M00_L16
M00_L21:
       mov       rdx,[r14+rbx*8]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       inc       ebx
       cmp       ebx,edi
       jl        short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,178B7800B10
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A216BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,178B7800B18
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A437A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A160B78
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      qword ptr [7FFE3A215728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A160B80
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      qword ptr [7FFE3A215728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,178B7800B48
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A160B58
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A160B70
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A160B70
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 928
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA1F150]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A215C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,29A25400B18
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3A9FCA08],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,29A25400B40
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A170B80
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A170B88
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA1C498]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       xor       ebx,ebx
       cmp       ebx,edi
       jge       short M00_L16
M00_L21:
       mov       rdx,[r14+rbx*8]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       inc       ebx
       cmp       ebx,edi
       jl        short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,29A25400B10
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A226BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,29A25400B18
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A447A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A170B98
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A170BA0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,29A25400B40
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A170B78
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A170B90
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A170B90
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 926
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA1CCD8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A225C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,168E6800B30
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA6FF08],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,168E6800BD0
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A180E10
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A180E18
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA3FA50]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       test      edi,edi
       jle       short M00_L16
       xor       ebx,ebx
M00_L21:
       mov       rdx,[r14+rbx]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       add       rbx,8
       dec       edi
       jne       short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,168E6800B28
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A236BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,168E6800B30
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A457A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A180E28
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A180E30
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,168E6800BD0
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A180E08
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A180E20
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A180E20
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 928
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA3E0A0]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,2878BC00B18
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AA1C7A0],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,2878BC00B40
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A190B80
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A190B88
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AA3C588]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       test      edi,edi
       jle       short M00_L16
       xor       ebx,ebx
M00_L21:
       mov       rdx,[r14+rbx]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       add       rbx,8
       dec       edi
       jne       short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,2878BC00B10
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A246BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2878BC00B18
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A467A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A190B98
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      qword ptr [7FFE3A245728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A190BA0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      qword ptr [7FFE3A245728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2878BC00B40
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A190B78
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A190B90
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A190B90
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 930
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA3CD08]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A245C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,16320802B80
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AAA01C0],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,16320802C40
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A180FF0
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A180FF8
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AB046C0]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       test      edi,edi
       jle       short M00_L16
       xor       ebx,ebx
M00_L21:
       mov       rdx,[r14+rbx]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       add       rbx,8
       dec       edi
       jne       short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,16320802B78
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A236BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16320802B80
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A457A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A181008
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A181010
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,16320802C40
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A180FE8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A181000
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A181000
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 928
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3AA4E670]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.IsNotEmptyNotFound()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rax,2263DC02C18
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M00_L24
M00_L00:
       test      rbx,rbx
       je        near ptr M00_L33
       mov       r11,[rbx]
       mov       rdi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       r11,rdi
       je        near ptr M00_L19
       mov       rax,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       je        near ptr M00_L18
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r11,rax
       jne       near ptr M00_L30
       mov       r11,[rbx+8]
       cmp       [r11],rdi
       jne       near ptr M00_L26
       mov       r14d,[r11+8]
       test      r14d,r14d
       je        near ptr M00_L29
M00_L01:
       mov       rbx,[rbx+8]
       cmp       [rbx],rdi
       jne       near ptr M00_L28
       mov       edi,[rbx+8]
       test      edi,edi
       jne       near ptr M00_L23
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       test      byte ptr [7FFE3AB063D0],1
       je        near ptr M00_L27
M00_L02:
       mov       rax,2263DC02C60
       mov       r14,[rax]
M00_L03:
       mov       [rbp-30],r14
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L09
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       jne       near ptr M00_L09
       mov       r11,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],r11
       jne       short M00_L09
M00_L04:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       short M00_L08
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       jmp       short M00_L04
M00_L05:
       mov       [rdi+8],eax
       mov       edx,[rdi+8]
       cmp       edx,[rdi+0C]
       jae       near ptr M00_L12
       mov       rbx,[rdi+10]
       cmp       edx,[rbx+8]
       jae       near ptr M00_L14
       mov       ecx,edx
       mov       rax,[rbx+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [rsi+18],rcx
       jne       short M00_L11
M00_L06:
       cmp       [rdi],r14
       jne       short M00_L10
M00_L07:
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jb        short M00_L05
M00_L08:
       mov       r11d,[rdi+0C]
       mov       [rdi+8],r11d
       jmp       short M00_L15
M00_L09:
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],r14
       je        short M00_L07
M00_L10:
       mov       rcx,rdi
       mov       r11,7FFE3A191250
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L15
       mov       rcx,rdi
       mov       r11,7FFE3A191258
       call      qword ptr [r11]
M00_L11:
       mov       rdx,rax
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L06
       jmp       short M00_L13
M00_L12:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFE3AB94F48]
       int       3
M00_L13:
       mov       dword ptr [rbp-24],1
       jmp       near ptr M00_L32
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L15:
       cmp       [rdi],r14
       jne       near ptr M00_L31
M00_L16:
       xor       ebx,ebx
M00_L17:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L18:
       mov       edi,[rbx+10]
       mov       r14,[rbx+8]
       cmp       [r14+8],edi
       jb        near ptr M00_L25
       add       r14,10
       jmp       short M00_L20
M00_L19:
       lea       r14,[rbx+10]
       mov       edi,[rbx+8]
M00_L20:
       test      edi,edi
       jle       short M00_L16
       xor       ebx,ebx
M00_L21:
       mov       rdx,[r14+rbx]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M00_L22
       add       rbx,8
       dec       edi
       jne       short M00_L21
       jmp       short M00_L16
M00_L22:
       mov       ebx,1
       jmp       short M00_L17
M00_L23:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L24:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,2263DC02C10
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFE3A246BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2263DC02C18
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L25:
       call      qword ptr [7FFE3A467A08]
       int       3
M00_L26:
       mov       rcx,r11
       mov       r11,7FFE3A191268
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L29
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,rbx
       mov       r11,7FFE3A191270
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L29:
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rcx,r14
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2263DC02C60
       mov       r14,[rcx]
       jmp       near ptr M00_L03
M00_L30:
       mov       rcx,rbx
       mov       r11,7FFE3A191248
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L03
M00_L31:
       mov       rcx,rdi
       mov       r11,7FFE3A191260
       call      qword ptr [r11]
       jmp       near ptr M00_L16
M00_L32:
       call      M00_L34
       nop
       mov       ebx,[rbp-24]
       jmp       near ptr M00_L17
M00_L33:
       xor       ebx,ebx
       jmp       near ptr M00_L17
M00_L34:
       sub       rsp,28
       cmp       qword ptr [rbp-30],0
       je        short M00_L35
       mov       r14,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-30]
       cmp       [rdi],r14
       je        short M00_L35
       mov       rcx,rdi
       mov       r11,7FFE3A191260
       call      qword ptr [r11]
M00_L35:
       nop
       add       rsp,28
       ret
; Total bytes of code 928
```
```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark+<>c.<IsNotEmptyNotFound>b__4_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       xor       eax,eax
       ret
; Total bytes of code 3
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
       call      qword ptr [7FFE3A946FE8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFE3A245C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,26C34C00B28
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AA70A70],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,26C34C00BD8
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,26C1EC00068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,517807F0
       mov       r10d,9ADA2028
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A180E00
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A180E08
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A180DF8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA3F990]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A45E298]
       mov       ecx,71
       mov       rdx,7FFE3A672AC8
       call      qword ptr [7FFE3A457798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A514F28
       call      qword ptr [7FFE3A457798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A237840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A672AC8
       call      qword ptr [7FFE3A457798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A237840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA3FB40]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA3EEC8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A180E18
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A180E20
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,26C34C00BD8
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A180DF0
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A180E10
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A180E10
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,2ACB3B20008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA3F4B0]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,208C9800B28
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AA50A70],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,208C9800BD8
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,208B3800068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,14EA8811
       mov       r10d,5D709372
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A160C78
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A160C80
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A160C70
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA1F9C0]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A43E298]
       mov       ecx,71
       mov       rdx,7FFE3A652AC8
       call      qword ptr [7FFE3A437798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A4F4F28
       call      qword ptr [7FFE3A437798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A217840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A652AC8
       call      qword ptr [7FFE3A437798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A217840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA1D8A8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA1D8C0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A160C90
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A160C98
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,208C9800BD8
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A160C68
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A160C88
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A160C88
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,24948800008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA1F4E0]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A215C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,20D5DC00B10
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AA0CC78],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,20D5DC00B40
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,20D47C00068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,6A451B18
       mov       r10d,12F95D91
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A180B70
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A180B78
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A180B68
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA3C4B0]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A45E298]
       mov       ecx,71
       mov       rdx,7FFE3A672AC8
       call      qword ptr [7FFE3A457798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A514F28
       call      qword ptr [7FFE3A457798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A237840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A672AC8
       call      qword ptr [7FFE3A457798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A237840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA3C648]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA3C660]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A180B88
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A180B90
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,20D5DC00B40
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A180B60
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A180B80
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A180B80
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,24DDCC50008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA3CBB8]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A235C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,1743F802B08
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AA5D2B8],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,1743F802BD0
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,1743F800068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,658282A8
       mov       r10d,4B0C1027
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A190C68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A190C70
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A190C60
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA3F990]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A46E298]
       mov       ecx,71
       mov       rdx,7FFE3A682AC8
       call      qword ptr [7FFE3A467798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A524F28
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A247840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A682AC8
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A247840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA3FAC8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA3EE80]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A190C80
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A190C88
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1743F802BD0
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A190C58
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A190C78
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A190C78
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,1B4D4620008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA3F468]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A245C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,2E4F1402B08
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AA2CC78],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,2E4F1402B18
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,2E4F1400068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,8C696D5B
       mov       r10d,0D78CA249
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A160E30
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A160E38
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A160E28
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA07DC8]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A43E298]
       mov       ecx,71
       mov       rdx,7FFE3A652AC8
       call      qword ptr [7FFE3A437798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A4F4F28
       call      qword ptr [7FFE3A437798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A217840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A652AC8
       call      qword ptr [7FFE3A437798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A217840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA0FB70]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA0EF40]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A160E48
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A160E50
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2E4F1402B18
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A160E20
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A160E40
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A160E40
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,325863F0008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA0F528]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A215C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,1C42CC00B28
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AA5FCD8],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,1C42CC00B38
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,1C416C00068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,3F94C290
       mov       r10d,3A6FC623
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A190CB0
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A190CB8
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A190CA8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA36E08]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A46E298]
       mov       ecx,71
       mov       rdx,7FFE3A682AC8
       call      qword ptr [7FFE3A467798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A524F28
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A247840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A682AC8
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A247840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA3D758]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA3D770]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A190CC8
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A190CD0
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1C42CC00B38
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A190CA0
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A190CC0
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A190CC0
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,204ABD20008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA3F5B8]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A245C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,1FF12C02B38
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AAA6F80],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,1FF12C02B48
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,1FF12C00068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,8FE04ACF
       mov       r10d,3C213088
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A190EA8
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A190EB0
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A190EA0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA5D800]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A46E298]
       mov       ecx,71
       mov       rdx,7FFE3A682AC8
       call      qword ptr [7FFE3A467798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A524F28
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A247840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A682AC8
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A247840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3AA5F270]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3AA5F288]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A190EC0
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A190EC8
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1FF12C02B48
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A190E98
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A190EB8
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A190EB8
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M01_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M01_L01
       test      rsi,rsi
       je        short M01_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M01_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      rsi,rsi
       je        short M01_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L03
M01_L02:
       mov       rax,23FA7B00008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AB040F0]
       int       3
; Total bytes of code 244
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
       jmp       qword ptr [7FFE3A245C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GenerateHashCode()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       test      rsi,rsi
       je        near ptr M00_L24
       mov       rcx,1A531C00BE0
       mov       rdi,[rcx]
       mov       r14d,1997
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M00_L29
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       near ptr M00_L25
       mov       r15d,[rcx+8]
       test      r15d,r15d
       je        near ptr M00_L28
M00_L00:
       mov       rsi,[rsi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L27
       mov       r15d,[rsi+8]
       test      r15d,r15d
       jne       near ptr M00_L23
       test      byte ptr [7FFE3AACFCD8],1
       je        near ptr M00_L26
M00_L01:
       mov       rcx,1A531C00BF0
       mov       rcx,[rcx]
M00_L02:
       mov       [rbp-38],rcx
M00_L03:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       jne       near ptr M00_L19
       mov       ecx,[rax+8]
       inc       ecx
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L11
       mov       [rax+8],ecx
       mov       ecx,[rax+8]
       cmp       ecx,[rax+0C]
       jae       near ptr M00_L20
       mov       rcx,[rax+10]
       mov       r11d,[rax+8]
       cmp       r11d,[rcx+8]
       jae       near ptr M00_L21
       mov       rdx,[rcx+r11*8+10]
M00_L04:
       test      rdx,rdx
       je        short M00_L03
       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rcx
       jne       near ptr M00_L18
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M00_L13
       mov       rcx,1A51BC00068
       mov       rcx,[rcx]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rcx],r8
       jne       near ptr M00_L17
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,7768C09E
       mov       r10d,480A0F78
       cmp       edx,8
       jb        near ptr M00_L09
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rcx]
       mov       r11d,[rcx+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       r11d,r8d
       mov       r8d,r10d
       xor       r8d,r11d
       rol       r11d,14
       add       r11d,r8d
       rol       r8d,9
       xor       r8d,r11d
       rol       r11d,1B
       add       r11d,r8d
       rol       r8d,13
       mov       r10d,r11d
       add       rcx,8
       dec       r9d
       mov       eax,r8d
       mov       r8d,r10d
       mov       r10d,eax
       jne       short M00_L05
       test      dl,4
       jne       short M00_L10
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       ecx,[rcx+r9-4]
       shr       ecx,8
       or        ecx,80000000
       not       edx
       shl       edx,3
       shrx      ecx,ecx,edx
M00_L07:
       add       ecx,r8d
       mov       edx,r10d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r8d,ecx
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       mov       r10d,edx
       rol       r10d,13
       xor       r8d,r10d
M00_L08:
       mov       ecx,r14d
       shl       ecx,5
       xor       ecx,r14d
       mov       r14d,ecx
       xor       r14d,r8d
       jmp       near ptr M00_L03
M00_L09:
       cmp       edx,4
       jb        short M00_L14
M00_L10:
       add       r8d,[rcx]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L11:
       mov       ecx,[rax+0C]
       mov       [rax+8],ecx
       jmp       near ptr M00_L22
M00_L12:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A171100
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rax,[rbp-38]
       jmp       near ptr M00_L04
M00_L13:
       xor       r8d,r8d
       jmp       short M00_L08
M00_L14:
       mov       r9d,80
       test      dl,1
       je        short M00_L15
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rcx+r9]
       or        r9d,8000
M00_L15:
       test      dl,2
       je        short M00_L16
       shl       r9d,10
       movzx     ecx,word ptr [rcx]
       or        r9d,ecx
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L16:
       mov       ecx,r9d
       jmp       near ptr M00_L07
M00_L17:
       mov       r8,[rcx]
       mov       r8,[r8+48]
       call      qword ptr [r8+18]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L18:
       mov       rcx,rdi
       mov       r11,7FFE3A171108
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M00_L08
M00_L19:
       mov       rcx,rax
       mov       r11,7FFE3A1710F8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L12
       jmp       near ptr M00_L30
M00_L20:
       mov       ecx,[rax+8]
       call      qword ptr [7FFE3AA4EF88]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rax,[rbx+90]
       mov       [rax+38],r14d
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       dword ptr [r13+8],0FFFFFFFF
       mov       [r13+0C],r15d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFE3A44E298]
       mov       ecx,71
       mov       rdx,7FFE3A662AC8
       call      qword ptr [7FFE3A447798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE3A504F28
       call      qword ptr [7FFE3A447798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A227840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFE3A662AC8
       call      qword ptr [7FFE3A447798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A227840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE3A91FA80]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3A91FA98]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L25:
       mov       r11,7FFE3A171118
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        short M00_L28
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L27:
       mov       rcx,rsi
       mov       r11,7FFE3A171120
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L28:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1A531C00BF0
       mov       rcx,[rcx]
       jmp       near ptr M00_L02
M00_L29:
       mov       rcx,rsi
       mov       r11,7FFE3A1710F0
       call      qword ptr [r11]
       mov       rcx,rax
       jmp       near ptr M00_L02
M00_L30:
       mov       rcx,[rbp-38]
       mov       r11,7FFE3A171110
       call      qword ptr [r11]
       jmp       near ptr M00_L22
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M00_L31
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rax,[rbp-38]
       cmp       [rax],rcx
       je        short M00_L31
       mov       rcx,rax
       mov       r11,7FFE3A171110
       call      qword ptr [r11]
M00_L31:
       nop
       add       rsp,28
       ret
; Total bytes of code 1228
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rsi,rsi
       je        near ptr M01_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M01_L00
       test      rbx,rbx
       je        near ptr M01_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M01_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M01_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE3A225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L00:
       test      rbx,rbx
       je        short M01_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M01_L02
M01_L01:
       mov       rax,1E5B0D00008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L04:
       call      qword ptr [7FFE3AA4FDC8]
       int       3
; Total bytes of code 235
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
       jmp       qword ptr [7FFE3A225C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A180DD0
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A180DC8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A93DBF0]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A180DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A180DD8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A180B40
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A180B38
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A916340]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A180B50
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A180B48
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A190DD0
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A190DC8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A96E028]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A190DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A190DD8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A180DD0
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A180DC8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A95E058]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A180DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A180DD8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A190DD0
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A190DC8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A96E0A0]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A190DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A190DD8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A170DD0
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A170DC8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A94E0A0]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A170DE0
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A170DD8
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A170F18
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A170F10
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A94F840]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A170F28
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A170F20
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       mov       rbp,[rbx+50]
       test      rsi,rsi
       je        near ptr M00_L07
       test      edi,edi
       jl        near ptr M00_L07
       mov       r14,[rsi]
       mov       r15,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       r14,r15
       jne       near ptr M00_L03
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L02
       mov       r13d,[rcx+8]
M00_L00:
       cmp       edi,r13d
       jge       near ptr M00_L07
       cmp       r14,r15
       jne       near ptr M00_L06
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       short M00_L05
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L04
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
M00_L01:
       mov       [rsp+28],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       mov       r11,7FFE3A171218
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L03:
       mov       rcx,rsi
       mov       r11,7FFE3A171210
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L00
M00_L04:
       call      qword ptr [7FFE3A9268E0]
       int       3
M00_L05:
       mov       edx,edi
       mov       r11,7FFE3A171228
       call      qword ptr [r11]
       mov       r14,rax
       jmp       short M00_L01
M00_L06:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A171220
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L07:
       mov       r14,rbp
       jmp       near ptr M00_L01
; Total bytes of code 304
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A160B40
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A160B38
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A8F6370]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A160B50
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A160B48
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A180B40
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A180B38
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A916358]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A180B50
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A180B48
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A160B40
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A160B38
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A8F6388]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A160B50
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A160B48
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A170B40
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A170B38
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A906370]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A170B50
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A170B48
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A180B40
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A180B38
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A916370]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A180B50
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A180B48
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A170D80
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A170D78
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A906388]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A170D90
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A170D88
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A170F20
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A170F18
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3A94F810]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A170F30
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A170F28
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.ReadOnlyCollectionExtensionsBenchmark.TryGetValue()
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       edi,[rbx+238]
       test      rsi,rsi
       je        near ptr M00_L05
       test      edi,edi
       jl        near ptr M00_L05
       mov       rbp,[rsi]
       mov       r14,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rbp,r14
       jne       near ptr M00_L04
       mov       rcx,[rsi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],r11
       jne       short M00_L03
       mov       r15d,[rcx+8]
M00_L00:
       cmp       edi,r15d
       jge       near ptr M00_L05
       cmp       rbp,r14
       jne       near ptr M00_L08
       mov       rcx,[rsi+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rcx],rax
       jne       near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,edi
       jbe       short M00_L06
       mov       eax,edi
       mov       rbp,[rcx+rax*8+10]
M00_L01:
       mov       ecx,1
M00_L02:
       mov       rdx,[rbx+90]
       mov       [rdx+4C],cl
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
       pop       r14
       pop       r15
       ret
M00_L03:
       mov       r11,7FFE3A1811C0
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,rsi
       mov       r11,7FFE3A1811B8
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L00
M00_L05:
       xor       ebp,ebp
       xor       ecx,ecx
       jmp       short M00_L02
M00_L06:
       call      qword ptr [7FFE3AA55B90]
       int       3
M00_L07:
       mov       edx,edi
       mov       r11,7FFE3A1811D0
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
M00_L08:
       mov       rcx,rsi
       mov       edx,edi
       mov       r11,7FFE3A1811C8
       call      qword ptr [r11]
       mov       rbp,rax
       jmp       near ptr M00_L01
; Total bytes of code 319
```

