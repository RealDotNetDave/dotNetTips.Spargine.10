## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.CombineSpan()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-40],xmm4
       mov       [rbp-30],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+1A8]
       test      r8,r8
       je        near ptr M00_L06
       lea       rbx,[r8+10]
       mov       esi,[r8+8]
M00_L00:
       test      esi,esi
       je        near ptr M00_L16
       mov       r8,1D1D2C00240
       mov       rdi,[r8]
       mov       r8,[rdi+20]
       mov       [rbp-30],r8
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L18
       lea       r8,[rdi+20]
       mov       rdx,[rbp-30]
       test      r8,r8
       je        near ptr M00_L17
       mov       rcx,r8
       mov       r8,rdx
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-30]
       jne       near ptr M00_L18
M00_L01:
       mov       rdi,[rbp-30]
M00_L02:
       xor       ecx,ecx
       mov       [rbp-30],rcx
       mov       ecx,esi
       xor       edx,edx
       xor       eax,eax
M00_L03:
       mov       r8,[rbx+rax*8]
       test      r8,r8
       je        short M00_L07
       mov       r8d,[r8+8]
M00_L04:
       add       edx,r8d
       jo        near ptr M00_L22
       inc       eax
       cmp       eax,ecx
       jl        short M00_L03
       mov       r14d,esi
       sub       r14d,1
       jo        near ptr M00_L22
       add       r14d,edx
       jo        near ptr M00_L22
       cmp       [rdi],dil
       test      r14d,r14d
       jl        near ptr M00_L20
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdi+1C]
       cmp       ecx,r14d
       jl        near ptr M00_L21
M00_L05:
       mov       r8,[rdi+8]
       mov       r8d,[r8+8]
       mov       [rbp-40],rdi
       jmp       short M00_L08
M00_L06:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L07:
       xor       r8d,r8d
       jmp       short M00_L04
M00_L08:
       xor       r14d,r14d
M00_L09:
       mov       r8,[rbx+r14*8]
       test      r8,r8
       je        short M00_L11
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M00_L11
       mov       rdi,[rbp-40]
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        short M00_L13
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       short M00_L12
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L10:
       mov       [rdi+18],r15d
M00_L11:
       mov       rdi,[rbp-40]
       inc       r14d
       cmp       r14d,esi
       jl        short M00_L09
       mov       rcx,rdi
       call      qword ptr [7FFCF5AF2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-48],rax
       jmp       short M00_L14
M00_L12:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       short M00_L10
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       short M00_L10
M00_L13:
       mov       rcx,rdi
       call      qword ptr [7FFCF5A7F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M00_L11
M00_L14:
       call      M00_L23
       nop
       mov       rbx,[rbp-48]
M00_L15:
       mov       [rbp-38],rbx
       mov       rcx,[rbp+10]
       mov       rbx,[rcx+90]
       mov       rdx,[rbp-38]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,48
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L16:
       mov       rbx,21251C90008
       jmp       short M00_L15
M00_L17:
       call      qword ptr [7FFCF5FE5F80]
       int       3
M00_L18:
       mov       rcx,[rdi+18]
       lea       rdx,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F66070]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L19
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L01
M00_L19:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L20:
       mov       ecx,13CC2
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       ecx,r14d
       call      qword ptr [7FFCF5FE5680]
       int       3
M00_L21:
       mov       rcx,rdi
       mov       edx,r14d
       call      qword ptr [7FFCF5F6EE80]; System.Text.StringBuilder.set_Capacity(Int32)
       jmp       near ptr M00_L05
M00_L22:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L23:
       sub       rsp,28
       mov       rdi,[rbp-40]
       cmp       dword ptr [rdi+20],0
       jge       short M00_L24
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L24:
       cmp       qword ptr [rdi+10],0
       jne       short M00_L25
       xor       eax,eax
       mov       [rdi+18],rax
       jmp       near ptr M00_L35
M00_L25:
       mov       eax,[rdi+1C]
       add       eax,[rdi+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L27
       mov       rdx,[rdi+8]
       mov       ecx,[rdi+18]
       mov       r8d,ecx
       mov       eax,ebx
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L26
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rdi+18],ebx
       jmp       near ptr M00_L35
M00_L26:
       mov       rcx,rdi
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FE73F0]
       jmp       near ptr M00_L35
M00_L27:
       mov       rbx,rdi
       cmp       dword ptr [rdi+1C],0
       jle       short M00_L29
