## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,1F6E7002B58
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L09
       cmp       rcx,rdx
       je        near ptr M00_L10
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L11
M00_L01:
       mov       rbx,[rax+8]
       mov       rcx,rbx
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L16
       cmp       r14,r8
       je        near ptr M00_L15
       test      r14,r14
       je        near ptr M00_L14
       test      r8,r8
       je        near ptr M00_L14
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L12
       test      rcx,rcx
       je        near ptr M00_L13
       test      rdx,rdx
       je        near ptr M00_L13
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L13
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58EFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       near ptr M00_L18
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L19
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L17
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF613CC58
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
M00_L07:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       call      qword ptr [7FFCF5B0EB20]
       mov       ecx,1269
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B0C030]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B0C030]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B0C030]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF6197858]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5D1ECE8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L10:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF611CE88]
       mov       ebx,eax
       jmp       near ptr M00_L07
M00_L11:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF6197870]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L12:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L13:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L14:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L15:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L16:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L17:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L18:
       mov       dword ptr [rbp-34],1
       jmp       short M00_L20
M00_L19:
       call      qword ptr [7FFCF5B0C9C0]
       int       3
M00_L20:
       mov       ebx,[rbp-34]
       jmp       near ptr M00_L07
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1F6E7002C20
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5830EE8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830EF0
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830EF8
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L20
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830EF8
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 969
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59C0458
       mov       [rbp-60],rax
       lea       rax,[M02_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M02_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,2377BE80008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF5F45368]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A54B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF613CC58
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 148
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,26698000B10
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L09
       cmp       rcx,rdx
       je        near ptr M00_L10
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L11
M00_L01:
       mov       rbx,[rax+8]
       mov       rcx,rbx
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L16
       cmp       r14,r8
       je        near ptr M00_L15
       test      r14,r14
       je        near ptr M00_L14
       test      r8,r8
       je        near ptr M00_L14
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L12
       test      rcx,rcx
       je        near ptr M00_L13
       test      rdx,rdx
       je        near ptr M00_L13
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L13
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58DFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       near ptr M00_L18
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L19
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L17
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF60ACCE0
       call      qword ptr [7FFCF58DC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
M00_L07:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       call      qword ptr [7FFCF5AFE298]
       mov       ecx,1269
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58D7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58D7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF60ECC18]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF60ECC30]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L10:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF5FCF558]
       mov       ebx,eax
       jmp       near ptr M00_L07
M00_L11:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF60ECC48]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L12:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L13:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L14:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L15:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L16:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L17:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L18:
       mov       dword ptr [rbp-34],1
       jmp       short M00_L20
M00_L19:
       call      qword ptr [7FFCF5AFC138]
       int       3
M00_L20:
       mov       ebx,[rbp-34]
       jmp       near ptr M00_L07
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,26698000B48
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5820B58
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5820B60
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5820B68
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L20
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5820B68
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 970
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rdx
       mov       [rbp-9C],r8
       mov       rdx,rcx
       mov       [rbp-0A4],rdx
       xor       ecx,ecx
       mov       [rbp-0AC],rcx
       mov       r9d,0FFFFFFFF
       mov       [rbp-94],r9d
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[rbp-9C]
       mov       rdx,[rbp-0A4]
       mov       rcx,[rbp-0AC]
       mov       r9d,[rbp-94]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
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
; Total bytes of code 166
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,2A717180008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF60ED0B0]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58D5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A44B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF60ACCE0
       call      qword ptr [7FFCF58DC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,2548CC00B28
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L09
       cmp       rcx,rdx
       je        near ptr M00_L10
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L11
M00_L01:
       mov       rbx,[rax+8]
       mov       rcx,rbx
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L16
       cmp       r14,r8
       je        near ptr M00_L15
       test      r14,r14
       je        near ptr M00_L14
       test      r8,r8
       je        near ptr M00_L14
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L12
       test      rcx,rcx
       je        near ptr M00_L13
       test      rdx,rdx
       je        near ptr M00_L13
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L13
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58FFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       near ptr M00_L18
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L19
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L17
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF612F310
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
M00_L07:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF611E238]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF611E250]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L10:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF61172E8]
       mov       ebx,eax
       jmp       near ptr M00_L07
M00_L11:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF61D4420]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L12:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L13:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L14:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L15:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L16:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L17:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L18:
       mov       dword ptr [rbp-34],1
       jmp       short M00_L20
M00_L19:
       call      qword ptr [7FFCF5B1C138]
       int       3
M00_L20:
       mov       ebx,[rbp-34]
       jmp       near ptr M00_L07
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2548CC00BC0
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5840C58
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840C68
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L20
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840C68
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 970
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59D0458
       mov       [rbp-60],rax
       lea       rax,[M02_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M02_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,2950BB90008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF611FD38]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A64B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF612F310
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,20006400B28
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L09
       cmp       rcx,rdx
       je        near ptr M00_L10
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L11
M00_L01:
       mov       rbx,[rax+8]
       mov       rcx,rbx
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L16
       cmp       r14,r8
       je        near ptr M00_L15
       test      r14,r14
       je        near ptr M00_L14
       test      r8,r8
       je        near ptr M00_L14
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L12
       test      rcx,rcx
       je        near ptr M00_L13
       test      rdx,rdx
       je        near ptr M00_L13
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L13
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58EFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       near ptr M00_L18
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L19
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L17
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF611F310
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
M00_L07:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L08:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF610DD10]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF610DD28]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L10:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF6107318]
       mov       ebx,eax
       jmp       near ptr M00_L07
M00_L11:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF61C4438]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L12:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L13:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L14:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L15:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L16:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L17:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L18:
       mov       dword ptr [rbp-34],1
       jmp       short M00_L20
M00_L19:
       call      qword ptr [7FFCF5B0C138]
       int       3
M00_L20:
       mov       ebx,[rbp-34]
       jmp       near ptr M00_L07
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,20006400BC0
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5830C50
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830C58
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830C60
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L20
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830C60
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 970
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59C0458
       mov       [rbp-60],rax
       lea       rax,[M02_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M02_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,24085490008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF610FD38]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A54B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF611F310
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L10
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,15F18800B28
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L11
       cmp       rcx,rdx
       je        near ptr M00_L12
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L13
M00_L01:
       mov       rcx,[rax+8]
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       rbx,[rax+8]
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L18
       cmp       r14,r8
       je        near ptr M00_L17
       test      r14,r14
       je        near ptr M00_L16
       test      r8,r8
       je        near ptr M00_L16
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L14
       test      rcx,rcx
       je        near ptr M00_L15
       test      rdx,rdx
       je        near ptr M00_L15
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L15
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58EFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       short M00_L07
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L20
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L19
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF611F310
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
       jmp       short M00_L09
M00_L07:
       mov       dword ptr [rbp-34],1
M00_L08:
       mov       ebx,[rbp-34]
M00_L09:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L10:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF610DB00]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF610DB18]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L12:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF6107318]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L13:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF61C4468]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L14:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L15:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L16:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L17:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L18:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L19:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L20:
       call      qword ptr [7FFCF5B0C138]
       int       3
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,15F18800BC0
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5830DE0
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830DE8
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830DF0
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5830DF0
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 962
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59C0458
       mov       [rbp-60],rax
       lea       rax,[M02_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M02_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,19F97610008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF610FD38]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A54B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF611F310
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L11
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,27895C00B28
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L12
       cmp       rcx,rdx
       je        near ptr M00_L13
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L14
M00_L01:
       mov       rcx,[rax+8]
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L22
       mov       rbx,[rax+8]
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       near ptr M00_L05
M00_L02:
       mov       rdx,7FFCF612ED98
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M00_L03:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L19
       cmp       r14,r8
       je        near ptr M00_L18
       test      r14,r14
       je        near ptr M00_L17
       test      r8,r8
       je        near ptr M00_L17
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L15
       test      rcx,rcx
       je        near ptr M00_L16
       test      rdx,rdx
       je        near ptr M00_L16
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L16
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58FFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       test      eax,eax
       mov       r14d,r15d
       jne       short M00_L07
M00_L05:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L21
       cmp       r14d,[rbx+38]
       jae       short M00_L10
M00_L06:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L26
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L20
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        near ptr M00_L02
       jmp       near ptr M00_L03
M00_L07:
       mov       dword ptr [rbp-34],1
M00_L08:
       mov       ebx,[rbp-34]
M00_L09:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L10:
       xor       ebx,ebx
       jmp       short M00_L09
M00_L11:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF611DD28]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF611DD40]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L12:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L13:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF6117210]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L14:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF61D4408]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L15:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L16:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L17:
       xor       eax,eax
       jmp       near ptr M00_L04
M00_L18:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L19:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L04
M00_L20:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L06
       jmp       near ptr M00_L10
M00_L21:
       call      qword ptr [7FFCF5B1C138]
       int       3
M00_L22:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,27895C00BC0
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5840C50
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L24
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840C58
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L23
       mov       dword ptr [rbp-34],1
       jmp       short M00_L25
M00_L24:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L25:
       call      M00_L27
       jmp       near ptr M00_L08
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L27:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L28
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
M00_L28:
       nop
       add       rsp,28
       ret
; Total bytes of code 965
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59D0458
       mov       [rbp-60],rax
       lea       rax,[M01_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M01_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M01_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M01_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M02_L02
       cmp       rcx,rdx
       je        near ptr M02_L12
       cmp       r8,20
       jb        near ptr M02_L09
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M02_L08
M02_L00:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       je        short M02_L07
M02_L01:
       xor       eax,eax
       vzeroupper
       ret
M02_L02:
       cmp       r8,4
       jae       short M02_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M02_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M02_L03:
       test      r8b,1
       je        short M02_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M02_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M02_L06
M02_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M02_L06:
       vzeroupper
       ret
M02_L07:
       add       rax,20
       cmp       r8,rax
       ja        short M02_L00
M02_L08:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M02_L01
       jmp       short M02_L12
M02_L09:
       cmp       r8,10
       jb        short M02_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        short M02_L11
M02_L10:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       jne       near ptr M02_L01
       add       rax,10
       cmp       r8,rax
       ja        short M02_L10
M02_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb eax,xmm0
       cmp       eax,0FFFF
       jne       near ptr M02_L01
M02_L12:
       mov       eax,1
       vzeroupper
       ret
M02_L13:
       lea       rax,[r8-8]
       mov       r8,[rcx]
       sub       r8,[rdx]
       mov       rcx,[rcx+rax]
       sub       rcx,[rdx+rax]
       or        rcx,r8
       sete      al
       movzx     eax,al
       jmp       near ptr M02_L06
; Total bytes of code 297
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,2B914C10008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF611FCD8]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A64B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF612ED98
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L10
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,1BAC1C00B38
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L11
       cmp       rcx,rdx
       je        near ptr M00_L12
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L13
M00_L01:
       mov       rcx,[rax+8]
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       rbx,[rax+8]
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L18
       cmp       r14,r8
       je        near ptr M00_L17
       test      r14,r14
       je        near ptr M00_L16
       test      r8,r8
       je        near ptr M00_L16
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L14
       test      rcx,rcx
       je        near ptr M00_L15
       test      rdx,rdx
       je        near ptr M00_L15
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L15
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58FFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       short M00_L07
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L20
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L19
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF6154E28
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
       jmp       short M00_L09
M00_L07:
       mov       dword ptr [rbp-34],1
M00_L08:
       mov       ebx,[rbp-34]
M00_L09:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L10:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF602ED30]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF602ED48]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L12:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF612D3C8]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L13:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF61C51B8]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L14:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L15:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L16:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L17:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L18:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L19:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L20:
       call      qword ptr [7FFCF5B1C138]
       int       3
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1BAC1C00C28
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF5840E48
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840E50
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840E58
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF5840E58
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 962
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59D0458
       mov       [rbp-60],rax
       lea       rax,[M02_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M02_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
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
       je        near ptr M03_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L01
       test      rsi,rsi
       je        short M03_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M03_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M03_L00:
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
M03_L01:
       test      rsi,rsi
       je        short M03_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L03
M03_L02:
       mov       rax,1FB40D80008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L03:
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
M03_L04:
       call      qword ptr [7FFCF61C4468]
       int       3
; Total bytes of code 244
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A64B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF6154E28
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValueComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-34],eax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       rsi,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,[rbp+10]
       mov       r14,[rcx+50]
       mov       r15,r14
       cmp       [rbx],bl
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L10
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+8]
       mov       rdx,24DE3400C18
       mov       rdx,[rdx]
       cmp       [rcx],rsi
       jne       near ptr M00_L11
       cmp       rcx,rdx
       je        near ptr M00_L12
M00_L00:
       mov       rax,[rbx+28]
       test      rax,rax
       je        near ptr M00_L13
M00_L01:
       mov       rcx,[rax+8]
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       je        near ptr M00_L21
       mov       rbx,[rax+8]
       mov       edi,[rbx+44]
       xor       r14d,r14d
       jmp       short M00_L04
M00_L02:
       mov       rcx,[r13+8]
       mov       r8,[r13+10]
       cmp       [rcx],rsi
       jne       near ptr M00_L18
       cmp       r14,r8
       je        near ptr M00_L17
       test      r14,r14
       je        near ptr M00_L16
       test      r8,r8
       je        near ptr M00_L16
       mov       rcx,[r14+28]
       mov       rdx,[r8+28]
       cmp       rcx,rdx
       je        near ptr M00_L14
       test      rcx,rcx
       je        near ptr M00_L15
       test      rdx,rdx
       je        near ptr M00_L15
       mov       r8d,[rcx+8]
       cmp       r8d,[rdx+8]
       jne       near ptr M00_L15
       add       rcx,0C
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFCF58FFBD0]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
M00_L03:
       test      eax,eax
       mov       r14d,r15d
       jne       short M00_L07
M00_L04:
       cmp       edi,[rbx+44]
       jne       near ptr M00_L20
       cmp       r14d,[rbx+38]
       jae       short M00_L06
M00_L05:
       mov       rcx,[rbx+10]
       lea       edx,[r14+1]
       mov       r15d,edx
       cmp       r14d,[rcx+8]
       jae       near ptr M00_L25
       mov       edx,r14d
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        near ptr M00_L19
       mov       r14,[rcx+8]
       mov       rcx,[r13]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       jne       near ptr M00_L02
       mov       rdx,7FFCF61C8BD8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M00_L02