M00_L28:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L28
M00_L29:
       cmp       rbx,rdi
       je        near ptr M00_L34
       mov       rdx,[rdi+8]
       mov       ecx,[rdx+8]
       add       ecx,[rdi+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rdi+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L32
       cmp       ecx,400
       jge       short M00_L30
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L31
M00_L30:
       xor       edx,edx
       call      qword ptr [7FFCF5ECF1F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L31:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rdi+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L33
M00_L32:
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L33:
       mov       rdx,[rbx+10]
       lea       rcx,[rdi+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       [rdi+1C],edx
M00_L34:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rdi+18],edx
M00_L35:
       mov       rax,1D1D2C00240
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M00_L47
       mov       rax,[rdi+8]
       mov       eax,[rax+8]
       add       eax,[rdi+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M00_L52
       cmp       dword ptr [rdi+20],0
       jge       short M00_L36
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rdi
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M00_L36:
       cmp       qword ptr [rdi+10],0
       jne       short M00_L37
       xor       ecx,ecx
       mov       [rdi+18],rcx
       jmp       near ptr M00_L48
M00_L37:
       mov       eax,[rdi+1C]
       add       eax,[rdi+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M00_L39
       mov       rdx,[rdi+8]
       mov       ecx,[rdi+18]
       mov       r8d,ecx
       mov       eax,esi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L38
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,esi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rdi+18],esi
       jmp       near ptr M00_L48
M00_L38:
       mov       rcx,rdi
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFCF5FE73F0]
       jmp       near ptr M00_L48
M00_L39:
       mov       rsi,rdi
       cmp       dword ptr [rdi+1C],0
       jle       short M00_L41
M00_L40:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M00_L40
M00_L41:
       cmp       rsi,rdi
       je        near ptr M00_L46
       mov       rdx,[rdi+8]
       mov       ecx,[rdx+8]
       add       ecx,[rdi+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rdi+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M00_L44
       cmp       ecx,400
       jge       short M00_L42
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M00_L43
M00_L42:
       xor       edx,edx
       call      qword ptr [7FFCF5ECF1F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M00_L43:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,r14
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rdi+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L45
M00_L44:
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L45:
       mov       rdx,[rsi+10]
       lea       rcx,[rdi+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       [rdi+1C],edx
M00_L46:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [rdi+18],edx
       jmp       short M00_L48
M00_L47:
       mov       rdx,rdi
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L52
M00_L48:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L50
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M00_L49
       call      qword ptr [7FFCF5FE5F80]
       int       3
M00_L49:
       mov       rdx,rdi
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       je        short M00_L52
M00_L50:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M00_L51
       mov       rcx,[rbx+18]
       mov       rdx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F66238]
       jmp       short M00_L52
M00_L51:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L52:
       add       rsp,28
       ret
; Total bytes of code 1518
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L07
       cmp       r8,40
       ja        short M01_L03
M01_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        near ptr M01_L06
M01_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L02:
       vzeroupper
       ret
M01_L03:
       cmp       r8,800
       ja        near ptr M01_L11
       cmp       r8,100
       jb        short M01_L04
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L04:
       mov       r9,r8
       shr       r9,6
M01_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L05
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L00
       jmp       near ptr M01_L01
M01_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M01_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L01
M01_L07:
       test      r8b,18
       je        short M01_L08
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       near ptr M01_L02
M01_L08:
       test      r8b,4
       je        short M01_L09
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       near ptr M01_L02
M01_L09:
       test      r8,r8
       je        near ptr M01_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M01_L02
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L02
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF59066E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 355
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M02_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       rsi,rax
M02_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M02_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M02_L03
       cmp       [rdx+8],r8d
       jb        short M02_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M02_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M02_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rax,21251C90008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FE5F98]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rdi,rdx
       mov       esi,r8d
       mov       eax,[rbx+1C]
       mov       ecx,[rbx+18]
       add       eax,ecx
       add       eax,esi
       cmp       eax,[rbx+20]
       jg        near ptr M03_L06
       cmp       eax,esi
       jl        near ptr M03_L06
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jg        short M03_L01
M03_L00:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M03_L09
       cmp       edx,esi
       jl        near ptr M03_L09
       add       ecx,eax
       mov       edx,ecx
       mov       eax,1F40
       cmp       edx,1F40
       cmovg     edx,eax
       cmp       esi,edx
       mov       eax,edx
       cmovge    eax,esi
       add       ecx,eax
       cmp       ecx,eax
       jl        near ptr M03_L10
       cmp       eax,400
       jge       short M03_L03
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M03_L04
M03_L01:
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M03_L07
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M03_L08
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M03_L02:
       cmp       ebp,edx
       ja        near ptr M03_L12
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M03_L00
M03_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFCF5ECF1F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M03_L04:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,[rbx+18]
       mov       [r15+18],ecx
       mov       ecx,[rbx+1C]
       mov       [r15+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       [r15+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,ebp
       lea       rdx,[rdi+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M03_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M03_L05:
       cmp       esi,r8d
       ja        near ptr M03_L12
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE6088]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L07:
       test      ecx,ecx
       jne       short M03_L08
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M03_L02
M03_L08:
       call      qword ptr [7FFCF5A77198]
       int       3
M03_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5FE60E8]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M03_L05
M03_L12:
       call      qword ptr [7FFCF5D3D1A0]
       int       3
; Total bytes of code 626
```
```assembly
; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+18]
       mov       rcx,rdi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFD433EEA60]; Precode of System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       jne       short M04_L01
       cmp       qword ptr [rdi+10],0
       je        short M04_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M04_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```
```assembly
; System.Text.StringBuilder.set_Capacity(Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,edx
       test      ecx,ecx
       jl        short M05_L03
       cmp       ecx,[rbx+20]
       jg        short M05_L04
       mov       edx,[rbx+1C]
       mov       eax,edx
       add       eax,[rbx+18]
       cmp       eax,ecx
       jg        near ptr M05_L05
       mov       rax,[rbx+8]
       mov       r8d,edx
       add       r8d,[rax+8]
       cmp       r8d,ecx
       je        short M05_L02
       sub       ecx,edx
       cmp       ecx,400
       jl        short M05_L00
       xor       edx,edx
       call      qword ptr [7FFD433F0B40]; Precode of System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
       jmp       short M05_L01
M05_L00:
       movsxd    rcx,ecx
       call      qword ptr [7FFD433D6B28]
       mov       rsi,rax
M05_L01:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFD433DA308]; Precode of System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      qword ptr [7FFD433C8FE8]; CORINFO_HELP_ASSIGN_REF
M05_L02:
       nop
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L03:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       call      qword ptr [7FFD433F1910]
       int       3
M05_L04:
       call      qword ptr [7FFD433D3560]
       mov       rbx,rax
       call      qword ptr [7FFD433DE540]
       mov       r8,rax
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       rcx,rbx
       call      qword ptr [7FFD433DC220]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L05:
       call      qword ptr [7FFD433D3560]
       mov       rbx,rax
       call      qword ptr [7FFD433DE688]
       mov       r8,rax
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       rcx,rbx
       call      qword ptr [7FFD433DC220]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 236
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M06_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M06_L09
M06_L00:
       test      dl,4
       jne       near ptr M06_L11
M06_L01:
       test      dl,2
       jne       short M06_L04
M06_L02:
       test      dl,1
       je        short M06_L03
       mov       [rcx+rax*2],r8w
M06_L03:
       vzeroupper
       ret
M06_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M06_L02
M06_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M06_L07
M06_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M06_L06
M06_L07:
       test      al,20
       je        short M06_L08
       vmovups   [rcx+r10],ymm0
M06_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M06_L03
M06_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M06_L10:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       mov       [rcx+rax*2+8],r8w
       mov       [rcx+rax*2+0A],r8w
       mov       [rcx+rax*2+0C],r8w
       mov       [rcx+rax*2+0E],r8w
       add       rax,8
       cmp       rax,r10
       jb        short M06_L10
       jmp       near ptr M06_L00
M06_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M06_L01
; Total bytes of code 229
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
```
```assembly
; System.Array.Copy(System.Array, System.Array, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       test      rsi,rsi
       jne       short M08_L01
       xor       ebp,ebp
       xor       r14d,r14d
M08_L00:
       test      rbx,rbx
       jne       near ptr M08_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M08_L10
M08_L01:
       test      rbx,rbx
       jne       short M08_L04
       mov       rcx,7FFCF5FFA6D4
       call      CORINFO_HELP_COUNTPROFILE32
M08_L02:
       mov       rcx,7FFCF5FFA6DC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M08_L08
       xor       r14d,r14d
M08_L03:
       mov       rbp,rsi
       jmp       short M08_L00
M08_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M08_L05
       mov       rcx,7FFCF5FFA6D0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L02
M08_L05:
       cmp       dword ptr [r15+4],18
       je        short M08_L06
       mov       rcx,7FFCF5FFA6CC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L02
M08_L06:
       cmp       edi,[rsi+8]
       jbe       short M08_L07
       mov       rcx,7FFCF5FFA6C8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L02
M08_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M08_L13
       mov       rcx,7FFCF5FFA6C4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L02
M08_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M08_L03
M08_L09:
       mov       rcx,7FFCF5FFA6E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M08_L12
       xor       r15d,r15d
M08_L10:
       mov       rcx,7FFCF5FFA6E4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F66E98]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M08_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M08_L10
M08_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M08_L15
       mov       rcx,7FFCF5FFA6C0
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M08_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M08_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M08_L11
M08_L14:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [7FFCF5ECEAF0]
M08_L15:
       mov       rcx,7FFCF5FFA6D8
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M08_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M08_L11
M08_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M08_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rsi,[rbx+8]
       mov       eax,[rsi+8]
       mov       r8d,[rbx+1C]
       add       eax,r8d
       cmp       eax,[rcx+0C]
       jg        near ptr M09_L10
       cmp       dword ptr [rbx+20],0
       jl        near ptr M09_L11
       cmp       qword ptr [rbx+10],0
       je        near ptr M09_L08
       mov       eax,r8d
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M09_L07
       mov       rdi,rbx
       test      r8d,r8d
       jle       short M09_L01
M09_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M09_L00
M09_L01:
       cmp       rdi,rbx
       je        near ptr M09_L06
       add       r8d,[rsi+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       ecx,66666667
       mov       eax,ecx
       imul      edx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,1
       add       ecx,edx
       mov       edx,[rsi+8]
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       r8d,ecx
       cmovg     r8d,ecx
       mov       ecx,r8d
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M09_L02
       cmp       ecx,400
       jge       short M09_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M09_L04
M09_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M09_L05
M09_L03:
       xor       edx,edx
       call      qword ptr [7FFCF5ECF1F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M09_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M09_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M09_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M09_L09
M09_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rsi+8]
       cmp       rcx,r8
       ja        near ptr M09_L12
       mov       edx,edx
       lea       rcx,[rsi+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M09_L09
M09_L08:
       xor       eax,eax
       mov       [rbx+18],rax
M09_L09:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M09_L10:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M09_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M09_L12:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFCF5FE73F0]
       jmp       short M09_L09
; Total bytes of code 431
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.CombineWithSpaceSpan()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-40],xmm4
       mov       [rbp-30],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+1A8]
       test      r8,r8
       je        near ptr M00_L06
       lea       rbx,[r8+10]
       mov       esi,[r8+8]
M00_L00:
       test      esi,esi
       je        near ptr M00_L25
       mov       r8,26ACF802220
       mov       rdi,[r8]
       mov       r8,[rdi+20]
       mov       [rbp-30],r8
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L27
       lea       r8,[rdi+20]
       mov       rdx,[rbp-30]
       test      r8,r8
       je        near ptr M00_L26
       mov       rcx,r8
       mov       r8,rdx
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-30]
       jne       near ptr M00_L27
M00_L01:
       mov       rdi,[rbp-30]
M00_L02:
       xor       ecx,ecx
       mov       [rbp-30],rcx
       xor       edx,edx
       nop       dword ptr [rax]
M00_L03:
       mov       rax,[rbx+rdx*8]
       test      rax,rax
       je        short M00_L07
       mov       eax,[rax+8]
M00_L04:
       add       ecx,eax
       jo        near ptr M00_L31
       inc       edx
       cmp       edx,esi
       jl        short M00_L03
       mov       r14d,esi
       sub       r14d,1
       jo        near ptr M00_L31
       add       r14d,ecx
       jo        near ptr M00_L31
       cmp       [rdi],dil
       test      r14d,r14d
       jl        near ptr M00_L29
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdi+1C]
       cmp       ecx,r14d
       jl        near ptr M00_L30
M00_L05:
       mov       r8,[rdi+8]
       mov       ecx,[r8+8]
       mov       [rbp-40],rdi
       jmp       short M00_L08
M00_L06:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L07:
       xor       eax,eax
       jmp       short M00_L04
M00_L08:
       mov       rcx,[rbx]
       test      rcx,rcx
       je        short M00_L10
       lea       rdx,[rcx+0C]
       mov       r14d,[rcx+8]
       test      r14d,r14d
       je        short M00_L10
       mov       r15d,[rdi+18]
       lea       ecx,[r15+r14]
       cmp       ecx,[r8+8]
       ja        near ptr M00_L18
       movsxd    rcx,r15d
       lea       rcx,[r8+rcx*2+10]
       cmp       r14d,2
       jle       near ptr M00_L17
       mov       r8d,r14d
       add       r8,r8
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L09:
       add       r14d,r15d
       mov       [rdi+18],r14d
M00_L10:
       mov       edi,1
       cmp       edi,esi
       jge       short M00_L15