M00_L06:
       xor       ebx,ebx
       jmp       short M00_L09
M00_L07:
       mov       dword ptr [rbp-34],1
M00_L08:
       mov       ebx,[rbp-34]
M00_L09:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L10:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF6026880]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF6026898]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L11:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        near ptr M00_L00
M00_L12:
       mov       rdx,[r13+10]
       mov       rcx,rbx
       call      qword ptr [7FFCF613F7C8]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L13:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+ValueCollection
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFCF62755C0]
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rdi
       jmp       near ptr M00_L01
M00_L14:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L15:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L16:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L17:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L18:
       mov       rdx,r14
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L19:
       cmp       r15d,[rbx+38]
       mov       r14d,r15d
       jb        near ptr M00_L05
       jmp       near ptr M00_L06
M00_L20:
       call      qword ptr [7FFCF5B1C138]
       int       3
M00_L21:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,24DE3400C58
       mov       rcx,[rcx]
       mov       [rbp-40],rcx
M00_L22:
       mov       rcx,[rbp-40]
       mov       r11,[rcx]
       mov       r11,7FFCF58410D8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L23
       mov       rcx,[rbp-40]
       mov       r11,7FFCF58410E0
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,r13
       mov       rax,offset DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
       call      rax
       test      eax,eax
       je        short M00_L22
       mov       dword ptr [rbp-34],1
       jmp       short M00_L24
M00_L23:
       mov       rcx,[rbp-40]
       mov       r11,7FFCF58410E8
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L24:
       call      M00_L26
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L27
       mov       rcx,[rbp-40]
       mov       r11,7FFCF58410E8
       call      qword ptr [r11]
M00_L27:
       nop
       add       rsp,28
       ret
; Total bytes of code 962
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
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       mov       rbx,rcx
       mov       rsi,rdx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       r8,rsp
       mov       [rbp-58],r8
       mov       r8,rbp
       mov       [rbp-48],r8
       xor       r8d,r8d
       mov       [rsp+20],r8
       mov       r8,rsi
       mov       rdx,rbx
       xor       ecx,ecx
       mov       r9d,0FFFFFFFF
       mov       rax,7FFCF59D0458
       mov       [rbp-60],rax
       lea       rax,[M02_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD5552C1F0
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M02_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-68]
       mov       [rdi+8],rcx
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 174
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
       je        near ptr M03_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M03_L00
       test      rbx,rbx
       je        near ptr M03_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M03_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L00:
       test      rbx,rbx
       je        short M03_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M03_L02
M03_L01:
       mov       rax,28E62500008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L04:
       call      qword ptr [7FFCF62740D8]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M04_L00
       ret