M00_L11:
       mov       r14,[rbp-40]
       mov       ecx,[r14+18]
       mov       edx,ecx
       mov       rax,[r14+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L19
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [r14+18],ecx
M00_L12:
       mov       r8,[rbx+rdi*8]
       test      r8,r8
       je        short M00_L14
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M00_L14
       mov       rcx,[r14+8]
       mov       eax,[r14+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L22
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       short M00_L16
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L13:
       mov       [r14+18],r15d
M00_L14:
       add       edi,1
       jo        short M00_L21
       cmp       edi,esi
       jl        short M00_L11
M00_L15:
       mov       r14,[rbp-40]
       mov       rcx,r14
       call      qword ptr [7FFCF5AE2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-48],rax
       jmp       short M00_L23
M00_L16:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       short M00_L13
       jmp       short M00_L20
M00_L17:
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       r14d,2
       jne       near ptr M00_L09
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L09
M00_L18:
       mov       rcx,rdi
       mov       r8d,r14d
       call      qword ptr [7FFCF5A6F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L10
M00_L19:
       mov       rcx,r14
       mov       edx,20
       call      qword ptr [7FFCF5A6F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L12
M00_L20:
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       short M00_L13
M00_L21:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L22:
       mov       rcx,r14
       call      qword ptr [7FFCF5A6F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L14
M00_L23:
       call      M00_L32
       nop
       mov       r14,[rbp-48]
M00_L24:
       mov       [rbp-38],r14
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       lea       r8,[rbp-38]
       mov       rdx,7FFCF5FA4208
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F4E838]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,48
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L25:
       mov       r14,2AB64910008
       jmp       short M00_L24
M00_L26:
       call      qword ptr [7FFCF5FD58D8]
       int       3
M00_L27:
       mov       rcx,[rdi+18]
       lea       rdx,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F45938]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L28
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L01
M00_L28:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L29:
       mov       ecx,13CC2
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,r14d
       call      qword ptr [7FFCF5FD4FC0]
       int       3
M00_L30:
       mov       rcx,rdi
       mov       edx,r14d
       call      qword ptr [7FFCF5F4E820]; System.Text.StringBuilder.set_Capacity(Int32)
       jmp       near ptr M00_L05
M00_L31:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L32:
       sub       rsp,28
       mov       r14,[rbp-40]
       cmp       dword ptr [r14+20],0
       jge       short M00_L33
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD5A28]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L33:
       cmp       qword ptr [r14+10],0
       jne       short M00_L34
       xor       eax,eax
       mov       [r14+18],rax
       jmp       near ptr M00_L44
M00_L34:
       mov       eax,[r14+1C]
       add       eax,[r14+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L36
       mov       rdx,[r14+8]
       mov       ecx,[r14+18]
       mov       r8d,ecx
       mov       eax,ebx
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L35
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFCF5D2C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r14+18],ebx
       jmp       near ptr M00_L44
M00_L35:
       mov       rcx,r14
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6C40]
       jmp       near ptr M00_L44
M00_L36:
       mov       rbx,r14
       cmp       dword ptr [r14+1C],0
       jle       short M00_L38
M00_L37:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L37
M00_L38:
       cmp       rbx,r14
       je        near ptr M00_L43
       mov       rdx,[r14+8]
       mov       ecx,[rdx+8]
       add       ecx,[r14+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r14+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L41
       cmp       ecx,400
       jge       short M00_L39
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L40
M00_L39:
       xor       edx,edx
       call      qword ptr [7FFCF5EBEAC0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L40:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r14+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L42:
       mov       rdx,[rbx+10]
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       [r14+1C],edx
M00_L43:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [r14+18],edx
M00_L44:
       mov       rax,26ACF802220
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M00_L56
       mov       rax,[r14+8]
       mov       eax,[rax+8]
       add       eax,[r14+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M00_L61
       cmp       dword ptr [r14+20],0
       jge       short M00_L45
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD5A28]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L45:
       cmp       qword ptr [r14+10],0
       jne       short M00_L46
       xor       ecx,ecx
       mov       [r14+18],rcx
       jmp       near ptr M00_L57
M00_L46:
       mov       eax,[r14+1C]
       add       eax,[r14+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M00_L48
       mov       rdx,[r14+8]
       mov       ecx,[r14+18]
       mov       r8d,ecx
       mov       eax,esi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L47
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,esi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D2C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r14+18],esi
       jmp       near ptr M00_L57
M00_L47:
       mov       rcx,r14
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFCF5FD6C40]
       jmp       near ptr M00_L57
M00_L48:
       mov       rsi,r14
       cmp       dword ptr [r14+1C],0
       jle       short M00_L50
M00_L49:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M00_L49
M00_L50:
       cmp       rsi,r14
       je        near ptr M00_L55
       mov       rdx,[r14+8]
       mov       ecx,[rdx+8]
       add       ecx,[r14+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r14+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M00_L53
       cmp       ecx,400
       jge       short M00_L51
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L52
M00_L51:
       xor       edx,edx
       call      qword ptr [7FFCF5EBEAC0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M00_L52:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r14+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L54
M00_L53:
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L54:
       mov       rdx,[rsi+10]
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       [r14+1C],edx
M00_L55:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [r14+18],edx
       jmp       short M00_L57
M00_L56:
       mov       rdx,r14
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L61
M00_L57:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L59
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M00_L58
       call      qword ptr [7FFCF5FD58D8]
       int       3
M00_L58:
       mov       rdx,r14
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       je        short M00_L61
M00_L59:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M00_L60
       mov       rcx,[rbx+18]
       mov       rdx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F45B00]
       jmp       short M00_L61
M00_L60:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L61:
       add       rsp,28
       ret
; Total bytes of code 1740
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L07
       cmp       r8,40
       ja        short M01_L03
M01_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        near ptr M01_L06
M01_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L02:
       vzeroupper
       ret
M01_L03:
       cmp       r8,800
       ja        near ptr M01_L11
       cmp       r8,100
       jb        short M01_L04
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L04:
       mov       r9,r8
       shr       r9,6
M01_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L05
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L00
       jmp       near ptr M01_L01
M01_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M01_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L01
M01_L07:
       test      r8b,18
       je        short M01_L08
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       near ptr M01_L02
M01_L08:
       test      r8b,4
       je        short M01_L09
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       near ptr M01_L02
M01_L09:
       test      r8,r8
       je        near ptr M01_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M01_L02
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L02
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF58F66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 355
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M02_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       rsi,rax
M02_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M02_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M02_L03
       cmp       [rdx+8],r8d
       jb        short M02_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M02_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M02_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rax,2AB64910008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD5908]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rdi,rdx
       mov       esi,r8d
       mov       eax,[rbx+1C]
       mov       ecx,[rbx+18]
       add       eax,ecx
       add       eax,esi
       cmp       eax,[rbx+20]
       jg        near ptr M03_L06
       cmp       eax,esi
       jl        near ptr M03_L06
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jg        short M03_L01
M03_L00:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M03_L09
       cmp       edx,esi
       jl        near ptr M03_L09
       add       ecx,eax
       mov       edx,ecx
       mov       eax,1F40
       cmp       edx,1F40
       cmovg     edx,eax
       cmp       esi,edx
       mov       eax,edx
       cmovge    eax,esi
       add       ecx,eax
       cmp       ecx,eax
       jl        near ptr M03_L10
       cmp       eax,400
       jge       short M03_L03
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M03_L04
M03_L01:
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M03_L07
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M03_L08
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M03_L02:
       cmp       ebp,edx
       ja        near ptr M03_L12
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M03_L00
M03_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFCF5EBEAC0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M03_L04:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,[rbx+18]
       mov       [r15+18],ecx
       mov       ecx,[rbx+1C]
       mov       [r15+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       [r15+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,ebp
       lea       rdx,[rdi+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M03_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M03_L05:
       cmp       esi,r8d
       ja        near ptr M03_L12
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD59E0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L07:
       test      ecx,ecx
       jne       short M03_L08
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M03_L02
M03_L08:
       call      qword ptr [7FFCF5A67198]
       int       3
M03_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD5A28]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5FD5A40]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M03_L05
M03_L12:
       call      qword ptr [7FFCF5D2D1A0]
       int       3
; Total bytes of code 626
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       mov       rcx,rbx
       mov       edx,1
       call      qword ptr [7FFD433E37E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M04_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFD433C8FD8]
       int       3
; Total bytes of code 56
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
; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+18]
       mov       rcx,rdi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFD433EEA60]; Precode of System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       jne       short M06_L01
       cmp       qword ptr [rdi+10],0
       je        short M06_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M06_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M06_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```
```assembly
; System.Text.StringBuilder.set_Capacity(Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       ecx,edx
       test      ecx,ecx
       jl        short M07_L03
       cmp       ecx,[rbx+20]
       jg        short M07_L04
       mov       edx,[rbx+1C]
       mov       eax,edx
       add       eax,[rbx+18]
       cmp       eax,ecx
       jg        near ptr M07_L05
       mov       rax,[rbx+8]
       mov       r8d,edx
       add       r8d,[rax+8]
       cmp       r8d,ecx
       je        short M07_L02
       sub       ecx,edx
       cmp       ecx,400
       jl        short M07_L00
       xor       edx,edx
       call      qword ptr [7FFD433F0B40]; Precode of System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
       jmp       short M07_L01
M07_L00:
       movsxd    rcx,ecx
       call      qword ptr [7FFD433D6B28]
       mov       rsi,rax
M07_L01:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFD433DA308]; Precode of System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      qword ptr [7FFD433C8FE8]; CORINFO_HELP_ASSIGN_REF
M07_L02:
       nop
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L03:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       call      qword ptr [7FFD433F1910]
       int       3
M07_L04:
       call      qword ptr [7FFD433D3560]
       mov       rbx,rax
       call      qword ptr [7FFD433DE540]
       mov       r8,rax
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       rcx,rbx
       call      qword ptr [7FFD433DC220]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M07_L05:
       call      qword ptr [7FFD433D3560]
       mov       rbx,rax
       call      qword ptr [7FFD433DE688]
       mov       r8,rax
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       rcx,rbx
       call      qword ptr [7FFD433DC220]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 236
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M08_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M08_L09
M08_L00:
       test      dl,4
       jne       near ptr M08_L11
M08_L01:
       test      dl,2
       jne       short M08_L04
M08_L02:
       test      dl,1
       je        short M08_L03
       mov       [rcx+rax*2],r8w
M08_L03:
       vzeroupper
       ret
M08_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M08_L02
M08_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M08_L07
M08_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M08_L06
M08_L07:
       test      al,20
       je        short M08_L08
       vmovups   [rcx+r10],ymm0
M08_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M08_L03
M08_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M08_L10:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       mov       [rcx+rax*2+8],r8w
       mov       [rcx+rax*2+0A],r8w
       mov       [rcx+rax*2+0C],r8w
       mov       [rcx+rax*2+0E],r8w
       add       rax,8
       cmp       rax,r10
       jb        short M08_L10
       jmp       near ptr M08_L00
M08_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M08_L01
; Total bytes of code 229
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
```
```assembly
; System.Array.Copy(System.Array, System.Array, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       test      rsi,rsi
       jne       short M10_L01
       xor       ebp,ebp
       xor       r14d,r14d
M10_L00:
       test      rbx,rbx
       jne       near ptr M10_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M10_L10
M10_L01:
       test      rbx,rbx
       jne       short M10_L04
       mov       rcx,7FFCF5FEA054
       call      CORINFO_HELP_COUNTPROFILE32
M10_L02:
       mov       rcx,7FFCF5FEA05C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M10_L08
       xor       r14d,r14d
M10_L03:
       mov       rbp,rsi
       jmp       short M10_L00
M10_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M10_L05
       mov       rcx,7FFCF5FEA050
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L02
M10_L05:
       cmp       dword ptr [r15+4],18
       je        short M10_L06
       mov       rcx,7FFCF5FEA04C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L02
M10_L06:
       cmp       edi,[rsi+8]
       jbe       short M10_L07
       mov       rcx,7FFCF5FEA048
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L02
M10_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M10_L13
       mov       rcx,7FFCF5FEA044
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M10_L02
M10_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M10_L03
M10_L09:
       mov       rcx,7FFCF5FEA060
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M10_L12
       xor       r15d,r15d
M10_L10:
       mov       rcx,7FFCF5FEA064
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F46748]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M10_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M10_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M10_L10
M10_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M10_L15
       mov       rcx,7FFCF5FEA040
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M10_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M10_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M10_L11
M10_L14:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [7FFCF5F4F9C0]
M10_L15:
       mov       rcx,7FFCF5FEA058
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M10_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M10_L11
M10_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M10_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rsi,[rbx+8]
       mov       eax,[rsi+8]
       mov       r8d,[rbx+1C]
       add       eax,r8d
       cmp       eax,[rcx+0C]
       jg        near ptr M11_L10
       cmp       dword ptr [rbx+20],0
       jl        near ptr M11_L11
       cmp       qword ptr [rbx+10],0
       je        near ptr M11_L08
       mov       eax,r8d
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M11_L07
       mov       rdi,rbx
       test      r8d,r8d
       jle       short M11_L01
M11_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M11_L00
M11_L01:
       cmp       rdi,rbx
       je        near ptr M11_L06
       add       r8d,[rsi+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       ecx,66666667
       mov       eax,ecx
       imul      edx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,1
       add       ecx,edx
       mov       edx,[rsi+8]
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       r8d,ecx
       cmovg     r8d,ecx
       mov       ecx,r8d
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M11_L02
       cmp       ecx,400
       jge       short M11_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M11_L04
M11_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M11_L05
M11_L03:
       xor       edx,edx
       call      qword ptr [7FFCF5EBEAC0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M11_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M11_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M11_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M11_L09
M11_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rsi+8]
       cmp       rcx,r8
       ja        near ptr M11_L12
       mov       edx,edx
       lea       rcx,[rsi+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D2C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M11_L09
M11_L08:
       xor       eax,eax
       mov       [rbx+18],rax
M11_L09:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M11_L10:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M11_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD5A28]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M11_L12:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFCF5FD6C40]
       jmp       short M11_L09
; Total bytes of code 431
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.ConcatSpan()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-40],xmm4
       mov       [rbp-30],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+1A8]
       test      r8,r8
       je        near ptr M00_L14
       lea       rbx,[r8+10]
       mov       esi,[r8+8]
M00_L00:
       test      esi,esi
       je        near ptr M00_L15
       mov       r8,1EA7C402210
       mov       rdi,[r8]
       mov       r8,[rdi+20]
       mov       [rbp-30],r8
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L17
       lea       r8,[rdi+20]
       mov       rdx,[rbp-30]
       test      r8,r8
       je        near ptr M00_L16
       mov       rcx,r8
       mov       r8,rdx
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-30]
       jne       near ptr M00_L17
M00_L01:
       mov       rdi,[rbp-30]
M00_L02:
       xor       r8d,r8d
       mov       [rbp-30],r8
       mov       [rbp-40],rdi
       xor       edi,edi
       cmp       edi,esi
       jge       near ptr M00_L07
M00_L03:
       mov       r8,[rbx+rdi*8]
       mov       r14,[rbp-40]
       cmp       [r14],r14b
       test      r8,r8
       je        short M00_L05
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M00_L05
       mov       rcx,[r14+8]
       mov       eax,[r14+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L10
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       short M00_L08
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       mov       [r14+18],r15d
M00_L05:
       mov       ecx,esi
       sub       ecx,1
       jo        short M00_L09
       cmp       edi,ecx
       jge       short M00_L06
       mov       ecx,[r14+18]
       mov       edx,ecx
       mov       rax,[r14+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       short M00_L11
       mov       word ptr [rax+rdx*2+10],2C
       inc       ecx
       mov       [r14+18],ecx
M00_L06:
       add       edi,1
       jo        short M00_L09
       cmp       edi,esi
       jl        near ptr M00_L03
M00_L07:
       mov       r14,[rbp-40]
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AF2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-48],rax
       jmp       short M00_L12
M00_L08:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       short M00_L04
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       short M00_L04
M00_L09:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L10:
       mov       rcx,r14
       call      qword ptr [7FFCF5A7F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M00_L05
M00_L11:
       mov       rcx,r14
       mov       edx,2C
       call      qword ptr [7FFCF5A7F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       short M00_L06
M00_L12:
       call      M00_L19
       nop
       mov       r14,[rbp-48]
M00_L13:
       mov       [rbp-38],r14
       mov       rcx,[rbp+10]
       mov       rbx,[rcx+90]
       mov       rdx,[rbp-38]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,48
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L14:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L15:
       mov       r14,22B112C0008
       jmp       short M00_L13
M00_L16:
       call      qword ptr [7FFCF5FE58D8]
       int       3
M00_L17:
       mov       rcx,[rdi+18]
       lea       rdx,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F44DF8]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L18
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L01
M00_L18:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L19:
       sub       rsp,28
       mov       r14,[rbp-40]
       cmp       dword ptr [r14+20],0
       jge       short M00_L20
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FE5A28]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       cmp       qword ptr [r14+10],0
       jne       short M00_L21
       xor       eax,eax
       mov       [r14+18],rax
       jmp       near ptr M00_L31
M00_L21:
       mov       eax,[r14+1C]
       add       eax,[r14+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L23
       mov       rdx,[r14+8]
       mov       ecx,[r14+18]
       mov       r8d,ecx
       mov       eax,ebx
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L22
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r14+18],ebx
       jmp       near ptr M00_L31
M00_L22:
       mov       rcx,r14
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FE6D60]
       jmp       near ptr M00_L31
M00_L23:
       mov       rbx,r14
       cmp       dword ptr [r14+1C],0
       jle       short M00_L25