M04_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary`2+<>c__DisplayClass23_0[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<ContainsValue>b__0(System.__Canon)
; 		return this.Values.Any(v => comparer.Equals(v, value));
; 		                            ^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+18]
       test      r11,r11
       je        short M05_L01
M05_L00:
       mov       rcx,[rbx+8]
       mov       r8,[rbx+10]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparer
       cmp       [rcx],rdx
       jne       short M05_L05
       cmp       rsi,r8
       je        short M05_L02
       test      rsi,rsi
       je        short M05_L04
       test      r8,r8
       je        short M05_L04
       mov       rcx,[rsi+28]
       mov       rdx,[r8+28]
       mov       r8d,4
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF5A64B40]; System.String.Equals(System.String, System.String, System.StringComparison)
M05_L01:
       mov       rdx,7FFCF61C8BD8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M05_L00
M05_L02:
       mov       eax,1
M05_L03:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L04:
       xor       eax,eax
       jmp       short M05_L03
M05_L05:
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [r11]
; Total bytes of code 149
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L04
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        near ptr M00_L05
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jle       short M00_L02
M00_L00:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L10
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L01
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L01
       mov       rdx,rdi
       mov       r11,7FFCF5830B30
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L09
M00_L01:
       inc       r14d
       cmp       r14d,[rsi+38]
       jl        short M00_L00
M00_L02:
       xor       eax,eax
M00_L03:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L04:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF60FCB88]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF60FCBA0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       xor       eax,eax
       jmp       short M00_L08
M00_L06:
       cmp       eax,[rbp+8]
       jae       short M00_L10
       lea       rcx,[rax+rax*2]
       cmp       dword ptr [rbp+rcx*8+24],0FFFFFFFF
       jl        short M00_L07
       lea       rcx,[rax+rax*2]
       cmp       qword ptr [rbp+rcx*8+18],0
       je        short M00_L09
M00_L07:
       inc       eax
M00_L08:
       cmp       eax,[rsi+38]
       jl        short M00_L06
       jmp       near ptr M00_L02
M00_L09:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L10:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 413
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1D39C6B0008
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
       call      qword ptr [7FFCF60FCEB8]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L04
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        near ptr M00_L05
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jle       short M00_L02
M00_L00:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L10
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L01
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L01
       mov       rdx,rdi
       mov       r11,7FFCF5850DB8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L09
M00_L01:
       inc       r14d
       cmp       r14d,[rsi+38]
       jl        short M00_L00
M00_L02:
       xor       eax,eax
M00_L03:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L04:
       call      qword ptr [7FFCF5B2E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF612DC98]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF612DCB0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       xor       eax,eax
       jmp       short M00_L08
M00_L06:
       cmp       eax,[rbp+8]
       jae       short M00_L10
       lea       rcx,[rax+rax*2]
       cmp       dword ptr [rbp+rcx*8+24],0FFFFFFFF
       jl        short M00_L07
       lea       rcx,[rax+rax*2]
       cmp       qword ptr [rbp+rcx*8+18],0
       je        short M00_L09
M00_L07:
       inc       eax
M00_L08:
       cmp       eax,[rsi+38]
       jl        short M00_L06
       jmp       near ptr M00_L02
M00_L09:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L10:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 413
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,16FAFCC0008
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
       call      qword ptr [7FFCF612FCC0]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L05
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        near ptr M00_L06
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jg        short M00_L04
M00_L00:
       xor       eax,eax
M00_L01:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L02:
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L03
       mov       rdx,rdi
       mov       r11,7FFCF5850C30
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L10
M00_L03:
       inc       r14d
       cmp       r14d,[rsi+38]
       jge       short M00_L00
M00_L04:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L11
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L03
       jmp       short M00_L02
M00_L05:
       call      qword ptr [7FFCF5B2E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF612DAA0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF612DAB8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L06:
       xor       eax,eax
       jmp       short M00_L09
M00_L07:
       cmp       eax,[rbp+8]
       jae       short M00_L11
       lea       rcx,[rax+rax*2]
       cmp       dword ptr [rbp+rcx*8+24],0FFFFFFFF
       jl        short M00_L08
       lea       rcx,[rax+rax*2]
       cmp       qword ptr [rbp+rcx*8+18],0
       je        short M00_L10
M00_L08:
       inc       eax
M00_L09:
       cmp       eax,[rsi+38]
       jl        short M00_L07
       jmp       near ptr M00_L00
M00_L10:
       mov       eax,1
       jmp       near ptr M00_L01
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 415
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,218AD780008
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
       call      qword ptr [7FFCF612FCC0]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L04
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        near ptr M00_L05
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jle       short M00_L02
M00_L00:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L10
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L01
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L01
       mov       rdx,rdi
       mov       r11,7FFCF5840C28
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L09
M00_L01:
       inc       r14d
       cmp       r14d,[rsi+38]
       jl        short M00_L00
M00_L02:
       xor       eax,eax
M00_L03:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L04:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF611DAA0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF611DAB8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       xor       eax,eax
       jmp       short M00_L08
M00_L06:
       cmp       eax,[rbp+8]
       jae       short M00_L10
       lea       rcx,[rax+rax*2]
       cmp       dword ptr [rbp+rcx*8+24],0FFFFFFFF
       jl        short M00_L07
       lea       rcx,[rax+rax*2]
       cmp       qword ptr [rbp+rcx*8+18],0
       je        short M00_L09
M00_L07:
       inc       eax
M00_L08:
       cmp       eax,[rsi+38]
       jl        short M00_L06
       jmp       near ptr M00_L02
M00_L09:
       mov       eax,1
       jmp       near ptr M00_L03
M00_L10:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 413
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,25D56410008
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
       call      qword ptr [7FFCF611FCC0]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        short M00_L02
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jg        short M00_L06
M00_L00:
       xor       eax,eax
M00_L01:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L02:
       xor       eax,eax
       cmp       dword ptr [rsi+38],0
       jle       short M00_L00
       mov       ecx,[rbp+8]
       jmp       short M00_L04
M00_L03:
       inc       eax
       cmp       eax,[rsi+38]
       jge       short M00_L00
M00_L04:
       cmp       eax,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[rax+rax*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L03
       cmp       qword ptr [rcx+8],0
       jne       short M00_L03
       jmp       short M00_L07
M00_L05:
       inc       r14d
       cmp       r14d,[rsi+38]
       jge       short M00_L00
M00_L06:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L05
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L05
       mov       rdx,rdi
       mov       r11,7FFCF5830DA8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L05
M00_L07:
       mov       eax,1
       jmp       near ptr M00_L01
M00_L08:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF610DAB8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF610DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 414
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1D7E6E70008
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
       call      qword ptr [7FFCF610FD08]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        short M00_L02
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jg        short M00_L06
M00_L00:
       xor       eax,eax
M00_L01:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L02:
       xor       eax,eax
       cmp       dword ptr [rsi+38],0
       jle       short M00_L00
       mov       ecx,[rbp+8]
       jmp       short M00_L04
M00_L03:
       inc       eax
       cmp       eax,[rsi+38]
       jge       short M00_L00
M00_L04:
       cmp       eax,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[rax+rax*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L03
       cmp       qword ptr [rcx+8],0
       jne       short M00_L03
       jmp       short M00_L07
M00_L05:
       inc       r14d
       cmp       r14d,[rsi+38]
       jge       short M00_L00
M00_L06:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L05
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L05
       mov       rdx,rdi
       mov       r11,7FFCF5820DA8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L05
M00_L07:
       mov       eax,1
       jmp       near ptr M00_L01
M00_L08:
       call      qword ptr [7FFCF5AFE298]
       mov       ecx,1269
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58D7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58D7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF60FDAA0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF60FDAB8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 414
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1C8C0C20008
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
       call      qword ptr [7FFCF60FFCC0]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        short M00_L02
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jg        short M00_L06
M00_L00:
       xor       eax,eax
M00_L01:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L02:
       xor       eax,eax
       cmp       dword ptr [rsi+38],0
       jle       short M00_L00
       mov       ecx,[rbp+8]
       jmp       short M00_L04
M00_L03:
       inc       eax
       cmp       eax,[rsi+38]
       jge       short M00_L00
M00_L04:
       cmp       eax,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[rax+rax*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L03
       cmp       qword ptr [rcx+8],0
       jne       short M00_L03
       jmp       short M00_L07
M00_L05:
       inc       r14d
       cmp       r14d,[rsi+38]
       jge       short M00_L00
M00_L06:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L05
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L05
       mov       rdx,rdi
       mov       r11,7FFCF5830DF8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L05
M00_L07:
       mov       eax,1
       jmp       near ptr M00_L01
M00_L08:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF601ED18]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF601ED30]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 414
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,2B39BA00008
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
       call      qword ptr [7FFCF61B44E0]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ContainsValue()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rdi,[rbx+50]
       mov       rbp,rdi
       cmp       [rsi],sil
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.AutoDefaultDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+<>c__DisplayClass23_0
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
       test      rdx,rdx
       je        near ptr M00_L08
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[r14+10]
       mov       rbp,[rsi+10]
       test      rdi,rdi
       je        short M00_L02
       xor       r14d,r14d
       cmp       dword ptr [rsi+38],0
       jg        short M00_L06
M00_L00:
       xor       eax,eax
M00_L01:
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L02:
       xor       eax,eax
       cmp       dword ptr [rsi+38],0
       jle       short M00_L00
       mov       ecx,[rbp+8]
       jmp       short M00_L04
M00_L03:
       inc       eax
       cmp       eax,[rsi+38]
       jge       short M00_L00
M00_L04:
       cmp       eax,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[rax+rax*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L03
       cmp       qword ptr [rcx+8],0
       jne       short M00_L03
       jmp       short M00_L07
M00_L05:
       inc       r14d
       cmp       r14d,[rsi+38]
       jge       short M00_L00
M00_L06:
       cmp       r14d,[rbp+8]
       jae       near ptr M00_L09
       lea       rcx,[r14+r14*2]
       lea       rcx,[rbp+rcx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M00_L05
       mov       rcx,[rcx+8]
       test      rcx,rcx
       je        short M00_L05
       mov       rdx,rdi
       mov       r11,7FFCF58310A8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L05
M00_L07:
       mov       eax,1
       jmp       near ptr M00_L01
M00_L08:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,1269
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF6016838]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF6016850]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 414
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,228F50D0008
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
       call      qword ptr [7FFCF6264060]
       int       3
; Total bytes of code 235
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L08
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L05
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L09
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jle       short M00_L02
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L15
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
M00_L04:
       cmp       [r13+8],r15d
       ja        near ptr M00_L10
M00_L05:
       xor       r15d,r15d
M00_L06:
       test      r15,r15
       jne       near ptr M00_L13
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L14
       mov       rbp,[rsi+48]
M00_L07:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L08:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF60FC7C8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF60FC7E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5830B28
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L10:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       jne       short M00_L11
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5830B30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L12
M00_L11:
       mov       r15d,[r15+14]
       inc       r12d
       cmp       [r13+8],r12d
       jae       near ptr M00_L04
       call      qword ptr [7FFCF5B07A08]
       int       3
M00_L12:
       add       r15,8
       jmp       near ptr M00_L06
M00_L13:
       mov       rbp,[r15]
       jmp       near ptr M00_L07
M00_L14:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L07
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 636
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,29B62C60008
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
       call      qword ptr [7FFCF60FCDF8]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L06
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L10
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jle       short M00_L02
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L16
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
       mov       eax,[r13+8]
       mov       [rsp+24],eax
       cmp       eax,r15d
       jbe       short M00_L06
M00_L04:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       je        near ptr M00_L11
M00_L05:
       mov       r15d,[r15+14]
       inc       r12d
       mov       eax,[rsp+24]
       cmp       eax,r12d
       jb        near ptr M00_L12
       cmp       eax,r15d
       ja        short M00_L04
M00_L06:
       xor       r15d,r15d
M00_L07:
       test      r15,r15
       jne       near ptr M00_L14
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L15
       mov       rbp,[rsi+48]
M00_L08:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L09:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF611DC38]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF611DC50]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5840DB8
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L11:
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5840DC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L13
       jmp       near ptr M00_L05
M00_L12:
       call      qword ptr [7FFCF5B17A08]
       int       3
M00_L13:
       add       r15,8
       jmp       near ptr M00_L07
M00_L14:
       mov       rbp,[r15]
       jmp       near ptr M00_L08
M00_L15:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L08
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 656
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,2782CC10008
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
       call      qword ptr [7FFCF611FC48]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L06
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L10
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jle       short M00_L02
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L16
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
       mov       eax,[r13+8]
       mov       [rsp+24],eax
       cmp       eax,r15d
       jbe       short M00_L06
M00_L04:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       je        near ptr M00_L11
M00_L05:
       mov       r15d,[r15+14]
       inc       r12d
       mov       eax,[rsp+24]
       cmp       eax,r12d
       jb        near ptr M00_L12
       cmp       eax,r15d
       ja        short M00_L04
M00_L06:
       xor       r15d,r15d
M00_L07:
       test      r15,r15
       jne       near ptr M00_L14
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L15
       mov       rbp,[rsi+48]
M00_L08:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L09:
       call      qword ptr [7FFCF5B1E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58F7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF611DA58]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF611DA70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5840DB8
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L11:
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5840DC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L13
       jmp       near ptr M00_L05
M00_L12:
       call      qword ptr [7FFCF5B17A08]
       int       3
M00_L13:
       add       r15,8
       jmp       near ptr M00_L07
M00_L14:
       mov       rbp,[r15]
       jmp       near ptr M00_L08
M00_L15:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L08
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 656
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1B65B470008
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
       call      qword ptr [7FFCF611FCA8]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L06
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L10
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jle       short M00_L02
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L16
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
       mov       eax,[r13+8]
       mov       [rsp+24],eax
       cmp       eax,r15d
       jbe       short M00_L06
M00_L04:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       je        near ptr M00_L11
M00_L05:
       mov       r15d,[r15+14]
       inc       r12d
       mov       eax,[rsp+24]
       cmp       eax,r12d
       jb        near ptr M00_L12
       cmp       eax,r15d
       ja        short M00_L04
M00_L06:
       xor       r15d,r15d
M00_L07:
       test      r15,r15
       jne       near ptr M00_L14
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L15
       mov       rbp,[rsi+48]
M00_L08:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L09:
       call      qword ptr [7FFCF5B2E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF611C810]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF611C828]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5850B28
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L11:
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5850B30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L13
       jmp       near ptr M00_L05
M00_L12:
       call      qword ptr [7FFCF5B27A08]
       int       3
M00_L13:
       add       r15,8
       jmp       near ptr M00_L07
M00_L14:
       mov       rbp,[r15]
       jmp       near ptr M00_L08
M00_L15:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L08
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 656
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,21557D00008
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
       call      qword ptr [7FFCF611CE40]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L08
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L05
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L09
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jle       short M00_L02
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L15
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
M00_L04:
       cmp       [r13+8],r15d
       ja        near ptr M00_L10
M00_L05:
       xor       r15d,r15d
M00_L06:
       test      r15,r15
       jne       near ptr M00_L13
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L14
       mov       rbp,[rsi+48]
M00_L07:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L08:
       call      qword ptr [7FFCF5B2E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF612DA58]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF612DA70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5850DB8
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L10:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       jne       short M00_L11
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5850DC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L12
M00_L11:
       mov       r15d,[r15+14]
       inc       r12d
       cmp       [r13+8],r12d
       jae       near ptr M00_L04
       call      qword ptr [7FFCF5B27A08]
       int       3
M00_L12:
       add       r15,8
       jmp       near ptr M00_L06
M00_L13:
       mov       rbp,[r15]
       jmp       near ptr M00_L07
M00_L14:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L07
M00_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 636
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1D6A24F0008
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
       call      qword ptr [7FFCF612FCA8]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L06
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L10
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jle       short M00_L02
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L16
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
       mov       eax,[r13+8]
       mov       [rsp+24],eax
       cmp       eax,r15d
       jbe       short M00_L06
M00_L04:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       je        near ptr M00_L11
M00_L05:
       mov       r15d,[r15+14]
       inc       r12d
       mov       eax,[rsp+24]
       cmp       eax,r12d
       jb        near ptr M00_L12
       cmp       eax,r15d
       ja        short M00_L04
M00_L06:
       xor       r15d,r15d
M00_L07:
       test      r15,r15
       jne       near ptr M00_L14
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L15
       mov       rbp,[rsi+48]
M00_L08:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L09:
       call      qword ptr [7FFCF5B0E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BC4F20
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF58E7858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF610DA40]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF610DA58]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5830DB8
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L11:
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5830DC0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L13
       jmp       near ptr M00_L05
M00_L12:
       call      qword ptr [7FFCF5B07A08]
       int       3
M00_L13:
       add       r15,8
       jmp       near ptr M00_L07
M00_L14:
       mov       rbp,[r15]
       jmp       near ptr M00_L08
M00_L15:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L08
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 656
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,223A1470008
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
       call      qword ptr [7FFCF610FC60]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L06
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L11
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jg        near ptr M00_L10
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L17
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
       mov       eax,[r13+8]
       mov       [rsp+24],eax
       cmp       eax,r15d
       jbe       short M00_L06
M00_L04:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       je        near ptr M00_L12
M00_L05:
       mov       r15d,[r15+14]
       inc       r12d
       mov       eax,[rsp+24]
       cmp       eax,r12d
       jb        near ptr M00_L13
       cmp       eax,r15d
       ja        short M00_L04
M00_L06:
       xor       r15d,r15d
M00_L07:
       test      r15,r15
       jne       near ptr M00_L15
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L16
       mov       rbp,[rsi+48]
M00_L08:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L09:
       call      qword ptr [7FFCF5B2E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF603ECD0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF603ECE8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
       jmp       near ptr M00_L02
M00_L11:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF5850F48
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L12:
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF5850F50
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L14
       jmp       near ptr M00_L05
M00_L13:
       call      qword ptr [7FFCF5B27A08]
       int       3
M00_L14:
       add       r15,8
       jmp       near ptr M00_L07
M00_L15:
       mov       rbp,[r15]
       jmp       near ptr M00_L08
M00_L16:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L08
M00_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 665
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1A8C25C0008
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
       call      qword ptr [7FFCF61E4468]
       int       3
; Total bytes of code 244
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.GetValueOrDefault()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+30],rax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       mov       rcx,[rbx+50]
       mov       rdi,[rcx+28]
       cmp       [rsi],sil
       test      rdi,rdi
       je        near ptr M00_L08
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L05
       mov       rbp,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp],rcx
       jne       near ptr M00_L10
       lea       rcx,[rdi+0C]
       mov       [rsp+30],rcx
       mov       ecx,15051505
       mov       edx,15051505
       mov       r11,[rsp+30]
       mov       eax,[rdi+8]
       cmp       eax,2
       jle       short M00_L01
M00_L00:
       add       eax,0FFFFFFFC
       mov       r8d,ecx
       rol       r8d,5
       add       ecx,r8d
       xor       ecx,[r11]
       mov       r8d,edx
       rol       r8d,5
       add       edx,r8d
       xor       edx,[r11+4]
       add       r11,8
       cmp       eax,2
       jg        short M00_L00
M00_L01:
       test      eax,eax
       jg        near ptr M00_L09
M00_L02:
       imul      r14d,edx,5D588B65
       add       r14d,ecx
       xor       ecx,ecx
       mov       [rsp+30],rcx
M00_L03:
       mov       rdx,[rsi+8]
       mov       ecx,r14d
       imul      rcx,[rsi+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L16
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r15d,[rdx]
       mov       r13,[rsi+10]
       xor       r12d,r12d
       dec       r15d
M00_L04:
       cmp       [r13+8],r15d
       ja        near ptr M00_L11
M00_L05:
       xor       r15d,r15d
M00_L06:
       test      r15,r15
       jne       near ptr M00_L14
       cmp       qword ptr [rsi+50],0
       jne       near ptr M00_L15
       mov       rbp,[rsi+48]
M00_L07:
       mov       [rsp+28],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L08:
       call      qword ptr [7FFCF5B2E298]
       mov       ecx,118D
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF6036850]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF6036868]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       eax,edx
       rol       eax,5
       add       eax,edx
       mov       edx,eax
       xor       edx,[r11]
       jmp       near ptr M00_L02
M00_L10:
       mov       rcx,rbp
       mov       rdx,rdi
       mov       r11,7FFCF58511B8
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L03
M00_L11:
       mov       edx,r15d
       lea       rdx,[rdx+rdx*2]
       lea       r15,[r13+rdx*8+10]
       cmp       [r15+10],r14d
       jne       short M00_L12
       mov       rdx,[r15]
       mov       rcx,rbp
       mov       r8,rdi
       mov       r11,7FFCF58511C0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L13
M00_L12:
       mov       r15d,[r15+14]
       inc       r12d
       cmp       [r13+8],r12d
       jae       near ptr M00_L04
       call      qword ptr [7FFCF5B27A08]
       int       3
M00_L13:
       add       r15,8
       jmp       near ptr M00_L06
M00_L14:
       mov       rbp,[r15]
       jmp       near ptr M00_L07
M00_L15:
       mov       rax,[rsi+50]
       mov       rdx,rdi
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbp,rax
       jmp       near ptr M00_L07
M00_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 645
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
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,1D439790008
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
       call      qword ptr [7FFCF6284798]
       int       3
; Total bytes of code 235
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,22D0EC00B28
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C5C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L24
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,0D547ABD7
       mov       r8d,0BF025A94
       cmp       r11d,8
       jb        near ptr M00_L15
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L16
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       je        short M00_L11
       nop
M00_L09:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L25
       jle       near ptr M00_L17
       mov       rdx,[rdx+10]
M00_L10:
       cmp       qword ptr [rdx+8],0
       jne       short M00_L09
M00_L11:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L12:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF6117618]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L26
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L18
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L13
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L13:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF61176D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L14:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L15:
       cmp       r11d,4
       jb        near ptr M00_L21
M00_L16:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
M00_L17:
       mov       rdx,[rdx+8]
       jmp       near ptr M00_L10
M00_L18:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L13
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L13
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       near ptr M00_L14
M00_L20:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L21:
       mov       r10d,80
       test      r11b,1
       je        short M00_L22
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L22:
       test      r11b,2
       je        short M00_L23
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L23:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5840C68
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L25:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L12
M00_L26:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61E4B88]
       jmp       near ptr M00_L14
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L14
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L13
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L14
M00_L30:
       mov       r11,7FFCF5840C58
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E4CD8]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E4CF0]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF61649E0
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117840]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,22D0EC00BF0
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5840C70
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5840C70
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1873
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L02
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L01
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L03
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L02:
       call      qword ptr [7FFCF5B1C138]
       int       3
M01_L03:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
       jmp       short M01_L01
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 158
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE3F0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE1D0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60B2A00]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF61E47C8]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E4810]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE338
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61E47E0]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E47F8]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E4810]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60B2A10]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF61E47C8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E4828]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E4810]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E4840]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE338
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqa   xmmword ptr [rsp+80],xmm4
       mov       [rsp+90],rax
       mov       [rsp+98],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+108]
       mov       r14,[rsp+110]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L11
       mov       r13,rbx
       cmp       edi,[r13+18]
       jle       near ptr M03_L03
       movzx     ecx,byte ptr [rsp+100]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       je        short M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L12
       test      rdi,rdi
       je        short M03_L01
       lea       rcx,[rbx+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L23
       cmp       ecx,0FF
       ja        near ptr M03_L23
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L02:
       cmp       byte ptr [r14],0
       je        near ptr M03_L21
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L22
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L06
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L22
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L09
       mov       rdx,r13
       call      qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L10
M03_L03:
       cmp       edi,[r13+18]
       jge       near ptr M03_L16
       movzx     ecx,byte ptr [rsp+100]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L14
       test      rsi,rsi
       je        short M03_L04
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L04:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L23
       cmp       ecx,0FF
       ja        near ptr M03_L23
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L05:
       jmp       near ptr M03_L02
M03_L06:
       cmp       edx,0FFFFFFFE
       jle       short M03_L07
       mov       rax,r13
       jmp       short M03_L10
M03_L07:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L22
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L08
       mov       rdx,r13
       call      qword ptr [7FFCF6117780]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L10
M03_L08:
       mov       rdx,r13
       call      qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L10
M03_L09:
       mov       rdx,r13
       call      qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L10:
       nop
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L11:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L23
       cmp       eax,0FF
       ja        near ptr M03_L23
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L12:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+80],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+90],rcx
       mov       r15,[rbx+8]
       test      rdi,rdi
       jne       short M03_L13
       mov       rdi,[rbx+10]
M03_L13:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       r8,[rsp+90]
       mov       [rsp+60],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+50]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,r15
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L02
M03_L14:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+78],rcx
       test      rsi,rsi
       jne       short M03_L15
       mov       rsi,[rbx+8]
M03_L15:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       r8,[rsp+78]
       mov       [rsp+60],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+50]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L05
M03_L16:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L17
       jmp       short M03_L18
M03_L17:
       mov       rdx,7FFCF61BDC30
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L18:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+60],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+48],rdx
       lea       rdx,[rsp+50]
       lea       r8,[rsp+38]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L19
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       cmp       byte ptr [rsp+100],0
       je        short M03_L20
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L02
M03_L20:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4798]
       mov       rsi,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,rsi
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L21:
       mov       rax,r13
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       ecx,869
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M03_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1266
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M05_L03
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L01
       cmp       eax,0FFFFFFFE
       jle       short M05_L00
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF6117708]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jg        short M05_L04
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF6117708]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jge       short M05_L02
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L03:
       mov       ecx,869
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M05_L04:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117780]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
; Total bytes of code 201
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0E8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117828]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117828]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF6200708
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61E4A80]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,288E4000B28
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C5C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,0AD1076C0
       mov       r8d,0AD1412FB
       cmp       r11d,8
       jb        near ptr M00_L13
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L14
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L17
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF6117618]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L18
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L11
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L11:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF61176D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L12:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L13:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L14:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax]
M00_L15:
       mov       rdx,[rdx+10]
M00_L16:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L17:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jg        short M00_L15
       mov       rdx,[rdx+8]
       jmp       short M00_L16
M00_L18:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L11
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L11
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61E4B88]
       jmp       near ptr M00_L12
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5840C68
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5840C70
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5840C80
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L12
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L11
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L30:
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E4CD8]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E4CF0]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF61649E0
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117840]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,288E4000BF0
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1880
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B1C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE540
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE320
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60B2A40]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF61E47C8]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E4810]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE488
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61E47E0]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E47F8]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E4810]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60B2A50]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF61E47C8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E4828]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E4810]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E4840]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE488
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E4798]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqa   xmmword ptr [rsp+0C0],xmm4
       mov       [rsp+0D0],rcx
       mov       rbx,rcx
       mov       ebp,edx
       mov       rsi,r8
       mov       r14,r9
       mov       r13,[rsp+148]
       mov       r15,[rsp+150]
       mov       byte ptr [r13],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L18
       mov       r12,rbx
       cmp       ebp,[r12+18]
       jle       near ptr M03_L10
       mov       rdi,[r12+10]
       mov       rdx,rdi
       mov       [rsp+38],rdx
       cmp       [rdx],dl
       mov       byte ptr [r13],0
       cmp       qword ptr [rdx+8],0
       je        near ptr M03_L09
       mov       rdi,rdx
       cmp       ebp,[rdi+18]
       jle       near ptr M03_L06
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r13
       mov       [rsp+30],r15
       mov       rcx,[rdi+10]
       mov       edx,ebp
       mov       r8,rsi
       mov       r9,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]
       mov       rbp,rax
       cmp       byte ptr [r15],0
       je        short M03_L02
       mov       r14,[rsp+38]
       cmp       byte ptr [r14+1C],0
       jne       near ptr M03_L19
       test      rbp,rbp
       je        short M03_L01
       lea       rcx,[r14+10]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[r14+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r14+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L40
       cmp       ecx,0FF
       ja        near ptr M03_L40
       mov       [r14+1D],cl
       mov       rdi,r14
M03_L02:
       cmp       byte ptr [r15],0
       je        near ptr M03_L28
       mov       r14,[rsp+38]
       mov       rcx,[r14]
       mov       rdx,rdi
       call      qword ptr [7FFCF61176D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       r14,rax
M03_L03:
       cmp       byte ptr [r15],0
       je        short M03_L05
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L29
       test      r14,r14
       je        short M03_L04
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M03_L04:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L40
       cmp       ecx,0FF
       ja        near ptr M03_L40
       mov       [rbx+1D],cl
       mov       r12,rbx
M03_L05:
       cmp       byte ptr [r15],0
       je        near ptr M03_L38
       mov       rcx,[rbx]
       test      r12,r12
       je        near ptr M03_L39
       mov       rdx,[r12+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r12+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L13
       mov       rdx,[r12+10]
       test      rdx,rdx
       je        near ptr M03_L39
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L16
       mov       rdx,r12
       call      qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L17
M03_L06:
       cmp       ebp,[rdi+18]
       jge       near ptr M03_L23
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r13
       mov       [rsp+30],r15
       mov       rcx,[rdi+8]
       mov       edx,ebp
       mov       r8,rsi
       mov       r9,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]
       mov       rsi,rax
       cmp       byte ptr [r15],0
       je        near ptr M03_L02
       mov       r14,[rsp+38]
       cmp       byte ptr [r14+1C],0
       jne       near ptr M03_L21
       test      rsi,rsi
       je        short M03_L07
       lea       rcx,[r14+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L07:
       mov       rcx,[r14+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r14+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L40
       cmp       ecx,0FF
       ja        near ptr M03_L40
       mov       [r14+1D],cl
       mov       rdi,r14
M03_L08:
       jmp       near ptr M03_L02
M03_L09:
       mov       byte ptr [r15],1
       mov       rcx,[rdx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       [r14+18],ebp
       lea       rdi,[r14+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[r14+8]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+1C],0
       mov       rbp,[rsp+38]
       movzx     ecx,byte ptr [rbp+1D]
       add       ecx,1
       jo        near ptr M03_L40
       cmp       ecx,0FF
       ja        near ptr M03_L40
       mov       [r14+1D],cl
       jmp       near ptr M03_L03
M03_L10:
       cmp       ebp,[r12+18]
       jge       near ptr M03_L33
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r13
       mov       [rsp+30],r15
       mov       rcx,[r12+8]
       mov       edx,ebp
       mov       r8,rsi
       mov       r9,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117690]
       mov       rsi,rax
       cmp       byte ptr [r15],0
       je        near ptr M03_L05
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L31
       test      rsi,rsi
       je        short M03_L11
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L11:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L40
       cmp       ecx,0FF
       ja        near ptr M03_L40
       mov       [rbx+1D],cl
       mov       r12,rbx
M03_L12:
       jmp       near ptr M03_L05
M03_L13:
       cmp       edx,0FFFFFFFE
       jle       short M03_L14
       mov       rax,r12
       jmp       short M03_L17
M03_L14:
       mov       rdx,[r12+8]
       test      rdx,rdx
       je        near ptr M03_L39
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L15
       mov       rdx,r12
       call      qword ptr [7FFCF6117780]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L17
M03_L15:
       mov       rdx,r12
       call      qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L17
M03_L16:
       mov       rdx,r12
       call      qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L17:
       nop
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L18:
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       [r14+18],ebp
       lea       rdi,[r14+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[r14+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L40
       cmp       eax,0FF
       ja        near ptr M03_L40
       mov       [r14+1D],al
       mov       rax,r14
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       mov       edi,[r14+18]
       vmovdqu   xmm0,xmmword ptr [r14+20]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       mov       rcx,[r14+30]
       mov       [rsp+0C8],rcx
       mov       r13,[r14+8]
       test      rbp,rbp
       jne       short M03_L20
       mov       rbp,[r14+10]
M03_L20:
       mov       rcx,[r14]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0B8]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0C8]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,edi
       mov       rcx,rsi
       mov       r9,r13
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,rsi
       mov       r14,[rsp+38]
       jmp       near ptr M03_L02
M03_L21:
       mov       edi,[r14+18]
       vmovdqu   xmm0,xmmword ptr [r14+20]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rcx,[r14+30]
       mov       [rsp+0B0],rcx
       test      rsi,rsi
       jne       short M03_L22
       mov       rsi,[r14+8]
M03_L22:
       mov       r13,[r14+10]
       mov       rcx,[r14]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0A0]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0B0]
       mov       [rsp+68],r8
       mov       [rsp+20],r13
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,edi
       mov       rcx,rbp
       mov       r9,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,rbp
       jmp       near ptr M03_L08
M03_L23:
       mov       rdx,[rsp+38]
       mov       rcx,[rdx]
       mov       rax,[rcx+30]
       mov       rax,[rax]
       mov       r11,[rax+60]
       test      r11,r11
       je        short M03_L24
       jmp       short M03_L25
M03_L24:
       mov       rdx,7FFCF61BDCD0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L25:
       mov       rdi,[rsp+38]
       vmovdqu   xmm0,xmmword ptr [rdi+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[rdi+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,r14
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L26
       mov       byte ptr [r15],0
       mov       r14,rdi
       jmp       near ptr M03_L03
M03_L26:
       cmp       byte ptr [rsp+140],0
       je        short M03_L27
       mov       byte ptr [r15],1
       mov       byte ptr [r13],1
       mov       rcx,[rdi]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rdi+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rdi+8]
       mov       rcx,r13
       mov       edx,ebp
       mov       r8,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,r13
       jmp       near ptr M03_L02
M03_L27:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7FFCF61E4798]
       mov       r14,rax
       mov       [r15+8],ebp
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,r15
       mov       rcx,r14
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rbp
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M03_L28:
       mov       r14,rdi
       jmp       near ptr M03_L03
M03_L29:
       mov       r12d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+88],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+98],rcx
       mov       rsi,[rbx+8]
       test      r14,r14
       jne       short M03_L30
       mov       r14,[rbx+10]
M03_L30:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+88]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+98]
       mov       [rsp+68],r8
       mov       [rsp+20],r14
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r12d
       mov       rcx,rdi
       mov       r9,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r12,rdi
       jmp       near ptr M03_L05
M03_L31:
       mov       r12d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+70],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+80],rcx
       test      rsi,rsi
       jne       short M03_L32
       mov       rsi,[rbx+8]
M03_L32:
       mov       r14,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       vmovdqu   xmm0,xmmword ptr [rsp+70]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+80]
       mov       [rsp+68],r8
       mov       [rsp+20],r14
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r12d
       mov       rcx,r13
       mov       r9,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r12,r13
       jmp       near ptr M03_L12
M03_L33:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L34
       jmp       short M03_L35
M03_L34:
       mov       rdx,7FFCF61BDCD0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L35:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,r14
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L36
       mov       byte ptr [r15],0
       mov       rax,rbx
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L36:
       cmp       byte ptr [rsp+140],0
       je        short M03_L37
       mov       byte ptr [r15],1
       mov       byte ptr [r13],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r12
       mov       edx,ebp
       mov       r8,rsi
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L05
M03_L37:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7FFCF61E4798]
       mov       rsi,rax
       mov       [r15+8],ebp
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,r15
       mov       rcx,rsi
       call      qword ptr [7FFCF61E47B0]
       mov       rdx,rax
       mov       rcx,rbp
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M03_L38:
       mov       rax,r12
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L39:
       mov       ecx,869
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M03_L40:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2254
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M05_L04
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L02
       cmp       eax,0FFFFFFFE
       jle       short M05_L00
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF6117708]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jg        short M05_L01
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117780]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF6117708]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jl        short M05_L03
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L03:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L04:
       mov       ecx,869
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
; Total bytes of code 201
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0E8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117828]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117828]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF62007E8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6145638
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4780]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61E4A80]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,1E4A2000B28
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C5C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,0BBE741FC
       mov       r8d,80CB2F9A
       cmp       r11d,8
       jb        near ptr M00_L13
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L14
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L17
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF6117600]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L18
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L11
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L11:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L12:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L13:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L14:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax]
M00_L15:
       mov       rdx,[rdx+10]
M00_L16:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L17:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jg        short M00_L15
       mov       rdx,[rdx+8]
       jmp       short M00_L16
M00_L18:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L11
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L11
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61E4B70]
       jmp       near ptr M00_L12
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5840C68
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5840C70
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5840C80
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L12
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L11
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L30:
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E4C60]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E4C78]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF61649E0
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117828]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1E4A2000BF0
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1880
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B1C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE0C8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF61BDEA8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60B28F0]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF61E47B0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE010
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E4798]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61E47C8]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E47E0]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60B2900]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF61E47B0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E4810]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E4828]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF61BE010
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E4798]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqa   xmmword ptr [rsp+80],xmm4
       mov       [rsp+90],rax
       mov       [rsp+98],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+108]
       mov       r14,[rsp+110]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L11
       mov       r13,rbx
       cmp       edi,[r13+18]
       jle       near ptr M03_L03
       movzx     ecx,byte ptr [rsp+100]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       je        short M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L12
       test      rdi,rdi
       je        short M03_L01
       lea       rcx,[rbx+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L23
       cmp       ecx,0FF
       ja        near ptr M03_L23
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L02:
       cmp       byte ptr [r14],0
       je        near ptr M03_L21
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L22
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L06
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L22
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L09
       mov       rdx,r13
       call      qword ptr [7FFCF6117720]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L10
M03_L03:
       cmp       edi,[r13+18]
       jge       near ptr M03_L16
       movzx     ecx,byte ptr [rsp+100]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L14
       test      rsi,rsi
       je        short M03_L04
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L04:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L23
       cmp       ecx,0FF
       ja        near ptr M03_L23
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L05:
       jmp       near ptr M03_L02
M03_L06:
       cmp       edx,0FFFFFFFE
       jle       short M03_L07
       mov       rax,r13
       jmp       short M03_L10
M03_L07:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L22
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L08
       mov       rdx,r13
       call      qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L10
M03_L08:
       mov       rdx,r13
       call      qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L10
M03_L09:
       mov       rdx,r13
       call      qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L10:
       nop
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L11:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L23
       cmp       eax,0FF
       ja        near ptr M03_L23
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L12:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+80],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+90],rcx
       mov       r15,[rbx+8]
       test      rdi,rdi
       jne       short M03_L13
       mov       rdi,[rbx+10]
M03_L13:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       r8,[rsp+90]
       mov       [rsp+60],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+50]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,r15
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L02
M03_L14:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+78],rcx
       test      rsi,rsi
       jne       short M03_L15
       mov       rsi,[rbx+8]
M03_L15:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       r8,[rsp+78]
       mov       [rsp+60],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+50]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L05
M03_L16:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L17
       jmp       short M03_L18
M03_L17:
       mov       rdx,7FFCF61BD858
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L18:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+60],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+48],rdx
       lea       rdx,[rsp+50]
       lea       r8,[rsp+38]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L19
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       cmp       byte ptr [rsp+100],0
       je        short M03_L20
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L02
M03_L20:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E4780]
       mov       rsi,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,rsi
       call      qword ptr [7FFCF61E4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L21:
       mov       rax,r13
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       ecx,869
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M03_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1266
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        short M05_L02
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L00
       cmp       eax,0FFFFFFFE
       jle       short M05_L03
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF61176F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jl        short M05_L01
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117720]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       ecx,869
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M05_L03:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF61176F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jg        short M05_L04
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L04:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
; Total bytes of code 197
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0E8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117810]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117810]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF6200578
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6145628
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E4768]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61E4A68]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,1FF64000B28
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C4C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,0F2E39EEF
       mov       r8d,53D31D8E
       cmp       r11d,8
       jb        near ptr M00_L11
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L12
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L15
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF6107480]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L16
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61074F8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L17
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF6107528]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L17
M00_L11:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L12:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax]
M00_L13:
       mov       rdx,[rdx+10]
M00_L14:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L15:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jg        short M00_L13
       mov       rdx,[rdx+8]
       jmp       short M00_L14
M00_L16:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61074F8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L17
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF6107528]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L17:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF6107540]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L18:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF6107510]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       short M00_L18
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61D4B40]
       jmp       short M00_L18
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5830C68
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5830C70
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5830C80
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L18
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF6107510]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L17
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L18
M00_L30:
       mov       r11,7FFCF5830C60
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61D4C18]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61D4C30]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF6153288
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61076A8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1FF64000BF0
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5830C78
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5830C78
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1870
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B0C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF61AE6D0
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF61AE4B0
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60A0A70]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF61D4768]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61D47B0]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF61AE618
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4738]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4750]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C463D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61D4738]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4750]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C463D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61D4780]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61D4798]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61D47B0]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60A0A80]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF61D4768]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61D47C8]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61D47B0]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61D47E0]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF61AE618
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4738]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4750]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C463D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61D4738]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4750]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C463D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqa   xmmword ptr [rsp+80],xmm4
       mov       [rsp+90],rax
       mov       [rsp+98],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+108]
       mov       r14,[rsp+110]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L11
       mov       r13,rbx
       cmp       edi,[r13+18]
       jle       near ptr M03_L03
       movzx     ecx,byte ptr [rsp+100]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61074F8]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       je        short M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L12
       test      rdi,rdi
       je        short M03_L01
       lea       rcx,[rbx+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L23
       cmp       ecx,0FF
       ja        near ptr M03_L23
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L02:
       cmp       byte ptr [r14],0
       je        near ptr M03_L21
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L22
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L06
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L22
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L09
       mov       rdx,r13
       call      qword ptr [7FFCF61075B8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L10
M03_L03:
       cmp       edi,[r13+18]
       jge       near ptr M03_L16
       movzx     ecx,byte ptr [rsp+100]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61074F8]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L14
       test      rsi,rsi
       je        short M03_L04
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L04:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L23
       cmp       ecx,0FF
       ja        near ptr M03_L23
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L05:
       jmp       near ptr M03_L02
M03_L06:
       cmp       edx,0FFFFFFFE
       jle       short M03_L07
       mov       rax,r13
       jmp       short M03_L10
M03_L07:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L22
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L08
       mov       rdx,r13
       call      qword ptr [7FFCF61075A0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L10
M03_L08:
       mov       rdx,r13
       call      qword ptr [7FFCF61075D0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L10
M03_L09:
       mov       rdx,r13
       call      qword ptr [7FFCF61075E8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L10:
       nop
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L11:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L23
       cmp       eax,0FF
       ja        near ptr M03_L23
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L12:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+80],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+90],rcx
       mov       r15,[rbx+8]
       test      rdi,rdi
       jne       short M03_L13
       mov       rdi,[rbx+10]
M03_L13:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       r8,[rsp+90]
       mov       [rsp+60],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+50]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,r15
       call      qword ptr [7FFCF6107510]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L02
M03_L14:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+78],rcx
       test      rsi,rsi
       jne       short M03_L15
       mov       rsi,[rbx+8]
M03_L15:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       r8,[rsp+78]
       mov       [rsp+60],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+50]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF6107510]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L05
M03_L16:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L17
       jmp       short M03_L18
M03_L17:
       mov       rdx,7FFCF61ADEC0
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L18:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+60],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+48],rdx
       lea       rdx,[rsp+50]
       lea       r8,[rsp+38]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L19
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       cmp       byte ptr [rsp+100],0
       je        short M03_L20
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF6107510]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L02
M03_L20:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4738]
       mov       rsi,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,rsi
       call      qword ptr [7FFCF61D4750]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C463D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L21:
       mov       rax,r13
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       ecx,869
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M03_L23:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1266
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF6107510]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        short M05_L02
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L00
       cmp       eax,0FFFFFFFE
       jle       short M05_L03
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF6107570]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jl        short M05_L01
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF61075B8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF61075E8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       ecx,869
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M05_L03:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF6107570]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jg        short M05_L04
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF61075D0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L04:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF61075A0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
; Total bytes of code 197
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0C8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107690]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107690]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107648]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107648]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF61AFC30
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6134180
       call      qword ptr [7FFCF5B07798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4720]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61D4960]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,1D9EC002B20
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C5C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,0AC8E66D8
       mov       r8d,0C374B9EE
       cmp       r11d,8
       jb        near ptr M00_L13
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L14
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L17
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF6117600]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L18
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L11
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L11:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L12:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L13:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L14:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax]
M00_L15:
       mov       rdx,[rdx+8]
M00_L16:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L17:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jle       short M00_L15
       mov       rdx,[rdx+10]
       jmp       short M00_L16
M00_L18:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L11
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF61176A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L11
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61D4BA0]
       jmp       near ptr M00_L12
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5840C68
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5840C70
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5840C80
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L12
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L11
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L30:
       mov       r11,7FFCF5840C60
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61D4D20]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61D4D38]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF6163F40
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117828]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1D9EC002BE8
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5840C78
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1880
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B1C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF61BDBA8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF61BD988
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60B2D90]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF61D47B0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61D47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF61BDAF0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4798]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61D4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61D47C8]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61D47E0]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61D47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60B2DA0]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF61D47B0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61D4810]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61D47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61D4828]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF61BDAF0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4798]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61D4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61D4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqa   xmmword ptr [rsp+0C0],xmm4
       mov       [rsp+0D0],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+148]
       mov       r14,[rsp+150]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L19
       mov       r13,rbx
       cmp       edi,[r13+18]
       jle       near ptr M03_L11
       mov       r12,[r13+10]
       cmp       [r12],r12b
       mov       byte ptr [r15],0
       cmp       qword ptr [r12+8],0
       je        near ptr M03_L10
       mov       rdx,r12
       cmp       edi,[rdx+18]
       jle       near ptr M03_L07
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L22
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L20
       test      rdi,rdi
       je        short M03_L01
       lea       rcx,[r12+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [r12+1D],cl
       mov       rbp,r12
M03_L02:
       mov       rdi,rbp
M03_L03:
       cmp       byte ptr [r14],0
       je        near ptr M03_L30
       mov       rcx,[r12]
       mov       rdx,rdi
       call      qword ptr [7FFCF61176C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       r12,rax
M03_L04:
       cmp       byte ptr [r14],0
       je        short M03_L06
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L31
       test      r12,r12
       je        short M03_L05
       lea       rcx,[rbx+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L05:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L06:
       cmp       byte ptr [r14],0
       je        near ptr M03_L40
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L41
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L14
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L41
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L17
       mov       rdx,r13
       call      qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L18
M03_L07:
       cmp       edi,[rdx+18]
       jge       near ptr M03_L25
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       mov       rdi,[rsp+38]
       je        near ptr M03_L03
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L23
       test      rsi,rsi
       je        short M03_L08
       lea       rcx,[r12+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L08:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [r12+1D],cl
       mov       rdi,r12
M03_L09:
       jmp       near ptr M03_L03
M03_L10:
       mov       byte ptr [r14],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rsp+20],r12
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,edi
       mov       r8,rsi
       mov       r9,r12
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r12,rbp
       jmp       near ptr M03_L04
M03_L11:
       cmp       edi,[r13+18]
       jge       near ptr M03_L35
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117678]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L06
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L33
       test      rsi,rsi
       je        short M03_L12
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L12:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L13:
       jmp       near ptr M03_L06
M03_L14:
       cmp       edx,0FFFFFFFE
       jle       short M03_L15
       mov       rax,r13
       jmp       short M03_L18
M03_L15:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L41
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L16
       mov       rdx,r13
       call      qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L18
M03_L16:
       mov       rdx,r13
       call      qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L18
M03_L17:
       mov       rdx,r13
       call      qword ptr [7FFCF6117720]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L18:
       nop
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L42
       cmp       eax,0FF
       ja        near ptr M03_L42
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L20:
       mov       ebp,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0C8],rcx
       mov       r15,[r12+8]
       test      rdi,rdi
       jne       short M03_L21
       mov       rdi,[r12+10]
M03_L21:
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0B8]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0C8]
       mov       [rsp+68],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,ebp
       mov       rcx,rsi
       mov       r9,r15
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,rsi
       mov       rbp,rdx
       jmp       near ptr M03_L02
M03_L22:
       mov       rdi,[rsp+38]
       jmp       near ptr M03_L03
M03_L23:
       mov       edi,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0B0],rcx
       test      rsi,rsi
       jne       short M03_L24
       mov       rsi,[r12+8]
M03_L24:
       mov       rbp,[r12+10]
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0A0]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0B0]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,edi
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,r15
       mov       rdi,rdx
       jmp       near ptr M03_L09
M03_L25:
       mov       rcx,[r12]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L26
       jmp       short M03_L27
M03_L26:
       mov       rdx,7FFCF61BD3E8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L27:
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[r12+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L28
       mov       byte ptr [r14],0
       jmp       near ptr M03_L04
M03_L28:
       cmp       byte ptr [rsp+140],0
       je        short M03_L29
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       r9,[r12+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r12+8]
       mov       rcx,r15
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,r15
       jmp       near ptr M03_L03
M03_L29:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4780]
       mov       r12,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,r12
       call      qword ptr [7FFCF61D4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L30:
       mov       r12,rdi
       jmp       near ptr M03_L04
M03_L31:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+88],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+98],rcx
       mov       rdi,[rbx+8]
       test      r12,r12
       jne       short M03_L32
       mov       r12,[rbx+10]
M03_L32:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+88]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+98]
       mov       [rsp+68],r8
       mov       [rsp+20],r12
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,rdi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L06
M03_L33:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+70],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+80],rcx
       test      rsi,rsi
       jne       short M03_L34
       mov       rsi,[rbx+8]
M03_L34:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+70]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+80]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L13
M03_L35:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L36
       jmp       short M03_L37
M03_L36:
       mov       rdx,7FFCF61BD3E8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L37:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L38
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L38:
       cmp       byte ptr [rsp+140],0
       je        short M03_L39
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L06
M03_L39:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61D4780]
       mov       rsi,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,rsi
       call      qword ptr [7FFCF61D4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L40:
       mov       rax,r13
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L41:
       mov       ecx,869
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
M03_L42:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2211
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF6117690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M05_L04
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L02
       cmp       eax,0FFFFFFFE
       jle       short M05_L00
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF61176F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jle       short M05_L01
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF61176F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jge       short M05_L03
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117720]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L03:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6117750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L04:
       mov       ecx,869
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
; Total bytes of code 201
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0E8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117810]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6117810]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61177C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF61BFFC0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6144FA0
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61D4768]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61D4A98]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,201FA800B28
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C6C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,43398E22
       mov       r8d,0EC657E28
       cmp       r11d,8
       jb        near ptr M00_L13
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L14
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L17
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF6127618]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L18
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L11
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF61276C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L11:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF61276D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L12:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L13:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L14:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax]
M00_L15:
       mov       rdx,[rdx+10]
M00_L16:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L17:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jg        short M00_L15
       mov       rdx,[rdx+8]
       jmp       short M00_L16
M00_L18:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127690]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L11
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF61276C0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L11
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61F4BA0]
       jmp       near ptr M00_L12
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5850C60
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5850C68
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5850C78
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L12
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L11
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L30:
       mov       r11,7FFCF5850C58
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61F4CA8]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61F4CC0]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF61749E0
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127840]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,201FA800BF0
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5850C70
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5850C70
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1880
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B2C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF61CDBB8
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF61CD998
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60C2B70]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF61F47B0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61F47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF61CDB00
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61F4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61F4798]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C663D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61F4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61F4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C663D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61F47C8]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61F47E0]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61F47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60C2B80]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF61F47B0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61F4810]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61F47F8]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61F4828]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF61CDB00
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61F4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61F4798]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C663D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61F4780]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61F4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C663D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqa   xmmword ptr [rsp+0C0],xmm4
       mov       [rsp+0D0],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+148]
       mov       r14,[rsp+150]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L19
       mov       r13,rbx
       cmp       edi,[r13+18]
       jle       near ptr M03_L11
       mov       r12,[r13+10]
       cmp       [r12],r12b
       mov       byte ptr [r15],0
       cmp       qword ptr [r12+8],0
       je        near ptr M03_L10
       mov       rdx,r12
       cmp       edi,[rdx+18]
       jle       near ptr M03_L07
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127690]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L22
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L20
       test      rdi,rdi
       je        short M03_L01
       lea       rcx,[r12+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [r12+1D],cl
       mov       rbp,r12
M03_L02:
       mov       rdi,rbp
M03_L03:
       cmp       byte ptr [r14],0
       je        near ptr M03_L30
       mov       rcx,[r12]
       mov       rdx,rdi
       call      qword ptr [7FFCF61276D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       r12,rax
M03_L04:
       cmp       byte ptr [r14],0
       je        short M03_L06
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L31
       test      r12,r12
       je        short M03_L05
       lea       rcx,[rbx+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L05:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L06:
       cmp       byte ptr [r14],0
       je        near ptr M03_L40
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L41
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L14
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L41
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L17
       mov       rdx,r13
       call      qword ptr [7FFCF6127768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L18
M03_L07:
       cmp       edi,[rdx+18]
       jge       near ptr M03_L25
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127690]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       mov       rdi,[rsp+38]
       je        near ptr M03_L03
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L23
       test      rsi,rsi
       je        short M03_L08
       lea       rcx,[r12+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L08:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [r12+1D],cl
       mov       rdi,r12
M03_L09:
       jmp       near ptr M03_L03
M03_L10:
       mov       byte ptr [r14],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rsp+20],r12
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,edi
       mov       r8,rsi
       mov       r9,r12
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r12,rbp
       jmp       near ptr M03_L04
M03_L11:
       cmp       edi,[r13+18]
       jge       near ptr M03_L35
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127690]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L06
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L33
       test      rsi,rsi
       je        short M03_L12
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L12:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L13:
       jmp       near ptr M03_L06
M03_L14:
       cmp       edx,0FFFFFFFE
       jle       short M03_L15
       mov       rax,r13
       jmp       short M03_L18
M03_L15:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L41
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L16
       mov       rdx,r13
       call      qword ptr [7FFCF6127780]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L18
M03_L16:
       mov       rdx,r13
       call      qword ptr [7FFCF6127750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L18
M03_L17:
       mov       rdx,r13
       call      qword ptr [7FFCF6127738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L18:
       nop
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L42
       cmp       eax,0FF
       ja        near ptr M03_L42
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L20:
       mov       ebp,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0C8],rcx
       mov       r15,[r12+8]
       test      rdi,rdi
       jne       short M03_L21
       mov       rdi,[r12+10]
M03_L21:
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0B8]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0C8]
       mov       [rsp+68],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,ebp
       mov       rcx,rsi
       mov       r9,r15
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,rsi
       mov       rbp,rdx
       jmp       near ptr M03_L02
M03_L22:
       mov       rdi,[rsp+38]
       jmp       near ptr M03_L03
M03_L23:
       mov       edi,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0B0],rcx
       test      rsi,rsi
       jne       short M03_L24
       mov       rsi,[r12+8]
M03_L24:
       mov       rbp,[r12+10]
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0A0]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0B0]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,edi
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,r15
       mov       rdi,rdx
       jmp       near ptr M03_L09
M03_L25:
       mov       rcx,[r12]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L26
       jmp       short M03_L27
M03_L26:
       mov       rdx,7FFCF61CD348
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L27:
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[r12+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L28
       mov       byte ptr [r14],0
       jmp       near ptr M03_L04
M03_L28:
       cmp       byte ptr [rsp+140],0
       je        short M03_L29
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       r9,[r12+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r12+8]
       mov       rcx,r15
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,r15
       jmp       near ptr M03_L03
M03_L29:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61F4780]
       mov       r12,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,r12
       call      qword ptr [7FFCF61F4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C663D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L30:
       mov       r12,rdi
       jmp       near ptr M03_L04
M03_L31:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+88],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+98],rcx
       mov       rdi,[rbx+8]
       test      r12,r12
       jne       short M03_L32
       mov       r12,[rbx+10]
M03_L32:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+88]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+98]
       mov       [rsp+68],r8
       mov       [rsp+20],r12
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,rdi
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L06
M03_L33:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+70],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+80],rcx
       test      rsi,rsi
       jne       short M03_L34
       mov       rsi,[rbx+8]
M03_L34:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+70]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+80]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L13
M03_L35:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L36
       jmp       short M03_L37
M03_L36:
       mov       rdx,7FFCF61CD348
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L37:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L38
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L38:
       cmp       byte ptr [rsp+140],0
       je        short M03_L39
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L06
M03_L39:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61F4780]
       mov       rsi,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,rsi
       call      qword ptr [7FFCF61F4798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C663D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L40:
       mov       rax,r13
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L41:
       mov       ecx,869
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M03_L42:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2211
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF61276A8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        short M05_L03
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L01
       cmp       eax,0FFFFFFFE
       jle       short M05_L00
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF6127708]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jg        short M05_L05
       jmp       short M05_L04
M05_L01:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF6127708]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jl        short M05_L02
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6127768]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6127738]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L03:
       mov       ecx,869
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M05_L04:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6127750]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L05:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF6127780]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
; Total bytes of code 199
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0E8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127828]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127828]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61277E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61277E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF6210050
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6155638
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF61F4768]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61F4A98]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF5905C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,146EE000B80
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C5C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,0BC2FB2D1
       mov       r8d,9AD83DCA
       cmp       r11d,8
       jb        near ptr M00_L13
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L14
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L17
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF613E160]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jle       near ptr M00_L18
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E1D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L11
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF613E208]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L11:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF613E220]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M00_L12:
       mov       r15,rax
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L13:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L14:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax]
M00_L15:
       mov       rdx,[rdx+8]
M00_L16:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L17:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jle       short M00_L15
       mov       rdx,[rdx+10]
       jmp       short M00_L16
M00_L18:
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E1D8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L11
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF613E208]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L11
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF61E5968]
       jmp       near ptr M00_L12
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5840E58
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5840E60
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5840E70
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       eax,eax
       mov       [rbp-0F0],eax
       mov       rax,r15
       jmp       near ptr M00_L12
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L11
M00_L29:
       mov       rax,rdi
       jmp       near ptr M00_L12
M00_L30:
       mov       r11,7FFCF5840E50
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E5AD0]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF61E5AE8]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF61A7700
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E388]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,146EE000C58
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5840E68
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5840E68
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1880
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B1C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF6217920
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF6217700
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF60DE7D0]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF613FBB8]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E55C0]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF6217868
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E5560]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E5578]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E5560]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E5578]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF61E5590]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E55A8]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E55C0]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF60DE7E0]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF613FBB8]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E55D8]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF61E55C0]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61E55F0]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF6217868
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E5560]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E5578]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF61E5560]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF61E5578]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqa   xmmword ptr [rsp+0C0],xmm4
       mov       [rsp+0D0],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+148]
       mov       r14,[rsp+150]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L18
       mov       r13,rbx
       cmp       edi,[r13+18]
       jle       near ptr M03_L10
       mov       r12,[r13+10]
       cmp       [r12],r12b
       mov       byte ptr [r15],0
       cmp       qword ptr [r12+8],0
       je        near ptr M03_L09
       mov       rdx,r12
       cmp       edi,[rdx+18]
       jle       near ptr M03_L03
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E1D8]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L21
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L19
       test      rdi,rdi
       je        short M03_L01
       lea       rcx,[r12+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L41
       cmp       ecx,0FF
       ja        near ptr M03_L41
       mov       [r12+1D],cl
       mov       rbp,r12
M03_L02:
       mov       rdi,rbp
       jmp       near ptr M03_L05
M03_L03:
       cmp       edi,[rdx+18]
       jge       near ptr M03_L24
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E1D8]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       mov       rdi,[rsp+38]
       je        short M03_L05
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L22
       test      rsi,rsi
       je        short M03_L04
       lea       rcx,[r12+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L04:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L41
       cmp       ecx,0FF
       ja        near ptr M03_L41
       mov       [r12+1D],cl
       mov       rdi,r12
M03_L05:
       cmp       byte ptr [r14],0
       je        near ptr M03_L29
       mov       rcx,[r12]
       mov       rdx,rdi
       call      qword ptr [7FFCF613E220]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       r12,rax
M03_L06:
       cmp       byte ptr [r14],0
       je        near ptr M03_L12
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L30
       test      r12,r12
       je        short M03_L07
       lea       rcx,[rbx+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L07:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L41
       cmp       ecx,0FF
       ja        near ptr M03_L41
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L08:
       jmp       near ptr M03_L12
M03_L09:
       mov       byte ptr [r14],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rsp+20],r12
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,edi
       mov       r8,rsi
       mov       r9,r12
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r12,rbp
       jmp       near ptr M03_L06
M03_L10:
       cmp       edi,[r13+18]
       jge       near ptr M03_L34
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E1D8]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        short M03_L12
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L32
       test      rsi,rsi
       je        short M03_L11
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L11:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L41
       cmp       ecx,0FF
       ja        near ptr M03_L41
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L12:
       cmp       byte ptr [r14],0
       je        near ptr M03_L39
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L40
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        short M03_L13
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L40
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        short M03_L16
       mov       rdx,r13
       call      qword ptr [7FFCF613E2B0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L17
M03_L13:
       cmp       edx,0FFFFFFFE
       jle       short M03_L14
       mov       rax,r13
       jmp       short M03_L17
M03_L14:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L40
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L15
       mov       rdx,r13
       call      qword ptr [7FFCF613E298]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L17
M03_L15:
       mov       rdx,r13
       call      qword ptr [7FFCF613E280]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L17
M03_L16:
       mov       rdx,r13
       call      qword ptr [7FFCF613E2C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L17:
       nop
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L18:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L41
       cmp       eax,0FF
       ja        near ptr M03_L41
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       mov       ebp,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0C8],rcx
       mov       r15,[r12+8]
       test      rdi,rdi
       jne       short M03_L20
       mov       rdi,[r12+10]
M03_L20:
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0B8]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0C8]
       mov       [rsp+68],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,ebp
       mov       rcx,rsi
       mov       r9,r15
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,rsi
       mov       rbp,rdx
       jmp       near ptr M03_L02
M03_L21:
       mov       rdi,[rsp+38]
       jmp       near ptr M03_L05
M03_L22:
       mov       edi,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0B0],rcx
       test      rsi,rsi
       jne       short M03_L23
       mov       rsi,[r12+8]
M03_L23:
       mov       rbp,[r12+10]
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0A0]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0B0]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,edi
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,r15
       mov       rdi,rdx
       jmp       near ptr M03_L05
M03_L24:
       mov       rcx,[r12]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L25
       jmp       short M03_L26
M03_L25:
       mov       rdx,7FFCF62170B0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L26:
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[r12+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L27
       mov       byte ptr [r14],0
       jmp       near ptr M03_L06
M03_L27:
       cmp       byte ptr [rsp+140],0
       je        short M03_L28
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       r9,[r12+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r12+8]
       mov       rcx,r15
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,r15
       jmp       near ptr M03_L05
M03_L28:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E5560]
       mov       r12,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,r12
       call      qword ptr [7FFCF61E5578]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L29:
       mov       r12,rdi
       jmp       near ptr M03_L06
M03_L30:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+88],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+98],rcx
       mov       rdi,[rbx+8]
       test      r12,r12
       jne       short M03_L31
       mov       r12,[rbx+10]
M03_L31:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+88]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+98]
       mov       [rsp+68],r8
       mov       [rsp+20],r12
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,rdi
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L08
M03_L32:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+70],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+80],rcx
       test      rsi,rsi
       jne       short M03_L33
       mov       rsi,[rbx+8]
M03_L33:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+70]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+80]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L12
M03_L34:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L35
       jmp       short M03_L36
M03_L35:
       mov       rdx,7FFCF62170B0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L36:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L37
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L37:
       cmp       byte ptr [rsp+140],0
       je        short M03_L38
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L12
M03_L38:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF61E5560]
       mov       rsi,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,rsi
       call      qword ptr [7FFCF61E5578]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L39:
       mov       rax,r13
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L40:
       mov       ecx,869
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
M03_L41:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2196
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF613E1F0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M05_L04
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L02
       cmp       eax,0FFFFFFFE
       jle       short M05_L00
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF613E250]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jle       short M05_L01
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF613E298]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF613E280]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF613E250]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jl        short M05_L03
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF613E2B0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L03:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF613E2C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L04:
       mov       ecx,869
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
; Total bytes of code 201
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0E8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E370]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E370]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E328]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF613E328]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF6219DA8
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF6188760
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF61E5548]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF61E5860]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.AutoDefaultDictionaryCollectionBenchmark.ToImmutableDictionary()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+190]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-140],xmm4
       mov       rax,0FFFFFFFFFFFFFF10
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2E8]
       cmp       [rsi],sil
       mov       rcx,1FFB1800BE0
       mov       r14,[rcx]
       mov       r15,[r14+8]
       mov       r13,[r14+10]
       xor       r12d,r12d
       mov       ecx,[rsi+38]
       sub       ecx,[rsi+40]
       je        near ptr M00_L34
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       r8d,[rsi+44]
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0B0],xmm0
       mov       [rbp-0C8],rsi
       lea       rdi,[rdx+8]
       lea       rsi,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_BYREF
       movsq
       movsq
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       mov       [rdx+10],r8d
       xor       ecx,ecx
       mov       [rdx+14],ecx
       mov       dword ptr [rdx+18],2
       mov       rcx,rdx
M00_L01:
       mov       [rbp-148],rcx
M00_L02:
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,[rcx]
       add       rcx,8
       call      qword ptr [7FFCF5C5C510]; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L03:
       test      eax,eax
       je        near ptr M00_L32
       mov       rdx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rcx,[rbp-148]
       cmp       [rcx],rdx
       jne       near ptr M00_L21
       vmovdqu   xmm0,xmmword ptr [rcx+20]
       vmovdqu   xmmword ptr [rbp-58],xmm0
M00_L04:
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L31
       mov       rdx,[r13+8]
       mov       r11,offset MT_System.Collections.Generic.StringEqualityComparer
       cmp       [rdx],r11
       jne       near ptr M00_L25
       mov       rdx,[rbp-58]
       add       rdx,0C
       mov       r11,[rbp-58]
       mov       r11d,[r11+8]
       add       r11d,r11d
       mov       eax,17E6F2B8
       mov       r8d,96D88095
       cmp       r11d,8
       jb        near ptr M00_L13
       mov       r10d,r11d
       shr       r10d,3
M00_L05:
       add       eax,[rdx]
       mov       r9d,[rdx+4]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       add       r9d,eax
       mov       eax,r8d
       xor       eax,r9d
       rol       r9d,14
       add       r9d,eax
       rol       eax,9
       xor       eax,r9d
       rol       r9d,1B
       add       r9d,eax
       rol       eax,13
       mov       r8d,r9d
       add       rdx,8
       dec       r10d
       mov       r9d,eax
       mov       eax,r8d
       mov       r8d,r9d
       jne       short M00_L05
       test      r11b,4
       jne       near ptr M00_L14
M00_L06:
       mov       r10d,r11d
       and       r10,7
       mov       edx,[rdx+r10-4]
       shr       edx,8
       or        edx,80000000
       not       r11d
       shl       r11d,3
       shrx      edx,edx,r11d
M00_L07:
       add       edx,eax
       mov       r11d,r8d
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       xor       r11d,edx
       mov       esi,edx
       rol       esi,14
       add       esi,r11d
       rol       r11d,9
       xor       r11d,esi
       rol       esi,1B
       add       esi,r11d
       mov       edi,r11d
       rol       edi,13
       xor       esi,edi
M00_L08:
       cmp       [r15],r15b
       mov       rdx,r15
       cmp       qword ptr [r15+8],0
       jne       near ptr M00_L17
M00_L09:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-0E0]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdx,[rbp-0D0]
       mov       [rbp-60],rdx
       mov       rdx,[rbp-50]
       mov       [rsp+20],rdx
       mov       [rsp+28],r13
       mov       rdx,[r13+10]
       mov       [rsp+30],rdx
       mov       dword ptr [rsp+38],2
       lea       rdx,[rbp-78]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-90]
       lea       rcx,[rbp-70]
       mov       r9,[rbp-58]
       mov       r8,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket
       call      qword ptr [7FFCF612F138]; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       mov       rcx,[rbp-90]
       test      rcx,rcx
       je        near ptr M00_L20
       vmovdqu   xmm0,xmmword ptr [rbp-90]
       vmovdqu   xmmword ptr [rbp-108],xmm0
       mov       r8,[rbp-80]
       mov       [rbp-0F8],r8
       mov       [rbp-108],rcx
       xor       ecx,ecx
       mov       [rbp-0E8],ecx
       cmp       qword ptr [r15+8],0
       je        near ptr M00_L19
       mov       rdi,r15
       cmp       esi,[rdi+18]
       jg        near ptr M00_L18
       cmp       esi,[rdi+18]
       jge       near ptr M00_L27
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+8]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F1B0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       rdx,rax
       cmp       byte ptr [rbp-0F0],0
       je        short M00_L11
       mov       rcx,r15
       xor       r8d,r8d
       call      qword ptr [7FFCF612F1E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
M00_L11:
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L29
       mov       rdx,rdi
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      qword ptr [7FFCF612F1F8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       r15,rax
M00_L12:
       cmp       dword ptr [rbp-78],1
       jne       near ptr M00_L02
       inc       r12d
       jmp       near ptr M00_L02
M00_L13:
       cmp       r11d,4
       jb        near ptr M00_L22
M00_L14:
       add       eax,[rdx]
       xor       r8d,eax
       rol       eax,14
       add       eax,r8d
       rol       r8d,9
       xor       r8d,eax
       rol       eax,1B
       add       eax,r8d
       rol       r8d,13
       jmp       near ptr M00_L06
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M00_L15:
       mov       rdx,[rdx+8]
M00_L16:
       cmp       qword ptr [rdx+8],0
       je        near ptr M00_L09
M00_L17:
       mov       r9d,[rdx+18]
       cmp       esi,r9d
       je        near ptr M00_L26
       jle       short M00_L15
       mov       rdx,[rdx+10]
       jmp       short M00_L16
M00_L18:
       mov       dword ptr [rsp+20],1
       lea       rcx,[rbp-0E8]
       mov       [rsp+28],rcx
       lea       rcx,[rbp-0F0]
       mov       [rsp+30],rcx
       mov       rcx,[rdi+10]
       lea       r8,[rbp-108]
       mov       edx,esi
       mov       r9,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F1B0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
       mov       r8,rax
       cmp       byte ptr [rbp-0F0],0
       je        near ptr M00_L11
       mov       rcx,r15
       xor       edx,edx
       call      qword ptr [7FFCF612F1E0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       rdi,rax
       jmp       near ptr M00_L11
M00_L19:
       mov       dword ptr [rbp-0F0],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rsp+20],r15
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       mov       r9,r15
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r15,rdi
       jmp       near ptr M00_L12
M00_L20:
       lea       r8,[rbp-0E8]
       mov       rcx,r15
       mov       edx,esi
       call      qword ptr [7FFCF6205428]
       mov       r15,rax
       jmp       near ptr M00_L12
M00_L21:
       lea       rdx,[rbp-58]
       mov       r11,7FFCF5840FA0
       call      qword ptr [r11]
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L04
M00_L22:
       mov       r10d,80
       test      r11b,1
       je        short M00_L23
       mov       r10d,r11d
       and       r10,2
       movzx     r10d,byte ptr [rdx+r10]
       or        r10d,8000
M00_L23:
       test      r11b,2
       je        short M00_L24
       shl       r10d,10
       movzx     edx,word ptr [rdx]
       or        r10d,edx
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L24:
       mov       edx,r10d
       jmp       near ptr M00_L07
M00_L25:
       mov       rcx,rdx
       mov       rdx,[rbp-58]
       mov       r11,7FFCF5840FA8
       call      qword ptr [r11]
       mov       esi,eax
       mov       rcx,[rbp-148]
       jmp       near ptr M00_L08
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rdx+20]
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       mov       r9,[rdx+30]
       mov       [rbp-0D0],r9
       jmp       near ptr M00_L10
M00_L27:
       vmovdqu   xmm0,xmmword ptr [r15+20]
       vmovdqu   xmmword ptr [rbp-128],xmm0
       mov       r8,[r15+30]
       mov       [rbp-118],r8
       vmovdqu   xmm0,xmmword ptr [rbp-108]
       vmovdqu   xmmword ptr [rbp-140],xmm0
       mov       r8,[rbp-0F8]
       mov       [rbp-130],r8
       lea       r8,[rbp-140]
       lea       rdx,[rbp-128]
       mov       rcx,r13
       mov       r11,7FFCF5840FB8
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L28
       xor       ecx,ecx
       mov       [rbp-0F0],ecx
       jmp       near ptr M00_L12
M00_L28:
       mov       dword ptr [rbp-0F0],1
       mov       dword ptr [rbp-0E8],1
       mov       rcx,offset MT_System.Collections.Immutable.SortedInt32KeyNode<System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+HashBucket>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r9,[r15+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r15+8]
       lea       r8,[rbp-108]
       mov       rcx,rdi
       mov       edx,esi
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M00_L11
M00_L29:
       mov       r15,rdi
       jmp       near ptr M00_L12
M00_L30:
       mov       r11,7FFCF5840F98
       call      qword ptr [r11]
       jmp       near ptr M00_L03
M00_L31:
       mov       ecx,717
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M00_L32:
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       r11,[rbp-148]
       cmp       [r11],rcx
       jne       near ptr M00_L35
M00_L33:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       mov       r9d,r12d
       mov       r8,r15
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF6205578]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       lea       rcx,[rbp-48]
       mov       r8,r14
       mov       rdx,offset MT_System.Collections.Immutable.ImmutableDictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+MutationResult
       call      qword ptr [7FFCF6205590]; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       mov       [rbp-110],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-110]
       mov       rdx,7FFCF61E2BE0
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F360]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,158
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,offset MT_System.GenericEmptyEnumerator<System.Collections.Generic.KeyValuePair<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1FFB1800C58
       mov       rcx,[rdx]
       jmp       near ptr M00_L01
M00_L35:
       mov       rcx,r11
       mov       r11,7FFCF5840FB0
       call      qword ptr [r11]
       jmp       near ptr M00_L33
       sub       rsp,48
       cmp       qword ptr [rbp-148],0
       je        short M00_L36
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.String, DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
       mov       rax,[rbp-148]
       cmp       [rax],rcx
       je        short M00_L36
       mov       rcx,rax
       mov       r11,7FFCF5840FB0
       call      qword ptr [r11]
M00_L36:
       nop
       add       rsp,48
       ret
; Total bytes of code 1886
```
```assembly
; System.Collections.Generic.Dictionary`2+Enumerator[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,[rbx+8]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+44]
       jne       short M01_L01
       mov       ecx,[rbx+0C]
       cmp       ecx,[rdx+38]
       jae       short M01_L03