M00_L24:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L24
M00_L25:
       cmp       rbx,r14
       je        near ptr M00_L30
       mov       rdx,[r14+8]
       mov       ecx,[rdx+8]
       add       ecx,[r14+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r14+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L28
       cmp       ecx,400
       jge       short M00_L26
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L27
M00_L26:
       xor       edx,edx
       call      qword ptr [7FFCF5ECE8F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L27:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r14+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L29
M00_L28:
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L29:
       mov       rdx,[rbx+10]
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       [r14+1C],edx
M00_L30:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [r14+18],edx
M00_L31:
       mov       rax,1EA7C402210
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M00_L43
       mov       rax,[r14+8]
       mov       eax,[rax+8]
       add       eax,[r14+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M00_L48
       cmp       dword ptr [r14+20],0
       jge       short M00_L32
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FE5A28]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r14
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M00_L32:
       cmp       qword ptr [r14+10],0
       jne       short M00_L33
       xor       ecx,ecx
       mov       [r14+18],rcx
       jmp       near ptr M00_L44
M00_L33:
       mov       eax,[r14+1C]
       add       eax,[r14+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M00_L35
       mov       rdx,[r14+8]
       mov       ecx,[r14+18]
       mov       r8d,ecx
       mov       eax,esi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L34
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,esi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r14+18],esi
       jmp       near ptr M00_L44
M00_L34:
       mov       rcx,r14
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFCF5FE6D60]
       jmp       near ptr M00_L44
M00_L35:
       mov       rsi,r14
       cmp       dword ptr [r14+1C],0
       jle       short M00_L37
M00_L36:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M00_L36
M00_L37:
       cmp       rsi,r14
       je        near ptr M00_L42
       mov       rdx,[r14+8]
       mov       ecx,[rdx+8]
       add       ecx,[r14+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r14+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M00_L40
       cmp       ecx,400
       jge       short M00_L38
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L39
M00_L38:
       xor       edx,edx
       call      qword ptr [7FFCF5ECE8F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M00_L39:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r14+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L41
M00_L40:
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L41:
       mov       rdx,[rsi+10]
       lea       rcx,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       [r14+1C],edx
M00_L42:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [r14+18],edx
       jmp       short M00_L44
M00_L43:
       mov       rdx,r14
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L48
M00_L44:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L46
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M00_L45
       call      qword ptr [7FFCF5FE58D8]
       int       3
M00_L45:
       mov       rdx,r14
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       je        short M00_L48
M00_L46:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M00_L47
       mov       rcx,[rbx+18]
       mov       rdx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F44F90]
       jmp       short M00_L48
M00_L47:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L48:
       add       rsp,28
       ret
; Total bytes of code 1466
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L07
       cmp       r8,40
       ja        short M01_L03
M01_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        near ptr M01_L06
M01_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L02:
       vzeroupper
       ret
M01_L03:
       cmp       r8,800
       ja        near ptr M01_L11
       cmp       r8,100
       jb        short M01_L04
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M01_L04:
       mov       r9,r8
       shr       r9,6
M01_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L05
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L00
       jmp       near ptr M01_L01
M01_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M01_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M01_L01
M01_L07:
       test      r8b,18
       je        short M01_L08
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M01_L02
M01_L08:
       test      r8b,4
       je        short M01_L09
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M01_L02
M01_L09:
       test      r8,r8
       je        near ptr M01_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M01_L02
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L02
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF59066E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 353
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M02_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       rsi,rax
M02_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M02_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M02_L03
       cmp       [rdx+8],r8d
       jb        short M02_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M02_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M02_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rax,22B112C0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FE58F0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rdi,rdx
       mov       esi,r8d
       mov       eax,[rbx+1C]
       mov       ecx,[rbx+18]
       add       eax,ecx
       add       eax,esi
       cmp       eax,[rbx+20]
       jg        near ptr M03_L06
       cmp       eax,esi
       jl        near ptr M03_L06
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jg        short M03_L01
M03_L00:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M03_L09
       cmp       edx,esi
       jl        near ptr M03_L09
       add       ecx,eax
       mov       edx,ecx
       mov       eax,1F40
       cmp       edx,1F40
       cmovg     edx,eax
       cmp       esi,edx
       mov       eax,edx
       cmovge    eax,esi
       add       ecx,eax
       cmp       ecx,eax
       jl        near ptr M03_L10
       cmp       eax,400
       jge       short M03_L03
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M03_L04
M03_L01:
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M03_L07
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M03_L08
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M03_L02:
       cmp       ebp,edx
       ja        near ptr M03_L12
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M03_L00
M03_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFCF5ECE8F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M03_L04:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,[rbx+18]
       mov       [r15+18],ecx
       mov       ecx,[rbx+1C]
       mov       [r15+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       [r15+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,ebp
       lea       rdx,[rdi+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M03_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M03_L05:
       cmp       esi,r8d
       ja        near ptr M03_L12
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE59E0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L07:
       test      ecx,ecx
       jne       short M03_L08
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M03_L02
M03_L08:
       call      qword ptr [7FFCF5A77198]
       int       3
M03_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE5A28]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5FE5A40]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M03_L05
M03_L12:
       call      qword ptr [7FFCF5D3D1A0]
       int       3
; Total bytes of code 626
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       mov       rcx,rbx
       mov       edx,1
       call      qword ptr [7FFD433E37E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M04_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFD433C8FD8]
       int       3
; Total bytes of code 56
```
```assembly
; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+18]
       mov       rcx,rdi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFD433EEA60]; Precode of System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       jne       short M05_L01
       cmp       qword ptr [rdi+10],0
       je        short M05_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M05_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M05_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M06_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M06_L09
M06_L00:
       test      dl,4
       jne       near ptr M06_L11
M06_L01:
       test      dl,2
       jne       short M06_L04
M06_L02:
       test      dl,1
       je        short M06_L03
       mov       [rcx+rax*2],r8w
M06_L03:
       vzeroupper
       ret
M06_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M06_L02
M06_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M06_L07
M06_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M06_L06
M06_L07:
       test      al,20
       je        short M06_L08
       vmovups   [rcx+r10],ymm0
M06_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M06_L03
M06_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M06_L10:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       mov       [rcx+rax*2+8],r8w
       mov       [rcx+rax*2+0A],r8w
       mov       [rcx+rax*2+0C],r8w
       mov       [rcx+rax*2+0E],r8w
       add       rax,8
       cmp       rax,r10
       jb        short M06_L10
       jmp       near ptr M06_L00
M06_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M06_L01
; Total bytes of code 229
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
```
```assembly
; System.Array.Copy(System.Array, System.Array, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       test      rsi,rsi
       jne       short M08_L01
       xor       ebp,ebp
       xor       r14d,r14d
M08_L00:
       test      rbx,rbx
       jne       near ptr M08_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M08_L10
M08_L01:
       test      rbx,rbx
       jne       short M08_L04
       mov       rcx,7FFCF5FF950C
       call      CORINFO_HELP_COUNTPROFILE32
M08_L02:
       mov       rcx,7FFCF5FF9514
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M08_L08
       xor       r14d,r14d
M08_L03:
       mov       rbp,rsi
       jmp       short M08_L00
M08_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M08_L05
       mov       rcx,7FFCF5FF9508
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L02
M08_L05:
       cmp       dword ptr [r15+4],18
       je        short M08_L06
       mov       rcx,7FFCF5FF9504
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L02
M08_L06:
       cmp       edi,[rsi+8]
       jbe       short M08_L07
       mov       rcx,7FFCF5FF9500
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L02
M08_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M08_L13
       mov       rcx,7FFCF5FF94FC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L02
M08_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M08_L03
M08_L09:
       mov       rcx,7FFCF5FF9518
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M08_L12
       xor       r15d,r15d
M08_L10:
       mov       rcx,7FFCF5FF951C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F465B0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M08_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M08_L10
M08_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M08_L15
       mov       rcx,7FFCF5FF94F8
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M08_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M08_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M08_L11
M08_L14:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [7FFCF5F4FE58]
M08_L15:
       mov       rcx,7FFCF5FF9510
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M08_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M08_L11
M08_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M08_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rsi,[rbx+8]
       mov       eax,[rsi+8]
       mov       r8d,[rbx+1C]
       add       eax,r8d
       cmp       eax,[rcx+0C]
       jg        near ptr M09_L10
       cmp       dword ptr [rbx+20],0
       jl        near ptr M09_L11
       cmp       qword ptr [rbx+10],0
       je        near ptr M09_L08
       mov       eax,r8d
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M09_L07
       mov       rdi,rbx
       test      r8d,r8d
       jle       short M09_L01
M09_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M09_L00
M09_L01:
       cmp       rdi,rbx
       je        near ptr M09_L06
       add       r8d,[rsi+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       ecx,66666667
       mov       eax,ecx
       imul      edx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,1
       add       ecx,edx
       mov       edx,[rsi+8]
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       r8d,ecx
       cmovg     r8d,ecx
       mov       ecx,r8d
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M09_L02
       cmp       ecx,400
       jge       short M09_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M09_L04
M09_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M09_L05
M09_L03:
       xor       edx,edx
       call      qword ptr [7FFCF5ECE8F8]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M09_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M09_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M09_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M09_L09
M09_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rsi+8]
       cmp       rcx,r8
       ja        near ptr M09_L12
       mov       edx,edx
       lea       rcx,[rsi+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M09_L09
M09_L08:
       xor       eax,eax
       mov       [rbx+18],rax
M09_L09:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M09_L10:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M09_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE5A28]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M09_L12:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFCF5FE6D60]
       jmp       short M09_L09
; Total bytes of code 431
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.PerformActionSpan()
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-30],xmm4
       mov       [rbp-20],rax
       mov       [rbp+10],rcx
       mov       rcx,offset MT_System.Action<System.Text.StringBuilder>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       cmp       qword ptr [rbp+10],0
       je        near ptr M00_L14
       lea       rcx,[rbx+8]
       mov       rdx,[rbp+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.<PerformActionSpan>b__4_0(System.Text.StringBuilder)
       mov       [rbx+18],rcx
       mov       rcx,1BE7C400240
       mov       rsi,[rcx]
       mov       rcx,[rsi+20]
       mov       [rbp-20],rcx
       cmp       qword ptr [rbp-20],0
       je        near ptr M00_L16
       lea       rcx,[rsi+20]
       mov       r8,[rbp-20]
       test      rcx,rcx
       je        near ptr M00_L15
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-20]
       jne       near ptr M00_L16
M00_L00:
       mov       rdx,[rbp-20]
M00_L01:
       xor       r8d,r8d
       mov       [rbp-20],r8
       mov       [rbp-30],rdx
       mov       r8,offset DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.<PerformActionSpan>b__4_0(System.Text.StringBuilder)
       cmp       [rbx+18],r8
       jne       near ptr M00_L12
       mov       rbx,[rbx+8]
       xor       esi,esi
       jmp       short M00_L03
M00_L02:
       inc       esi