M01_L00:
       mov       rcx,[rbx]
       mov       rcx,[rcx+10]
       mov       edx,[rbx+0C]
       lea       eax,[rdx+1]
       mov       [rbx+0C],eax
       cmp       edx,[rcx+8]
       jae       short M01_L04
       lea       rdx,[rdx+rdx*2]
       lea       rcx,[rcx+rdx*8+10]
       cmp       dword ptr [rcx+14],0FFFFFFFF
       jl        short M01_L02
       mov       rdx,[rcx]
       mov       rsi,[rcx+8]
       lea       rcx,[rbx+18]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       call      qword ptr [7FFCF5B1C138]
       int       3
M01_L02:
       mov       ecx,[rbx+0C]
       mov       rdx,[rbx]
       cmp       ecx,[rdx+38]
       jb        short M01_L00
M01_L03:
       mov       rax,[rbx]
       mov       eax,[rax+38]
       inc       eax
       mov       [rbx+0C],eax
       xor       eax,eax
       mov       [rbx+18],rax
       mov       [rbx+20],rax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 156
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Add(System.__Canon, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.Collections.Generic.KeyValuePair`2<System.__Canon,System.__Canon>>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>, KeyCollisionBehavior<System.__Canon,System.__Canon>, OperationResult<System.__Canon,System.__Canon> ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       xor       eax,eax
       mov       [rsp+90],rax
       mov       [rsp+98],r8
       mov       rdi,rcx
       mov       rbx,rdx
       mov       rsi,r8
       mov       rbp,r9
M02_L00:
       cmp       qword ptr [rdi],0
       jne       short M02_L04
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M02_L03
M02_L01:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,[rax]
       mov       [rbx],rcx
       mov       [rbx+8],rbp
       mov       r15,[rsp+100]
       mov       [rbx+10],r15
M02_L02:
       mov       rax,rbx
       add       rsp,0A0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF6297DC0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L04:
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+38]
       test      r11,r11
       je        short M02_L05
       jmp       short M02_L06
M02_L05:
       mov       rcx,rsi
       mov       rdx,7FFCF6297BA0
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L06:
       mov       [rsp+40],rbp
       mov       r15,[rsp+100]
       mov       [rsp+48],r15
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+30],xmm0
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,[rsp+108]
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M02_L10
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L07
       mov       ecx,r13d
       lea       rax,[7FFCF62271F0]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M02_L00]
       add       rax,rdx
       jmp       rax
M02_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5FFFA68]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
       xor       r8d,r8d
       mov       r14,[rsp+120]
       mov       [r14],r8d
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       lea       r8,[rsp+40]
       mov       r9,[rdi]
       lea       rcx,[rsp+50]
       mov       rdx,rsi
       call      qword ptr [7FFCF6205080]
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+60]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       lea       r13,[rdi+8]
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L08
       jmp       short M02_L09
M02_L08:
       mov       rcx,rsi
       mov       rdx,7FFCF6297D08
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L09:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF6205020]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF6205038]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF6205020]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF6205038]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L10:
       mov       rcx,[rdi]
       cmp       [rcx],cl
       mov       [rsp+40],rbp
       mov       [rsp+48],r15
       mov       r13,[rsp+108]
       mov       [rsp+20],r13
       lea       rdx,[rsp+40]
       mov       r9d,[rcx+18]
       xor       r8d,r8d
       call      qword ptr [7FFCF6205050]
       test      eax,eax
       jge       short M02_L11
       mov       r14,[rsp+120]
       mov       dword ptr [r14],1
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       rdx,[rsp+30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6205068]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+68]
       mov       rdx,rsi
       call      qword ptr [7FFCF6205080]
       vmovdqu   xmm0,xmmword ptr [rsp+68]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rax,[rsp+78]
       mov       [rbx+10],rax
       jmp       near ptr M02_L02
M02_L11:
       mov       r13d,[rsp+118]
       cmp       r13d,3
       ja        short M02_L12
       mov       ecx,r13d
       lea       rdx,[7FFCF6227200]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L12:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5FFFA68]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
       xor       ecx,ecx
       mov       r14,[rsp+120]
       mov       [r14],ecx
       vmovdqu   xmm0,xmmword ptr [rdi+8]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rcx,[rdi]
       mov       [rsp+30],rbp
       mov       [rsp+38],r15
       lea       r8,[rsp+30]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6205098]
       mov       r9,rax
       lea       r8,[rsp+40]
       lea       rcx,[rsp+80]
       mov       rdx,rsi
       call      qword ptr [7FFCF6205080]
       vmovdqu   xmm0,xmmword ptr [rsp+80]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rsp+90]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,[rdi]
       mov       edx,eax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF62050B0]
       mov       r13,rax
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+40]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rsi
       mov       rdx,7FFCF6297D08
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rdx,[r13+8]
       mov       rcx,[rsp+110]
       mov       r8,r15
       call      qword ptr [r11]
       test      eax,eax
       jne       short M02_L15
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF6205020]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF6205038]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M02_L15:
       mov       r14,[rsp+120]
       mov       dword ptr [r14],2
       vmovdqu   xmm0,xmmword ptr [rdi]
       vmovdqu   xmmword ptr [rbx],xmm0
       mov       rcx,[rdi+10]
       mov       [rbx+10],rcx
       jmp       near ptr M02_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF6205020]
       mov       rcx,rax
       mov       rdx,rbp
       call      qword ptr [7FFCF6205038]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1163
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].SetOrAdd(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Generic.IEqualityComparer`1<HashBucket<System.__Canon,System.__Canon>>, Boolean, Boolean ByRef, Boolean ByRef)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqa   xmmword ptr [rsp+0C0],xmm4
       mov       [rsp+0D0],rcx
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       rbp,r9
       mov       r15,[rsp+148]
       mov       r14,[rsp+150]
       mov       byte ptr [r15],0
       cmp       qword ptr [rbx+8],0
       je        near ptr M03_L19
       mov       r13,rbx
       cmp       edi,[r13+18]
       jg        near ptr M03_L03
       cmp       edi,[r13+18]
       jge       near ptr M03_L35
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       rcx,[r13+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F1B0]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        short M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L33
       test      rsi,rsi
       je        short M03_L01
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L01:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L02:
       cmp       byte ptr [r14],0
       je        near ptr M03_L40
       mov       rcx,[rbx]
       test      r13,r13
       je        near ptr M03_L41
       mov       rdx,[r13+10]
       movzx     edx,byte ptr [rdx+1D]
       mov       rax,[r13+8]
       movzx     eax,byte ptr [rax+1D]
       sub       edx,eax
       cmp       edx,2
       jl        near ptr M03_L14
       mov       rdx,[r13+10]
       test      rdx,rdx
       je        near ptr M03_L41
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       js        near ptr M03_L17
       mov       rdx,r13
       call      qword ptr [7FFCF612F270]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       near ptr M03_L18