M00_L03:
       mov       r8,[rbx+1A8]
       cmp       [r8+8],esi
       jle       near ptr M00_L07
       cmp       esi,[r8+8]
       jae       near ptr M00_L09
       mov       r8,[r8+rsi*8+10]
       mov       rdx,[rbp-30]
       cmp       [rdx],dl
       test      r8,r8
       je        short M00_L05
       lea       rax,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M00_L05
       mov       rcx,[rdx+8]
       mov       r10d,[rdx+18]
       lea       edi,[r10+r8]
       cmp       edi,[rcx+8]
       ja        near ptr M00_L10
       movsxd    r10,r10d
       lea       rcx,[rcx+r10*2+10]
       cmp       r8d,2
       jle       short M00_L06
       mov       r8d,r8d
       add       r8,r8
       mov       rdx,rax
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       mov       rdx,[rbp-30]
       mov       [rdx+18],edi
M00_L05:
       mov       rcx,[rbx+1A8]
       mov       ecx,[rcx+8]
       dec       ecx
       cmp       ecx,esi
       jle       near ptr M00_L02
       mov       ecx,[rdx+18]
       mov       eax,ecx
       mov       r8,[rdx+8]
       mov       r10d,[r8+8]
       cmp       r10d,eax
       jbe       short M00_L11
       mov       word ptr [r8+rax*2+10],20
       inc       ecx
       mov       [rdx+18],ecx
       jmp       near ptr M00_L02
M00_L06:
       movzx     r10d,word ptr [rax]
       mov       [rcx],r10w
       cmp       r8d,2
       jne       short M00_L04
       jmp       short M00_L08
M00_L07:
       mov       rcx,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AF2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-38],rax
       jmp       short M00_L13
M00_L08:
       movzx     eax,word ptr [rax+2]
       mov       [rcx+2],ax
       jmp       short M00_L04
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L10:
       mov       rdx,[rbp-30]
       mov       rcx,rdx
       mov       rdx,rax
       call      qword ptr [7FFCF5A7F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       mov       rdx,[rbp-30]
       jmp       short M00_L05
M00_L11:
       mov       rcx,rdx
       mov       edx,20
       call      qword ptr [7FFCF5A7F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-30]
       jmp       near ptr M00_L02
M00_L12:
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       short M00_L07
M00_L13:
       call      M00_L18
       nop
       mov       r8,[rbp-38]
       mov       [rbp-28],r8
       mov       rdx,[rbp+10]
       mov       rbx,[rdx+90]
       mov       rdx,[rbp-28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       add       rsp,48
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M00_L14:
       call      qword ptr [7FFCF5FE5B18]
       int       3
M00_L15:
       call      qword ptr [7FFCF5FE5F80]
       int       3
M00_L16:
       mov       rcx,[rsi+18]
       lea       rdx,[rbp-20]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F66058]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L17
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       near ptr M00_L00
M00_L17:
       mov       rax,[rsi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdx,rax
       jmp       near ptr M00_L01
M00_L18:
       sub       rsp,28
       mov       rcx,[rbp-30]
       cmp       dword ptr [rcx+20],0
       jge       short M00_L19
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L19:
       cmp       qword ptr [rcx+10],0
       jne       short M00_L20
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M00_L30
M00_L20:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L22
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,ebx
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M00_L21
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,ebx
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-30]
       add       [rcx+18],ebx
       jmp       near ptr M00_L30
M00_L21:
       mov       rcx,[rbp-30]
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FE73D8]
       mov       rcx,[rbp-30]
       jmp       near ptr M00_L30
M00_L22:
       mov       rbx,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M00_L24
M00_L23:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L23
M00_L24:
       cmp       rbx,rcx
       je        near ptr M00_L29
       mov       rdx,[rcx+8]
       mov       r8d,[rdx+8]
       add       r8d,[rcx+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r10d,66666667
       mov       eax,r10d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       r8d,edx
       cmovg     r8d,edx
       sub       r8d,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],r8d
       jge       short M00_L27
       cmp       r8d,400
       jge       short M00_L25
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L26
M00_L25:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFCF5ECF210]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L26:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-30]
       lea       rcx,[rcx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L28
M00_L27:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L28:
       mov       rdx,[rbx+10]
       mov       rcx,[rbp-30]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       rcx,[rbp-30]
       mov       [rcx+1C],edx
M00_L29:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rcx+18],edx
M00_L30:
       mov       rax,1BE7C400240
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M00_L42
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       add       eax,[rcx+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M00_L47
       cmp       dword ptr [rcx+20],0
       jge       short M00_L31
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L31:
       cmp       qword ptr [rcx+10],0
       jne       short M00_L32
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M00_L43
M00_L32:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M00_L34
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,esi
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M00_L33
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,esi
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-30]
       add       [rcx+18],esi
       jmp       near ptr M00_L43
M00_L33:
       mov       rcx,[rbp-30]
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFCF5FE73D8]
       mov       rcx,[rbp-30]
       jmp       near ptr M00_L43
M00_L34:
       mov       rsi,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M00_L36
M00_L35:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M00_L35
M00_L36:
       cmp       rsi,rcx
       je        near ptr M00_L41
       mov       rdx,[rcx+8]
       mov       r8d,[rdx+8]
       add       r8d,[rcx+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r10d,66666667
       mov       eax,r10d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       r8d,edx
       cmovg     r8d,edx
       sub       r8d,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],r8d
       jge       short M00_L39
       cmp       r8d,400
       jge       short M00_L37
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M00_L38
M00_L37:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFCF5ECF210]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M00_L38:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-30]
       lea       rcx,[rcx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L40
M00_L39:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L40:
       mov       rdx,[rsi+10]
       mov       rcx,[rbp-30]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       rcx,[rbp-30]
       mov       [rcx+1C],edx
M00_L41:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [rcx+18],edx
       jmp       short M00_L43
M00_L42:
       mov       rdx,rcx
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       mov       rcx,[rbp-30]
       je        short M00_L47
M00_L43:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L45
       lea       rdx,[rbx+20]
       test      rdx,rdx
       jne       short M00_L44
       call      qword ptr [7FFCF5FE5F80]
       int       3
M00_L44:
       mov       rcx,rdx
       mov       rdx,[rbp-30]
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       mov       rcx,[rbp-30]
       je        short M00_L47
M00_L45:
       lea       rdx,[rbx+2C]
       mov       eax,1
       lock xadd [rdx],eax
       inc       eax
       cmp       eax,[rbx+28]
       jg        short M00_L46
       mov       rcx,[rbx+18]
       mov       rdx,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F661F0]
       jmp       short M00_L47
M00_L46:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L47:
       add       rsp,28
       ret