M03_L03:
       mov       r12,[r13+10]
       cmp       [r12],r12b
       mov       byte ptr [r15],0
       cmp       qword ptr [r12+8],0
       je        near ptr M03_L13
       mov       rdx,r12
       cmp       edi,[rdx+18]
       jg        near ptr M03_L10
       cmp       edi,[rdx+18]
       jge       near ptr M03_L25
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+8]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F1B0]
       mov       rsi,rax
       cmp       byte ptr [r14],0
       je        near ptr M03_L24
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L22
       test      rsi,rsi
       je        short M03_L04
       lea       rcx,[r12+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M03_L04:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [r12+1D],cl
       mov       rdi,r12
M03_L05:
       mov       rsi,rdi
M03_L06:
       cmp       byte ptr [r14],0
       je        near ptr M03_L30
       mov       rcx,[r12]
       mov       rdx,rsi
       call      qword ptr [7FFCF612F1F8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       mov       r12,rax
M03_L07:
       cmp       byte ptr [r14],0
       je        near ptr M03_L02
       cmp       byte ptr [rbx+1C],0
       jne       near ptr M03_L31
       test      r12,r12
       je        short M03_L08
       lea       rcx,[rbx+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L08:
       mov       rcx,[rbx+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [rbx+1D],cl
       mov       r13,rbx
M03_L09:
       jmp       near ptr M03_L02
M03_L10:
       movzx     ecx,byte ptr [rsp+140]
       mov       [rsp+20],ecx
       mov       [rsp+28],r15
       mov       [rsp+30],r14
       mov       [rsp+38],rdx
       mov       rcx,[rdx+10]
       mov       edx,edi
       mov       r8,rsi
       mov       r9,rbp
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F1B0]
       mov       rdi,rax
       cmp       byte ptr [r14],0
       mov       rsi,[rsp+38]
       je        near ptr M03_L06
       cmp       byte ptr [r12+1C],0
       jne       near ptr M03_L20
       test      rdi,rdi
       je        short M03_L11
       lea       rcx,[r12+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M03_L11:
       mov       rcx,[r12+8]
       movzx     ecx,byte ptr [rcx+1D]
       mov       rax,[r12+10]
       movzx     eax,byte ptr [rax+1D]
       cmp       ecx,eax
       cmovl     ecx,eax
       add       ecx,1
       jo        near ptr M03_L42
       cmp       ecx,0FF
       ja        near ptr M03_L42
       mov       [r12+1D],cl
       mov       rsi,r12
M03_L12:
       jmp       near ptr M03_L06
M03_L13:
       mov       byte ptr [r14],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rsp+20],r12
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,edi
       mov       r8,rsi
       mov       r9,r12
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r12,rbp
       jmp       near ptr M03_L07
M03_L14:
       cmp       edx,0FFFFFFFE
       jle       short M03_L15
       mov       rax,r13
       jmp       short M03_L18
M03_L15:
       mov       rdx,[r13+8]
       test      rdx,rdx
       je        near ptr M03_L41
       mov       rax,[rdx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rdx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       test      eax,eax
       jle       short M03_L16
       mov       rdx,r13
       call      qword ptr [7FFCF612F258]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L18
M03_L16:
       mov       rdx,r13
       call      qword ptr [7FFCF612F288]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       jmp       short M03_L18
M03_L17:
       mov       rdx,r13
       call      qword ptr [7FFCF612F2A0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M03_L18:
       nop
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L19:
       mov       byte ptr [r14],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       [rbp+18],edi
       lea       rdi,[rbp+20]
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbp+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+1C],0
       movzx     eax,byte ptr [rbx+1D]
       add       eax,1
       jo        near ptr M03_L42
       cmp       eax,0FF
       ja        near ptr M03_L42
       mov       [rbp+1D],al
       mov       rax,rbp
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L20:
       mov       esi,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0C8],rcx
       mov       rbp,[r12+8]
       test      rdi,rdi
       jne       short M03_L21
       mov       rdi,[r12+10]
M03_L21:
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0B8]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0C8]
       mov       [rsp+68],r8
       mov       [rsp+20],rdi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,esi
       mov       rcx,r15
       mov       r9,rbp
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,r15
       mov       rsi,rdx
       jmp       near ptr M03_L12
M03_L22:
       mov       edi,[r12+18]
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rcx,[r12+30]
       mov       [rsp+0B0],rcx
       test      rsi,rsi
       jne       short M03_L23
       mov       rsi,[r12+8]
M03_L23:
       mov       rbp,[r12+10]
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+0A0]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+0B0]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,edi
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdx,r15
       mov       rdi,rdx
       jmp       near ptr M03_L05
M03_L24:
       mov       rsi,[rsp+38]
       jmp       near ptr M03_L06
M03_L25:
       mov       rcx,[r12]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L26
       jmp       short M03_L27
M03_L26:
       mov       rdx,7FFCF6297660
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L27:
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[r12+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L28
       mov       byte ptr [r14],0
       jmp       near ptr M03_L07
M03_L28:
       cmp       byte ptr [rsp+140],0
       je        short M03_L29
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[r12]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       r9,[r12+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[r12+8]
       mov       rcx,r15
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rdi,r15
       mov       rsi,rdi
       jmp       near ptr M03_L06
M03_L29:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF6205020]
       mov       r12,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,r14
       mov       rcx,r12
       call      qword ptr [7FFCF6205038]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M03_L30:
       mov       r12,rsi
       jmp       near ptr M03_L07
M03_L31:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+88],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+98],rcx
       mov       rdi,[rbx+8]
       test      r12,r12
       jne       short M03_L32
       mov       r12,[rbx+10]
M03_L32:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       vmovdqu   xmm0,xmmword ptr [rsp+88]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+98]
       mov       [rsp+68],r8
       mov       [rsp+20],r12
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,rsi
       mov       r9,rdi
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,rsi
       jmp       near ptr M03_L09
M03_L33:
       mov       r13d,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+70],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+80],rcx
       test      rsi,rsi
       jne       short M03_L34
       mov       rsi,[rbx+8]