; Total bytes of code 1613
```
```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderSpanBenchmark.<PerformActionSpan>b__4_0(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       xor       edi,edi
       jmp       short M01_L01
M01_L00:
       inc       edi
M01_L01:
       mov       r8,[rsi+1A8]
       cmp       [r8+8],edi
       jle       near ptr M01_L05
       cmp       edi,[r8+8]
       jae       near ptr M01_L09
       mov       r8,[r8+rdi*8+10]
       cmp       [rbx],bl
       test      r8,r8
       je        short M01_L03
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M01_L03
       mov       rcx,[rbx+8]
       mov       eax,[rbx+18]
       lea       ebp,[rax+r8]
       cmp       ebp,[rcx+8]
       ja        short M01_L07
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       short M01_L04
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L02:
       mov       [rbx+18],ebp
M01_L03:
       mov       rcx,[rsi+1A8]
       mov       ecx,[rcx+8]
       dec       ecx
       cmp       ecx,edi
       jle       short M01_L00
       mov       ecx,[rbx+18]
       mov       edx,ecx
       mov       rax,[rbx+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       short M01_L08
       mov       edx,edx
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M01_L00
M01_L04:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       short M01_L02
       jmp       short M01_L06
M01_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L06:
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       short M01_L02
M01_L07:
       mov       rcx,rbx
       call      qword ptr [7FFCF5A7F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L03
M01_L08:
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFCF5A7F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M01_L00
M01_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 238
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M02_L07
       cmp       r8,40
       ja        short M02_L03
M02_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        near ptr M02_L06
M02_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L02:
       vzeroupper
       ret
M02_L03:
       cmp       r8,800
       ja        near ptr M02_L11
       cmp       r8,100
       jb        short M02_L04
       mov       r9,rcx
       and       r9,3F
       neg       r9
       add       r9,40
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rdx,r9
       add       rcx,r9
       sub       r8,r9
M02_L04:
       mov       r9,r8
       shr       r9,6
M02_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L05
       and       r8,3F
       cmp       r8,10
       ja        near ptr M02_L00
       jmp       near ptr M02_L01
M02_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M02_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M02_L01
M02_L07:
       test      r8b,18
       je        short M02_L08
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       near ptr M02_L02
M02_L08:
       test      r8b,4
       je        short M02_L09
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       near ptr M02_L02
M02_L09:
       test      r8,r8
       je        near ptr M02_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M02_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M02_L02
M02_L10:
       cmp       rcx,rdx
       jne       short M02_L11
       cmp       [rdx],dl
       jmp       near ptr M02_L02
M02_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF59066E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 355
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M03_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       rsi,rax
M03_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M03_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M03_L03
       cmp       [rdx+8],r8d
       jb        short M03_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M03_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M03_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L02:
       mov       rax,1FEFB410008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FE5F98]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rdi,rdx
       mov       esi,r8d
       mov       eax,[rbx+1C]
       mov       ecx,[rbx+18]
       add       eax,ecx
       add       eax,esi
       cmp       eax,[rbx+20]
       jg        near ptr M04_L06
       cmp       eax,esi
       jl        near ptr M04_L06
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jg        short M04_L01
M04_L00:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M04_L09
       cmp       edx,esi
       jl        near ptr M04_L09
       add       ecx,eax
       mov       edx,ecx
       mov       eax,1F40
       cmp       edx,1F40
       cmovg     edx,eax
       cmp       esi,edx
       mov       eax,edx
       cmovge    eax,esi
       add       ecx,eax
       cmp       ecx,eax
       jl        near ptr M04_L10
       cmp       eax,400
       jge       short M04_L03
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M04_L04
M04_L01:
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M04_L07
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M04_L08
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M04_L02:
       cmp       ebp,edx
       ja        near ptr M04_L12
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M04_L00
M04_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFCF5ECF210]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M04_L04:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,[rbx+18]
       mov       [r15+18],ecx
       mov       ecx,[rbx+1C]
       mov       [r15+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       [r15+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,ebp
       lea       rdx,[rdi+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M04_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M04_L05:
       cmp       esi,r8d
       ja        near ptr M04_L12
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M04_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE6088]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L07:
       test      ecx,ecx
       jne       short M04_L08
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M04_L02
M04_L08:
       call      qword ptr [7FFCF5A77198]
       int       3
M04_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5FE60E8]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M04_L05
M04_L12:
       call      qword ptr [7FFCF5D3D1A0]
       int       3
; Total bytes of code 626
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       mov       rcx,rbx
       mov       edx,1
       call      qword ptr [7FFD433E37E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M05_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       call      qword ptr [7FFD433C8FD8]
       int       3
; Total bytes of code 56
```
```assembly
; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+18]
       mov       rcx,rdi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFD433EEA60]; Precode of System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       jne       short M06_L01
       cmp       qword ptr [rdi+10],0
       je        short M06_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M06_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M06_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M07_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M07_L09
M07_L00:
       test      dl,4
       jne       near ptr M07_L11
M07_L01:
       test      dl,2
       jne       short M07_L04
M07_L02:
       test      dl,1
       je        short M07_L03
       mov       [rcx+rax*2],r8w
M07_L03:
       vzeroupper
       ret
M07_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M07_L02
M07_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M07_L07
M07_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M07_L06
M07_L07:
       test      al,20
       je        short M07_L08
       vmovups   [rcx+r10],ymm0
M07_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M07_L03
M07_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M07_L10:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       mov       [rcx+rax*2+8],r8w
       mov       [rcx+rax*2+0A],r8w
       mov       [rcx+rax*2+0C],r8w
       mov       [rcx+rax*2+0E],r8w
       add       rax,8
       cmp       rax,r10
       jb        short M07_L10
       jmp       near ptr M07_L00
M07_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M07_L01
; Total bytes of code 229
```
```assembly
; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r8d,ecx
       mov       ecx,10
       mov       r9d,50
       test      dl,dl
       cmovne    ecx,r9d
       mov       [rbp-3C],ecx
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-0B0]
       mov       edx,[rbp-0A4]
       mov       r8d,[rbp-0A8]
       mov       r9,[rbp-0B8]
       call      qword ptr [rax]
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-48]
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
; Total bytes of code 193
```
```assembly
; System.Array.Copy(System.Array, System.Array, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       test      rsi,rsi
       jne       short M09_L01
       xor       ebp,ebp
       xor       r14d,r14d
M09_L00:
       test      rbx,rbx
       jne       near ptr M09_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M09_L10
M09_L01:
       test      rbx,rbx
       jne       short M09_L04
       mov       rcx,7FFCF5FFBE1C
       call      CORINFO_HELP_COUNTPROFILE32
M09_L02:
       mov       rcx,7FFCF5FFBE24
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M09_L08
       xor       r14d,r14d
M09_L03:
       mov       rbp,rsi
       jmp       short M09_L00
M09_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M09_L05
       mov       rcx,7FFCF5FFBE18
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L02
M09_L05:
       cmp       dword ptr [r15+4],18
       je        short M09_L06
       mov       rcx,7FFCF5FFBE14
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L02
M09_L06:
       cmp       edi,[rsi+8]
       jbe       short M09_L07
       mov       rcx,7FFCF5FFBE10
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L02
M09_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M09_L13
       mov       rcx,7FFCF5FFBE0C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L02
M09_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M09_L03
M09_L09:
       mov       rcx,7FFCF5FFBE28
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M09_L12
       xor       r15d,r15d
M09_L10:
       mov       rcx,7FFCF5FFBE2C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F66E98]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M09_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M09_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M09_L10
M09_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M09_L15
       mov       rcx,7FFCF5FFBE08
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M09_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M09_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L11
M09_L14:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       jmp       qword ptr [7FFCF5ECEC28]
M09_L15:
       mov       rcx,7FFCF5FFBE20
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M09_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M09_L11
M09_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M09_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rsi,[rbx+8]
       mov       eax,[rsi+8]
       mov       r8d,[rbx+1C]
       add       eax,r8d
       cmp       eax,[rcx+0C]
       jg        near ptr M10_L10
       cmp       dword ptr [rbx+20],0
       jl        near ptr M10_L11
       cmp       qword ptr [rbx+10],0
       je        near ptr M10_L08
       mov       eax,r8d
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M10_L07
       mov       rdi,rbx
       test      r8d,r8d
       jle       short M10_L01
M10_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M10_L00
M10_L01:
       cmp       rdi,rbx
       je        near ptr M10_L06
       add       r8d,[rsi+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       ecx,66666667
       mov       eax,ecx
       imul      edx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,1
       add       ecx,edx
       mov       edx,[rsi+8]
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       r8d,ecx
       cmovg     r8d,ecx
       mov       ecx,r8d
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M10_L02
       cmp       ecx,400
       jge       short M10_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M10_L04
M10_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M10_L05
M10_L03:
       xor       edx,edx
       call      qword ptr [7FFCF5ECF210]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M10_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M10_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M10_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M10_L09
M10_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rsi+8]
       cmp       rcx,r8
       ja        near ptr M10_L12
       mov       edx,edx
       lea       rcx,[rsi+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M10_L09
M10_L08:
       xor       eax,eax
       mov       [rbx+18],rax
M10_L09:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M10_L10:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M10_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE60D0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M10_L12:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFCF5FE73D8]
       jmp       short M10_L09
; Total bytes of code 431
```