M03_L34:
       mov       rbp,[rbx+10]
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       vmovdqu   xmm0,xmmword ptr [rsp+70]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       r8,[rsp+80]
       mov       [rsp+68],r8
       mov       [rsp+20],rbp
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+58]
       mov       edx,r13d
       mov       rcx,r15
       mov       r9,rsi
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       r13,r15
       jmp       near ptr M03_L02
M03_L35:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+60]
       test      r11,r11
       je        short M03_L36
       jmp       short M03_L37
M03_L36:
       mov       rdx,7FFCF6297660
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L37:
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+58],xmm0
       mov       rdx,[rbx+30]
       mov       [rsp+68],rdx
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmmword ptr [rsp+40],xmm0
       mov       rdx,[rsi+10]
       mov       [rsp+50],rdx
       lea       rdx,[rsp+58]
       lea       r8,[rsp+40]
       mov       rcx,rbp
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L38
       mov       byte ptr [r14],0
       mov       rax,rbx
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L38:
       cmp       byte ptr [rsp+140],0
       je        short M03_L39
       mov       byte ptr [r14],1
       mov       byte ptr [r15],1
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r9,[rbx+10]
       mov       [rsp+20],r9
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       r9,[rbx+8]
       mov       rcx,r13
       mov       edx,edi
       mov       r8,rsi
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       jmp       near ptr M03_L02
M03_L39:
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFCF6205020]
       mov       r13,rax
       mov       [r14+8],edi
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rdx,r14
       mov       rcx,r13
       call      qword ptr [7FFCF6205038]
       mov       rdx,rax
       mov       rcx,r15
       call      qword ptr [7FFCF5C563D0]
       mov       rcx,r15
       call      CORINFO_HELP_THROW
       int       3
M03_L40:
       mov       rax,r13
       add       rsp,0D8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L41:
       mov       ecx,869
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M03_L42:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2214
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Mutate(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,70
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       mov       [rsp+60],rax
       mov       [rsp+68],rcx
       mov       rbx,rcx
       mov       rsi,r8
       cmp       byte ptr [rbx+1C],0
       jne       short M04_L02
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M04_L00:
       test      rsi,rsi
       je        short M04_L01
       lea       rcx,[rbx+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M04_L01:
       mov       rax,[rbx+8]
       movzx     eax,byte ptr [rax+1D]
       mov       rcx,[rbx+10]
       movzx     ecx,byte ptr [rcx+1D]
       cmp       eax,ecx
       cmovl     eax,ecx
       add       eax,1
       jo        near ptr M04_L05
       cmp       eax,0FF
       ja        near ptr M04_L05
       mov       [rbx+1D],al
       mov       rax,rbx
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L02:
       mov       edi,[rbx+18]
       vmovdqu   xmm0,xmmword ptr [rbx+20]
       vmovdqu   xmmword ptr [rsp+50],xmm0
       mov       rcx,[rbx+30]
       mov       [rsp+60],rcx
       mov       rbp,rdx
       test      rbp,rbp
       jne       short M04_L03
       mov       rbp,[rbx+8]
M04_L03:
       test      rsi,rsi
       jne       short M04_L04
       mov       rsi,[rbx+10]
M04_L04:
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       vmovdqu   xmm0,xmmword ptr [rsp+50]
       vmovdqu   xmmword ptr [rsp+38],xmm0
       mov       r8,[rsp+60]
       mov       [rsp+48],r8
       mov       [rsp+20],rsi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       lea       r8,[rsp+38]
       mov       edx,edi
       mov       rcx,r14
       mov       r9,rbp
       call      qword ptr [7FFCF612F1C8]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       mov       rax,r14
       add       rsp,70
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M04_L05:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 267
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].MakeBalanced(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M05_L03
       mov       rax,[rbx+10]
       movzx     eax,byte ptr [rax+1D]
       mov       rdx,[rbx+8]
       movzx     edx,byte ptr [rdx+1D]
       sub       eax,edx
       cmp       eax,2
       jge       short M05_L01
       cmp       eax,0FFFFFFFE
       jle       short M05_L00
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF612F228]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jg        short M05_L04
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF612F288]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L01:
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFCF612F228]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Balance(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
       test      eax,eax
       jge       short M05_L02
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF612F2A0]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L02:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF612F270]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].RotateLeft(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
M05_L03:
       mov       ecx,869
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M05_L04:
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFCF612F258]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].DoubleRight(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>)
; Total bytes of code 201
```
```assembly
; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]]..ctor(Int32, HashBucket<System.__Canon,System.__Canon>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Boolean)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rbp,r9
       mov       r14,[rsp+80]
       cmp       [rbx],ebx
       test      rbp,rbp
       je        short M06_L00
       test      r14,r14
       je        near ptr M06_L01
       mov       [rbx+18],edx
       lea       rdi,[rbx+20]
       mov       rsi,r8
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       call      CORINFO_HELP_ASSIGN_BYREF
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movzx     r15d,byte ptr [rsp+88]
       mov       [rbx+1C],r15b
       movzx     ecx,byte ptr [rbp+1D]
       movzx     edx,byte ptr [r14+1D]
       cmp       ecx,edx
       cmovl     ecx,edx
       add       ecx,1
       jo        short M06_L02
       cmp       ecx,0FF
       ja        short M06_L02
       mov       [rbx+1D],cl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       mov       ecx,847
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M06_L01:
       mov       ecx,851
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M06_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 220
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Immutable.SortedInt32KeyNode`1<HashBucket<System.__Canon,System.__Canon>>, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r9d
       test      r8,r8
       je        short M07_L00
       mov       rcx,rbx
       mov       rdx,r8
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       [rbx+8],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       mov       ecx,4AB
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
; Total bytes of code 69
```
```assembly
; System.Collections.Immutable.ImmutableDictionary`2+MutationResult[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Finalize(System.Collections.Immutable.ImmutableDictionary`2<System.__Canon,System.__Canon>)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       mov       [rsp+60],rdx
       mov       rbx,r8
       test      rbx,rbx
       je        near ptr M08_L05
       mov       rsi,[rcx]
       mov       edi,[rbx+18]
       add       edi,[rcx+8]
       test      rsi,rsi
       je        near ptr M08_L08
       cmp       [rbx+8],rsi
       je        near ptr M08_L09
       cmp       qword ptr [rsi+8],0
       je        near ptr M08_L08
       mov       rcx,[rbx]
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+10]
       test      rdx,rdx
       je        near ptr M08_L06
       lea       rcx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp]
       mov       rcx,rbx
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+0C8]
       test      rdx,rdx
       je        near ptr M08_L04
M08_L00:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax+8]
       cmp       byte ptr [rsi+1C],0
       jne       near ptr M08_L02
       test      rbx,rbx
       je        short M08_L01
       mov       r14d,[rsi+18]
       lea       rcx,[rsi+20]
       mov       r15,[rcx]
       vmovdqu   xmm0,xmmword ptr [rcx]
       vmovdqu   xmmword ptr [rsp+28],xmm0
       mov       rax,[rcx+10]
       mov       [rsp+38],rax
       vmovdqu   xmm0,xmmword ptr [rsp+28]
       vmovdqu   xmmword ptr [rsp+48],xmm0
       mov       rcx,[rsp+38]
       mov       [rsp+58],rcx
       mov       rcx,offset System.Collections.Immutable.ImmutableDictionary`2+<>c[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].<.cctor>b__109_0(System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>)
       cmp       [rbx+18],rcx
       jne       near ptr M08_L07
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       test      r15,r15
       je        short M08_L01
       cmp       byte ptr [r15+1C],0
       jne       short M08_L01
       mov       rcx,[r15+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F348]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       rcx,[r15+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F348]; System.Collections.Immutable.ImmutableList`1+Node[[System.Collections.Generic.KeyValuePair`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].Freeze()
       mov       byte ptr [r15+1C],1
M08_L01:
       mov       rcx,[rsi+8]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F300]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612F300]; System.Collections.Immutable.SortedInt32KeyNode`1[[System.Collections.Immutable.ImmutableDictionary`2+HashBucket[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Collections.Immutable]].Freeze(System.Action`1<System.Collections.Generic.KeyValuePair`2<Int32,HashBucket<System.__Canon,System.__Canon>>>)
       mov       byte ptr [rsi+1C],1
M08_L02:
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],edi
       mov       rbx,rbp
M08_L03:
       mov       rax,rbx
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L04:
       mov       rdx,7FFCF6299538
       call      qword ptr [7FFCF58FC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M08_L00
M08_L05:
       mov       ecx,737
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M08_L06:
       mov       ecx,6DB
       mov       rdx,7FFCF61C3A58
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF6205008]
       int       3
M08_L07:
       mov       [rsp+40],r14d
       mov       [rsp+48],r15
       lea       rdx,[rsp+40]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M08_L01
M08_L08:
       mov       rcx,rbx
       call      qword ptr [7FFCF6205248]
       mov       rbx,rax
       jmp       near ptr M08_L03
M08_L09:
       jmp       near ptr M08_L03
; Total bytes of code 523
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
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M10_L00
       ret
M10_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

