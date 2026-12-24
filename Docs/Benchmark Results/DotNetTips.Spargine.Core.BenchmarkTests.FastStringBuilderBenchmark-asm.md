## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.Format_ForComparison()
       push      rsi
       push      rbx
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       dword ptr [rsi+20],7FFFFFFF
       mov       rcx,offset MT_System.Char[]
       mov       edx,10
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[rsi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       r9,[rbx+1A8]
       test      r9,r9
       je        short M00_L01
       lea       rcx,[r9+10]
       mov       r9d,[r9+8]
M00_L00:
       mov       [rsp+20],rcx
       mov       [rsp+28],r9d
       lea       r9,[rsp+20]
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,2C060D91448
       call      qword ptr [7FFCF5F572D0]; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.String, System.ReadOnlySpan`1<System.Object>)
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5B02200]; System.Text.StringBuilder.ToString()
       mov       [rsp+30],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+30]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M00_L01:
       xor       ecx,ecx
       xor       r9d,r9d
       jmp       short M00_L00
; Total bytes of code 196
```
```assembly
; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.String, System.ReadOnlySpan`1<System.Object>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0C8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       mov       rbx,rcx
       mov       rdi,rdx
       mov       rsi,r8
       mov       rbp,[r9]
       mov       r14d,[r9+8]
       test      rsi,rsi
       je        near ptr M01_L37
       test      rdi,rdi
       jne       near ptr M01_L38
       xor       edx,edx
M01_L00:
       mov       rcx,offset MT_System.ICustomFormatter
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       mov       r15,rax
       xor       r13d,r13d
M01_L01:
       mov       r12d,[rsi+8]
       cmp       r12d,r13d
       jbe       near ptr M01_L36
       mov       r8d,r13d
       lea       rax,[rsi+r8*2+0C]
       mov       [rsp+50],rax
       mov       r10d,r12d
       sub       r10d,r13d
       mov       [rsp+0B4],r10d
       mov       r8d,7D
       mov       edx,7B
       mov       rcx,rax
       mov       r9d,r10d
       call      qword ptr [7FFCF5B3C630]; System.PackedSpanHelpers.IndexOfAny[[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.PackedSpanHelpers+NopTransform, System.Private.CoreLib]](Int16 ByRef, Int16, Int16, Int32)
       mov       [rsp+0B0],eax
       test      eax,eax
       jl        near ptr M01_L81
       mov       r10d,[rsp+0B4]
       cmp       eax,r10d
       ja        near ptr M01_L92
       test      eax,eax
       je        short M01_L03
       mov       r8,[rbx+8]
       mov       r10d,[rbx+18]
       mov       r9d,r10d
       mov       [rsp+0AC],r9d
       lea       ecx,[r9+rax]
       cmp       ecx,[r8+8]
       ja        short M01_L05
       movsxd    rcx,r9d
       lea       rcx,[r8+rcx*2+10]
       cmp       eax,2
       jle       near ptr M01_L39
       mov       r8d,eax
       add       r8,r8
       mov       rdx,[rsp+50]
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L02:
       mov       eax,[rsp+0B0]
       mov       r9d,eax
       add       r9d,[rsp+0AC]
       mov       [rbx+18],r9d
M01_L03:
       add       r13d,eax
       cmp       r13d,r12d
       jae       near ptr M01_L96
       mov       ecx,r13d
       movzx     ecx,word ptr [rsi+rcx*2+0C]
       inc       r13d
       cmp       r12d,r13d
       ja        near ptr M01_L15
M01_L04:
       mov       ecx,r13d
       mov       edx,4C
       call      qword ptr [7FFCF5F5FC48]
       int       3
M01_L05:
       mov       r8d,r10d
       add       r8d,[rbx+1C]
       add       r8d,eax
       cmp       r8d,[rbx+20]
       jg        near ptr M01_L82
       cmp       r8d,eax
       jl        near ptr M01_L82
       mov       r8,[rbx+8]
       mov       r9d,[r8+8]
       sub       r9d,r10d
       mov       [rsp+0A8],r9d
       test      r9d,r9d
       jle       short M01_L07
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M01_L41
       cmp       [r8+8],r10d
       jb        near ptr M01_L92
       mov       ecx,r10d
       lea       rcx,[r8+rcx*2+10]
       mov       r8d,[r8+8]
       sub       r8d,r10d
M01_L06:
       cmp       r9d,r8d
       ja        near ptr M01_L95
       mov       r8d,r9d
       add       r8,r8
       mov       rdx,[rsp+50]
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       mov       r9d,[rsp+0A8]
M01_L07:
       mov       eax,[rsp+0B0]
       mov       r8d,eax
       sub       r8d,r9d
       mov       [rsp+0A4],r8d
       mov       ecx,[rbx+1C]
       lea       edx,[r8+rcx]
       mov       r10d,[rbx+18]
       add       edx,r10d
       cmp       edx,[rbx+20]
       jg        near ptr M01_L83
       cmp       edx,r8d
       jl        near ptr M01_L83
       add       ecx,r10d
       mov       edx,ecx
       cmp       edx,1F40
       jg        short M01_L10
M01_L08:
       cmp       r8d,edx
       jl        short M01_L11
       mov       r10d,r8d
M01_L09:
       add       ecx,r10d
       cmp       ecx,r10d
       jl        near ptr M01_L84
       cmp       r10d,400
       jge       short M01_L12
       movsxd    rdx,r10d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       jmp       short M01_L13
M01_L10:
       mov       edx,1F40
       jmp       short M01_L08
M01_L11:
       mov       r10d,edx
       jmp       short M01_L09
M01_L12:
       mov       ecx,r10d
       xor       edx,edx
       call      qword ptr [7FFCF5ED7510]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       [rsp+40],rax
M01_L13:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+48],rax
       mov       ecx,[rbx+18]
       mov       [rax+18],ecx
       mov       ecx,[rbx+1C]
       mov       [rax+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       mov       rax,[rsp+48]
       lea       rcx,[rax+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       rax,[rsp+48]
       mov       [rax+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,dword ptr [rsp+0A8]
       mov       rax,[rsp+50]
       lea       rdx,[rax+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M01_L42
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M01_L14:
       mov       eax,[rsp+0A4]
       cmp       eax,r8d
       ja        near ptr M01_L95
       mov       r8d,eax
       add       r8,r8
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rsp+0A4]
       mov       [rbx+18],ecx
       mov       eax,[rsp+0B0]
       jmp       near ptr M01_L03
M01_L15:
       mov       eax,r13d
       movzx     edx,word ptr [rsi+rax*2+0C]
       cmp       ecx,edx
       je        near ptr M01_L43
       cmp       ecx,7B
       jne       near ptr M01_L85
       xor       eax,eax
       xor       r8d,r8d
       xor       r10d,r10d
       xor       r9d,r9d
       add       edx,0FFFFFFD0
       cmp       edx,0A
       jae       near ptr M01_L86
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       ecx,r13d
       movzx     ecx,word ptr [rsi+rcx*2+0C]
       mov       r11d,ecx
       cmp       r11d,7D
       jne       near ptr M01_L44
M01_L16:
       inc       r13d
       xor       r12d,r12d
       xor       r11d,r11d
       cmp       edx,r14d
       jae       near ptr M01_L89
       mov       ecx,edx
       mov       rdx,[rbp+rcx*8]
       mov       [rsp+58],rdx
       test      r15,r15
       jne       near ptr M01_L57
M01_L17:
       test      r12,r12
       jne       near ptr M01_L24
       mov       [rsp+0C0],eax
       test      eax,eax
       jne       short M01_L18
       mov       [rsp+0C4],r8d
       test      r8d,r8d
       mov       r8d,[rsp+0C4]
       jne       near ptr M01_L60
M01_L18:
       mov       rdx,[rsp+58]
       mov       rcx,rdx
       test      rcx,rcx
       je        short M01_L19
       mov       r12,offset MT_System.String
       cmp       [rcx],r12
       jne       near ptr M01_L59
       xor       ecx,ecx
M01_L19:
       test      rcx,rcx
       jne       near ptr M01_L62
M01_L20:
       mov       r12,rdx
       test      r12,r12
       je        short M01_L21
       mov       rcx,offset MT_System.String
       cmp       [r12],rcx
       jne       near ptr M01_L69
       xor       r12d,r12d
M01_L21:
       test      r12,r12
       jne       near ptr M01_L70
       test      rdx,rdx
       je        near ptr M01_L73
       mov       rcx,offset MT_System.String
       cmp       [rdx],rcx
       jne       near ptr M01_L74
M01_L22:
       mov       r12,rdx
M01_L23:
       test      r12,r12
       je        near ptr M01_L75
       mov       eax,[rsp+0C0]
M01_L24:
       mov       r10d,[r12+8]
       mov       [rsp+68],r10d
       mov       [rsp+0C4],r8d
       cmp       r10d,r8d
       jl        near ptr M01_L79
       add       r12,0C
       mov       eax,r10d
       test      eax,eax
       je        near ptr M01_L01
       mov       r8,[rbx+8]
       mov       r10d,[rbx+18]
       mov       ecx,r10d
       lea       r9d,[rcx+rax]
       mov       [rsp+6C],r9d
       cmp       r9d,[r8+8]
       ja        short M01_L26
       movsxd    rcx,ecx
       lea       rcx,[r8+rcx*2+10]
       cmp       eax,2
       jle       near ptr M01_L76
       mov       r8d,eax
       add       r8,r8
       mov       rdx,r12
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L25:
       mov       r9d,[rsp+6C]
       mov       [rbx+18],r9d
       jmp       near ptr M01_L01
M01_L26:
       mov       r8d,r10d
       add       r8d,[rbx+1C]
       add       r8d,eax
       cmp       r8d,[rbx+20]
       jg        near ptr M01_L91
       mov       [rsp+0A0],eax
       cmp       r8d,eax
       jl        near ptr M01_L91
       mov       r8,[rbx+8]
       mov       r9d,[r8+8]
       sub       r9d,r10d
       mov       [rsp+9C],r9d
       test      r9d,r9d
       jle       short M01_L28
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M01_L77
       cmp       [r8+8],r10d
       jb        near ptr M01_L92
       mov       ecx,r10d
       lea       rcx,[r8+rcx*2+10]
       mov       r8d,[r8+8]
       sub       r8d,r10d
M01_L27:
       cmp       r9d,r8d
       ja        near ptr M01_L95
       mov       r8d,r9d
       add       r8,r8
       mov       rdx,r12
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       mov       r9d,[rsp+9C]
M01_L28:
       mov       eax,[rsp+0A0]
       sub       eax,r9d
       mov       [rsp+98],eax
       mov       ecx,[rbx+1C]
       lea       edx,[rax+rcx]
       mov       r8d,[rbx+18]
       add       edx,r8d
       cmp       edx,[rbx+20]
       jg        near ptr M01_L93
       cmp       edx,eax
       jl        near ptr M01_L93
       add       ecx,r8d
       mov       edx,ecx
       cmp       edx,1F40
       jg        short M01_L31
M01_L29:
       cmp       eax,edx
       jl        short M01_L32
       mov       r8d,eax
M01_L30:
       add       ecx,r8d
       cmp       ecx,r8d
       jl        near ptr M01_L94
       cmp       r8d,400
       jge       short M01_L33
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       jmp       short M01_L34
M01_L31:
       mov       edx,1F40
       jmp       short M01_L29
M01_L32:
       mov       r8d,edx
       jmp       short M01_L30
M01_L33:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFCF5ED7510]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       [rsp+30],rax
M01_L34:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       ecx,[rbx+18]
       mov       [rax+18],ecx
       mov       ecx,[rbx+1C]
       mov       [rax+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       mov       rax,[rsp+38]
       lea       rcx,[rax+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       rax,[rsp+38]
       mov       [rax+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,[rsp+30]
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,dword ptr [rsp+9C]
       lea       rdx,[r12+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M01_L78
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M01_L35:
       mov       r12d,[rsp+98]
       cmp       r12d,r8d
       ja        near ptr M01_L95
       mov       r8d,r12d
       add       r8,r8
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],r12d
       jmp       near ptr M01_L01
M01_L36:
       mov       rax,rbx
       add       rsp,0C8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L37:
       mov       ecx,3B9
       mov       rdx,7FFCF5854000
       call      qword ptr [7FFCF5B37798]
       mov       rcx,rax
       call      qword ptr [7FFCF5F5FBD0]
       int       3
M01_L38:
       mov       rcx,rdi
       mov       r11,7FFCF5860A08
       mov       rdx,2C060D914B8
       call      qword ptr [r11]
       mov       rdx,rax
       jmp       near ptr M01_L00
M01_L39:
       mov       r10,[rsp+50]
       movzx     r8d,word ptr [r10]
       mov       [rcx],r8w
       cmp       eax,2
       jne       short M01_L40
       movzx     r8d,word ptr [r10+2]
       mov       [rcx+2],r8w
       jmp       near ptr M01_L02
M01_L40:
       jmp       near ptr M01_L02
M01_L41:
       test      r10d,r10d
       jne       near ptr M01_L92
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M01_L06
M01_L42:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M01_L14
M01_L43:
       mov       rcx,rbx
       call      qword ptr [7FFCF5A8F180]; System.Text.StringBuilder.Append(Char)
       inc       r13d
       jmp       near ptr M01_L01
M01_L44:
       lea       ecx,[r11-30]
       cmp       ecx,9
       ja        short M01_L47
       jmp       short M01_L46
M01_L45:
       lea       edx,[rdx+rdx*4]
       lea       edx,[r11+rdx*2-30]
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       jmp       short M01_L44
M01_L46:
       cmp       edx,0F4240
       jl        short M01_L45
M01_L47:
       cmp       r11d,20
       jne       short M01_L48
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       jmp       short M01_L47
M01_L48:
       cmp       r11d,2C
       jne       near ptr M01_L54
M01_L49:
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       cmp       r11d,20
       je        short M01_L49
       cmp       r11d,2D
       jne       short M01_L50
       mov       dword ptr [rsp+0C0],1
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       mov       eax,[rsp+0C0]
M01_L50:
       lea       r8d,[r11-30]
       cmp       r8d,0A
       jae       near ptr M01_L86
       inc       r13d
       cmp       r12d,r13d
       ja        short M01_L52
       jmp       near ptr M01_L04
M01_L51:
       lea       r8d,[r8+r8*4]
       lea       r8d,[r11+r8*2-30]
       mov       [rsp+0C4],r8d
       inc       r13d
       cmp       r12d,r13d
       mov       r8d,[rsp+0C4]
       jbe       near ptr M01_L04
M01_L52:
       cmp       r13d,r12d
       jae       near ptr M01_L96
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       lea       ecx,[r11-30]
       cmp       ecx,9
       ja        short M01_L53
       cmp       r8d,0F4240
       jl        short M01_L51
M01_L53:
       cmp       r11d,20
       jne       short M01_L54
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       jmp       short M01_L53
M01_L54:
       cmp       r11d,7D
       je        near ptr M01_L16
       cmp       r11d,3A
       jne       near ptr M01_L87
       mov       r10d,r13d
M01_L55:
       inc       r13d
       cmp       r12d,r13d
       jbe       near ptr M01_L04
       mov       r11d,r13d
       movzx     r11d,word ptr [rsi+r11*2+0C]
       cmp       r11d,7D
       je        short M01_L56
       cmp       r11d,7B
       jne       short M01_L55
       jmp       near ptr M01_L87
M01_L56:
       inc       r10d
       mov       r9d,r13d
       sub       r9d,r10d
       mov       ecx,r10d
       mov       r11d,r9d
       add       rcx,r11
       mov       r11d,r12d
       cmp       rcx,r11
       ja        near ptr M01_L88
       mov       ecx,r10d
       lea       r10,[rsi+rcx*2+0C]
       mov       r12,r10
       mov       r10d,r9d
       mov       r9d,r10d
       mov       r10,r12
       jmp       near ptr M01_L16
M01_L57:
       test      r9d,r9d
       mov       [rsp+0C4],r8d
       mov       [rsp+0C0],eax
       je        near ptr M01_L61
       mov       [rsp+28],r10
       mov       [rsp+80],r10
       mov       [rsp+94],r9d
       mov       [rsp+88],r9d
       lea       rcx,[rsp+80]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       r12,rax
       mov       r11,r12
M01_L58:
       mov       rcx,r15
       mov       r9,rdi
       mov       [rsp+60],r11
       mov       rdx,r11
       mov       r8,[rsp+58]
       mov       r11,7FFCF5860A20
       call      qword ptr [r11]
       mov       r12,rax
       mov       eax,[rsp+0C0]
       mov       r8d,[rsp+0C4]
       mov       r9d,[rsp+94]
       mov       r10,[rsp+28]
       mov       r11,[rsp+60]
       jmp       near ptr M01_L17
M01_L59:
       mov       [rsp+0C4],r8d
       mov       [rsp+94],r9d
       mov       [rsp+28],r10
       mov       [rsp+60],r11
       mov       rcx,offset MT_System.ISpanFormattable
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rcx,rax
       mov       rdx,[rsp+58]
       mov       r8d,[rsp+0C4]
       mov       r9d,[rsp+94]
       mov       r10,[rsp+28]
       mov       r11,[rsp+60]
       jmp       near ptr M01_L19
M01_L60:
       mov       rdx,[rsp+58]
       jmp       near ptr M01_L20
M01_L61:
       mov       [rsp+94],r9d
       mov       [rsp+28],r10
       jmp       near ptr M01_L58
M01_L62:
       mov       [rsp+28],r10
       mov       [rsp+60],r11
       mov       r12,[rbx+8]
       mov       r11d,[rbx+18]
       mov       r10,[rbx+8]
       mov       r10d,[r10+8]
       sub       r10d,[rbx+18]
       test      r12,r12
       jne       short M01_L63
       or        r11d,r10d
       jne       near ptr M01_L92
       xor       r11d,r11d
       xor       r10d,r10d
       mov       [rsp+0C4],r8d
       jmp       short M01_L64
M01_L63:
       mov       [rsp+94],r9d
       mov       r9d,r11d
       mov       eax,r10d
       add       r9,rax
       mov       eax,[r12+8]
       cmp       r9,rax
       ja        near ptr M01_L92
       mov       r11d,r11d
       lea       r9,[r12+r11*2+10]
       mov       [rsp+0C4],r8d
       mov       r11,r9
       mov       r9d,[rsp+94]
M01_L64:
       mov       [rsp+70],r11
       mov       [rsp+78],r10d
       mov       r12,[rsp+28]
       mov       [rsp+80],r12
       mov       [rsp+94],r9d
       mov       [rsp+88],r9d
       mov       [rsp+20],rdi
       lea       rdx,[rsp+70]
       lea       r9,[rsp+80]
       lea       r8,[rsp+0B8]
       mov       r11,7FFCF5860A18
       call      qword ptr [r11]
       test      eax,eax
       mov       rdx,[rsp+58]
       mov       r9d,[rsp+94]
       mov       r10,[rsp+28]
       mov       r11,[rsp+60]
       je        short M01_L65
       mov       r8d,[rsp+0B8]
       mov       rcx,[rbx+8]
       mov       edx,[rbx+18]
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       sub       eax,[rbx+18]
       test      rcx,rcx
       jne       short M01_L67
       or        edx,eax
       je        short M01_L66
       jmp       near ptr M01_L92
M01_L65:
       mov       r8d,[rsp+0C4]
       jmp       near ptr M01_L20
M01_L66:
       xor       eax,eax
       jmp       short M01_L68
M01_L67:
       mov       edx,edx
       mov       r10d,eax
       add       rdx,r10
       mov       ecx,[rcx+8]
       cmp       rdx,rcx
       ja        near ptr M01_L92
M01_L68:
       cmp       r8d,eax
       ja        near ptr M01_L90
       mov       r8d,[rsp+0B8]
       add       [rbx+18],r8d
       cmp       dword ptr [rsp+0C0],0
       je        near ptr M01_L01
       mov       r12d,[rsp+0C4]
       cmp       r12d,[rsp+0B8]
       jle       near ptr M01_L01
       mov       r8d,r12d
       sub       r8d,[rsp+0B8]
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFCF5F5FC30]
       jmp       near ptr M01_L01
M01_L69:
       mov       [rsp+0C4],r8d
       mov       [rsp+94],r9d
       mov       [rsp+28],r10
       mov       [rsp+60],r11
       mov       rcx,offset MT_System.IFormattable
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       r12,rax
       mov       rdx,[rsp+58]
       mov       r8d,[rsp+0C4]
       mov       r9d,[rsp+94]
       mov       r10,[rsp+28]
       mov       r11,[rsp+60]
       jmp       near ptr M01_L21
M01_L70:
       test      r9d,r9d
       je        short M01_L72
       test      r11,r11
       mov       [rsp+0C4],r8d
       jne       short M01_L71
       mov       [rsp+80],r10
       mov       [rsp+88],r9d
       lea       rcx,[rsp+80]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rdx,rax
       mov       r11,rdx
M01_L71:
       mov       rcx,r12
       mov       r8,rdi
       mov       rdx,r11
       mov       r11,7FFCF5860A10
       call      qword ptr [r11]
       mov       r12,rax
       mov       r8d,[rsp+0C4]
       jmp       near ptr M01_L23
M01_L72:
       mov       [rsp+0C4],r8d
       jmp       short M01_L71
M01_L73:
       xor       r12d,r12d
       jmp       near ptr M01_L23
M01_L74:
       mov       [rsp+0C4],r8d
       mov       rcx,rdx
       mov       rdx,[rdx]
       mov       rdx,[rdx+40]
       call      qword ptr [rdx+8]
       mov       rdx,rax
       mov       r8d,[rsp+0C4]
       jmp       near ptr M01_L22
M01_L75:
       mov       r12,2C060D80008
       mov       eax,[rsp+0C0]
       jmp       near ptr M01_L24
M01_L76:
       movzx     r8d,word ptr [r12]
       mov       [rcx],r8w
       cmp       eax,2
       jne       near ptr M01_L25
       movzx     eax,word ptr [r12+2]
       mov       [rcx+2],ax
       jmp       near ptr M01_L25
M01_L77:
       test      r10d,r10d
       jne       near ptr M01_L92
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M01_L27
M01_L78:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M01_L35
M01_L79:
       test      eax,eax
       je        short M01_L80
       mov       rcx,rbx
       mov       rdx,r12
       call      qword ptr [7FFCF5A8F228]; System.Text.StringBuilder.Append(System.String)
       mov       r12d,[rsp+0C4]
       mov       r8d,r12d
       sub       r8d,[rsp+68]
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFCF5F5FC30]
       jmp       near ptr M01_L01
M01_L80:
       mov       r8d,[rsp+0C4]
       sub       r8d,r10d
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFCF5F5FC30]
       mov       rcx,rbx
       mov       rdx,r12
       call      qword ptr [7FFCF5A8F228]; System.Text.StringBuilder.Append(System.String)
       jmp       near ptr M01_L01
M01_L81:
       mov       rsi,[rsp+50]
       mov       [rsp+80],rsi
       mov       esi,[rsp+0B4]
       mov       [rsp+88],esi
       lea       rdx,[rsp+80]
       mov       rcx,rbx
       call      qword ptr [7FFCF5EDF498]; System.Text.StringBuilder.Append(System.ReadOnlySpan`1<Char>)
       jmp       near ptr M01_L36
M01_L82:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5854000
       call      qword ptr [7FFCF5B37798]
       mov       rsi,rax
       call      qword ptr [7FFCF5F5F900]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B3DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L83:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5854000
       call      qword ptr [7FFCF5B37798]
       mov       rsi,rax
       call      qword ptr [7FFCF5F5F948]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B3DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L84:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,r13
       call      qword ptr [7FFCF5F5F960]
       mov       rcx,r13
       call      CORINFO_HELP_THROW
       int       3
M01_L85:
       mov       ecx,r13d
       mov       edx,4B
       call      qword ptr [7FFCF5F5FC48]
       int       3
M01_L86:
       mov       ecx,r13d
       mov       edx,4D
       call      qword ptr [7FFCF5F5FC48]
       int       3
M01_L87:
       mov       ecx,r13d
       mov       edx,4C
       call      qword ptr [7FFCF5F5FC48]
       int       3
M01_L88:
       mov       ecx,21
       call      qword ptr [7FFCF5B378D0]
       int       3
M01_L89:
       call      qword ptr [7FFCF5F5FC60]
       int       3
M01_L90:
       call      qword ptr [7FFCF5F5FC78]
       int       3
M01_L91:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5854000
       call      qword ptr [7FFCF5B37798]
       mov       rsi,rax
       call      qword ptr [7FFCF5F5F900]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B3DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L92:
       call      qword ptr [7FFCF5A87198]
       int       3
M01_L93:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5854000
       call      qword ptr [7FFCF5B37798]
       mov       rsi,rax
       call      qword ptr [7FFCF5F5F948]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B3DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L94:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,r13
       call      qword ptr [7FFCF5F5F960]
       mov       rcx,r13
       call      CORINFO_HELP_THROW
       int       3
M01_L95:
       call      qword ptr [7FFCF5D4D1A0]
       int       3
M01_L96:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 3791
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
       call      qword ptr [7FFCF5915818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,2C060D80008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5854000
       call      qword ptr [7FFCF5B37798]
       mov       rbx,rax
       call      qword ptr [7FFCF5F5FE28]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B3DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.FormatCurrentCultureInlineArgument()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0C0]
       xor       eax,eax
       mov       [rbp-78],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       rcx,offset MT_System.Double
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,40934A0000000000
       mov       [rax+8],rcx
       mov       [rbp-40],rax
       mov       rcx,17DB2000240
       mov       rbx,[rcx]
       mov       rcx,[rbx+20]
       mov       [rbp-48],rcx
       cmp       qword ptr [rbp-48],0
       je        near ptr M00_L18
       lea       rcx,[rbx+20]
       mov       r8,[rbp-48]
       test      rcx,rcx
       je        near ptr M00_L17
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-48]
       jne       near ptr M00_L18
M00_L00:
       mov       rbx,[rbp-48]
M00_L01:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rbx+1C]
       cmp       ecx,0D
       jl        near ptr M00_L20
M00_L02:
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbp-70],rbx
       mov       rcx,17DB2000258
       mov       rbx,[rcx]
       mov       rcx,17DB2000248
       mov       rsi,[rcx]
       test      rbx,rbx
       je        near ptr M00_L21
M00_L03:
       mov       rdi,[rsi+8]
       mov       rcx,[rdi+8]
       cmp       byte ptr [rsi+19],0
       je        near ptr M00_L22
       mov       rcx,1BE30F01454
       mov       edx,9CFEAD8
       mov       r11d,919E3D57
       mov       eax,3
M00_L04:
       add       edx,[rcx]
       mov       r8d,[rcx+4]
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       add       r8d,edx
       mov       edx,r11d
       xor       edx,r8d
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       rol       edx,13
       mov       r11d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,edx
       mov       edx,r11d
       mov       r11d,r8d
       jne       short M00_L04
       mov       ecx,[rcx-2]
       shr       ecx,8
       or        ecx,80000000
       shr       ecx,8
       add       ecx,edx
       mov       edx,r11d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r14d,ecx
       rol       r14d,14
       add       r14d,edx
       rol       edx,9
       xor       edx,r14d
       rol       r14d,1B
       add       r14d,edx
       mov       r15d,edx
       rol       r15d,13
       xor       r14d,r15d
M00_L05:
       mov       r15,[rdi+8]
       mov       r8,[rdi+10]
       mov       edx,r14d
       imul      rdx,[rdi+28]
       shr       rdx,20
       inc       rdx
       mov       ecx,[r8+8]
       imul      rdx,rcx
       shr       rdx,20
       cmp       edx,[r8+8]
       jae       near ptr M00_L32
       mov       edx,edx
       mov       r13,[r8+rdx*8+10]
       test      r13,r13
       je        near ptr M00_L31
       test      r15,r15
       je        near ptr M00_L15
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r15],r8
       jne       near ptr M00_L15
M00_L06:
       cmp       r14d,[r13+20]
       jne       near ptr M00_L26
       mov       rdx,[r13+8]
       mov       r8,1BE30F01448
       cmp       rdx,r8
       jne       near ptr M00_L23
       mov       r12d,1
M00_L07:
       test      r12d,r12d
       je        near ptr M00_L26
M00_L08:
       mov       rdx,[r13+10]
       mov       [rbp-50],rdx
M00_L09:
       mov       rbx,[rbp-50]
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       short M00_L12
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M00_L12
M00_L10:
       mov       rdx,[rax+10]
       test      rdx,rdx
       jne       short M00_L11
       mov       rdx,17D9C000110
       mov       rdx,[rdx]
       test      rdx,rdx
       jne       short M00_L11
       mov       rdx,17D9C0000F0
       mov       rdx,[rdx]
       test      rdx,rdx
       je        short M00_L13
M00_L11:
       lea       r9,[rbp-40]
       mov       [rbp-68],r9
       mov       dword ptr [rbp-60],1
       lea       r9,[rbp-68]
       mov       r8,rbx
       mov       rcx,[rbp-70]
       call      qword ptr [7FFCF5F5EF58]; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AE2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-78],rax
       jmp       short M00_L14
M00_L12:
       mov       ecx,2
       call      qword ptr [7FFCF5FD5D40]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M00_L10
M00_L13:
       call      qword ptr [7FFCF5B15E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       mov       rdx,rax
       jmp       short M00_L11
M00_L14:
       call      M00_L33
       nop
       mov       rcx,[rbp-78]
       mov       [rbp-58],rcx
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       lea       r8,[rbp-58]
       mov       rdx,7FFCF5FC7F40
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F5F2E8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,88
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L15:
       cmp       r14d,[r13+20]
       jne       near ptr M00_L30
       mov       rdx,[r13+8]
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r15],r8
       jne       near ptr M00_L27
       mov       r8,1BE30F01448
       cmp       rdx,r8
       jne       near ptr M00_L28
       mov       r12d,1
M00_L16:
       test      r12d,r12d
       je        near ptr M00_L30
       jmp       near ptr M00_L08
M00_L17:
       call      qword ptr [7FFCF5FD62F8]
       int       3
M00_L18:
       mov       rcx,[rbx+18]
       lea       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F55770]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L19
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       near ptr M00_L00
M00_L19:
       mov       rax,[rbx+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbx,rax
       jmp       near ptr M00_L01
M00_L20:
       mov       rcx,rbx
       mov       edx,0D
       call      qword ptr [7FFCF5FD66D0]
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,offset MT_System.Func<System.String, System.Text.CompositeFormat>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,17DB2000250
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       call      qword ptr [7FFCF58F6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,17DB2000258
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L22:
       mov       rdx,1BE30F01448
       mov       r11,7FFCF5840A20
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L05
M00_L23:
       test      rdx,rdx
       je        short M00_L24
       cmp       dword ptr [rdx+8],0D
       je        short M00_L25
M00_L24:
       xor       r12d,r12d
       jmp       near ptr M00_L07
M00_L25:
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,1BE30F01454
       call      qword ptr [7FFCF58FFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r12d,eax
       jmp       near ptr M00_L07
M00_L26:
       mov       r13,[r13+18]
       test      r13,r13
       jne       near ptr M00_L06
       jmp       short M00_L31
M00_L27:
       mov       rcx,r15
       mov       r8,1BE30F01448
       mov       r11,7FFCF5840A28
       call      qword ptr [r11]
       mov       r12d,eax
       jmp       near ptr M00_L16
M00_L28:
       test      rdx,rdx
       je        short M00_L29
       cmp       dword ptr [rdx+8],0D
       jne       short M00_L29
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,1BE30F01454
       call      qword ptr [7FFCF58FFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r12d,eax
       jmp       near ptr M00_L16
M00_L29:
       xor       r12d,r12d
       jmp       near ptr M00_L16
M00_L30:
       mov       r13,[r13+18]
       test      r13,r13
       jne       near ptr M00_L15
M00_L31:
       xor       edx,edx
       mov       [rbp-50],rdx
       mov       rdx,1BE30F01448
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       dword ptr [rsp+30],1
       lea       r9,[rbp-50]
       mov       [rsp+38],r9
       mov       [rsp+20],rax
       mov       r9d,r14d
       shl       r9,20
       or        r9,1
       mov       rdx,rdi
       mov       r8,1BE30F01448
       mov       rcx,rsi
       call      qword ptr [7FFCF5C7C7C8]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       jmp       near ptr M00_L09
M00_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L33:
       sub       rsp,48
       mov       rdx,[rbp-70]
       cmp       dword ptr [rdx+20],0
       jge       short M00_L34
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD64F0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L34:
       cmp       qword ptr [rdx+10],0
       jne       short M00_L35
       xor       ecx,ecx
       mov       [rdx+18],rcx
       jmp       near ptr M00_L45
M00_L35:
       mov       eax,[rdx+1C]
       add       eax,[rdx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L37
       mov       rcx,[rdx+8]
       mov       r8d,[rdx+18]
       mov       eax,r8d
       mov       r10d,ebx
       add       rax,r10
       mov       r10d,[rcx+8]
       cmp       rax,r10
       ja        short M00_L36
       mov       r8d,r8d
       lea       rcx,[rcx+r8*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFCF5D2C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rdx,[rbp-70]
       add       [rdx+18],ebx
       jmp       near ptr M00_L45
M00_L36:
       mov       rdx,[rbp-70]
       mov       rcx,rdx
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FD68F8]
       mov       rdx,[rbp-70]
       jmp       near ptr M00_L45
M00_L37:
       mov       rbx,rdx
       cmp       dword ptr [rdx+1C],0
       jle       short M00_L39
M00_L38:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L38
M00_L39:
       cmp       rbx,rdx
       je        near ptr M00_L44
       mov       rcx,[rdx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdx+1C]
       lea       eax,[rax+rax*2]
       add       eax,eax
       mov       r8d,66666667
       imul      r8d
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbp-70]
       mov       r8,[rax+8]
       mov       r8d,[r8+8]
       cmp       edx,r8d
       cmovl     edx,r8d
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L42
       cmp       ecx,400
       jge       short M00_L40
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L41
M00_L40:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L41:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rax,[rbp-70]
       lea       rcx,[rax+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L43
M00_L42:
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L43:
       mov       rdx,[rbx+10]
       mov       rax,[rbp-70]
       lea       rcx,[rax+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       rax,[rbp-70]
       mov       [rax+1C],edx
       mov       rdx,rax
M00_L44:
       mov       ecx,[rbx+1C]
       neg       ecx
       mov       [rdx+18],ecx
M00_L45:
       mov       rcx,17DB2000240
       mov       rbx,[rcx]
       mov       rsi,[rbx+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rcx
       jne       short M00_L46
       mov       rcx,[rdx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdx+1C]
       mov       rax,[rsi+8]
       cmp       ecx,[rax+0C]
       jg        short M00_L51
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFCF5F558F0]; System.Text.StringBuilder.set_Length(Int32)
       jmp       short M00_L47
M00_L46:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L51
M00_L47:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L49
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M00_L48
       call      qword ptr [7FFCF5FD62F8]
       int       3
M00_L48:
       mov       rdx,[rbp-70]
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       je        short M00_L51
M00_L49:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M00_L50
       mov       rcx,[rbx+18]
       mov       rdx,[rbp-70]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F55938]
       jmp       short M00_L51
M00_L50:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L51:
       add       rsp,48
       ret
; Total bytes of code 1920
```
```assembly
; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-20],rax
       mov       rax,r8
       mov       r8,rdx
M01_L00:
       mov       rbx,[r9]
       mov       esi,[r9+8]
       test      rax,rax
       je        near ptr M01_L03
       cmp       esi,[rax+20]
       jl        near ptr M01_L04
       cmp       esi,1
       jne       short M01_L02
       mov       r9,[rbx]
       xor       edx,edx
       mov       [rsp+28],edx
       mov       [rsp+30],edx
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],1
       lea       rdx,[rbp-20]
       mov       [rsp+38],rdx
       mov       [rsp+20],r9
       mov       r9,rax
       mov       rdx,7FFCF5FC6CF8
       call      qword ptr [7FFCF5F5F0C0]; System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)
M01_L01:
       nop
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       cmp       esi,2
       ja        short M01_L05
       mov       r9d,esi
       lea       rdx,[7FFCF60294E0]
       mov       edx,[rdx+r9*4]
       lea       r10,[M01_L00]
       add       rdx,r10
       jmp       rdx
       xor       edx,edx
       mov       [rsp+20],edx
       mov       [rsp+28],edx
       mov       [rbp-20],rbx
       mov       [rbp-18],edx
       lea       rdx,[rbp-20]
       mov       [rsp+30],rdx
       mov       rdx,r8
       mov       r8,rax
       xor       r9d,r9d
       call      qword ptr [7FFCF5FD66E8]
       jmp       short M01_L01
M01_L03:
       mov       ecx,3B9
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF5FD5A28]
       int       3
M01_L04:
       call      qword ptr [7FFCF5FD6700]
       int       3
M01_L05:
       test      esi,esi
       je        near ptr M01_L06
       mov       r9,[rbx]
       cmp       esi,1
       jbe       near ptr M01_L06
       mov       rdx,[rbx+8]
       cmp       esi,2
       jbe       near ptr M01_L06
       mov       r10,[rbx+10]
       mov       [rbp-20],rbx
       mov       [rbp-18],esi
       lea       r11,[rbp-20]
       mov       [rsp+38],r11
       mov       [rsp+20],r9
       mov       [rsp+28],rdx
       mov       [rsp+30],r10
       mov       r9,rax
       mov       rdx,7FFCF5FC6A88
       call      qword ptr [7FFCF5F5F060]
       jmp       near ptr M01_L01
       mov       r9,[rbx]
       mov       rdx,[rbx+8]
       xor       r10d,r10d
       mov       [rsp+30],r10d
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],2
       lea       r10,[rbp-20]
       mov       [rsp+38],r10
       mov       [rsp+20],r9
       mov       [rsp+28],rdx
       mov       r9,rax
       mov       rdx,7FFCF5FC6BC0
       call      qword ptr [7FFCF5F5F090]
       jmp       near ptr M01_L01
M01_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 399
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
       mov       rax,1BE30EF0008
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
       call      qword ptr [7FFCF5FD6328]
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
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFD433E1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M03_L01
       cmp       [rax],ecx
       jle       short M03_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M03_L03
M03_L00:
       add       rsp,20
       pop       rbx
       ret
M03_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M03_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M03_L00
M03_L02:
       cmp       [rax+4],edx
       jle       short M03_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M03_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M03_L03
       jmp       short M03_L00
M03_L03:
       mov       ecx,ebx
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       push      rsi
       push      rbx
       sub       rsp,28
       call      qword ptr [7FFD433C97E8]
       mov       rbx,rax
       mov       rsi,rbx
       call      qword ptr [7FFD433E0A30]
       mov       rdx,rax
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFD433E1BD0]
       mov       rax,[rbx]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFD433DF418]
       int       3
; Total bytes of code 61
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
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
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
; DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		return _cache.GetOrAdd(format, static value => CompositeFormat.Parse(value));
; 		                                               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,[rbp+18]
       call      qword ptr [7FFCF5D25518]; System.Text.CompositeFormat.Parse(System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M08_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFCF5FD5E90]
       int       3
; Total bytes of code 44
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rdi,rdx
       mov       rbx,r8
       cmp       rbx,8
       jb        near ptr M09_L14
       cmp       rsi,rdi
       je        near ptr M09_L04
       cmp       rbx,20
       jae       near ptr M09_L06
       mov       rcx,7FFCF5FCBB28
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rbx,10
       jae       short M09_L01
       mov       rcx,7FFCF5FCBB40
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFCF5FCBB44
       call      CORINFO_HELP_COUNTPROFILE32
       add       rbx,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rdi]
       mov       rax,[rsi+rbx]
       sub       rax,[rdi+rbx]
       or        rcx,rax
       sete      bl
       movzx     ebx,bl
M09_L00:
       mov       rcx,7FFCF5FCBB0C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L01:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFF0
       je        short M09_L03
       vmovups   xmm0,[rsi]
       vpcmpeqb  xmm0,xmm0,[rdi]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M09_L05
M09_L02:
       add       rbp,10
       cmp       rbx,rbp
       ja        near ptr M09_L18
       mov       rcx,7FFCF5FCBB2C
       call      CORINFO_HELP_COUNTPROFILE32
M09_L03:
       vmovups   xmm0,[rsi+rbx]
       vpcmpeqb  xmm0,xmm0,[rdi+rbx]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M09_L10
       mov       rcx,7FFCF5FCBB30
       call      CORINFO_HELP_COUNTPROFILE32
M09_L04:
       mov       rcx,7FFCF5FCBB10
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L05:
       mov       rcx,7FFCF5FCBB3C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L09
M09_L06:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFE0
       je        near ptr M09_L12
       vmovups   ymm0,[rsi]
       vpcmpeqb  ymm0,ymm0,[rdi]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M09_L08
M09_L07:
       add       rbp,20
       cmp       rbx,rbp
       jbe       short M09_L11
       mov       rcx,7FFCF5FCBB20
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   ymm0,[rsi+rbp]
       vpcmpeqb  ymm0,ymm0,[rdi+rbp]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       je        short M09_L07
M09_L08:
       mov       rcx,7FFCF5FCBB24
       call      CORINFO_HELP_COUNTPROFILE32
M09_L09:
       mov       rcx,7FFCF5FCBB48
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L10:
       mov       rcx,7FFCF5FCBB34
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L09
M09_L11:
       mov       rcx,7FFCF5FCBB14
       call      CORINFO_HELP_COUNTPROFILE32
M09_L12:
       vmovups   ymm0,[rsi+rbx]
       vpcmpeqb  ymm0,ymm0,[rdi+rbx]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M09_L13
       mov       rcx,7FFCF5FCBB18
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L04
M09_L13:
       mov       rcx,7FFCF5FCBB1C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L09
M09_L14:
       cmp       rbx,4
       jb        short M09_L15
       mov       rcx,7FFCF5FCBB08
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx-4]
       mov       eax,[rsi]
       sub       eax,[rdi]
       mov       edx,[rsi+rcx]
       sub       edx,[rdi+rcx]
       or        eax,edx
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M09_L00
M09_L15:
       xor       ebp,ebp
       mov       r14,rbx
       and       r14,2
       je        short M09_L16
       mov       rcx,7FFCF5FCBB00
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ebp,word ptr [rsi]
       movzx     ecx,word ptr [rdi]
       sub       ebp,ecx
M09_L16:
       test      bl,1
       je        short M09_L17
       mov       rcx,7FFCF5FCBB04
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ecx,byte ptr [rsi+r14]
       movzx     eax,byte ptr [rdi+r14]
       sub       ecx,eax
       or        ebp,ecx
M09_L17:
       test      ebp,ebp
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M09_L00
M09_L18:
       mov       rcx,7FFCF5FCBB38
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   xmm0,[rsi+rbp]
       vpcmpeqb  xmm0,xmm0,[rdi+rbp]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M09_L05
       jmp       near ptr M09_L02
; Total bytes of code 686
```
```assembly
; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-58],rax
       mov       [rbp-38],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       movzx     r9d,r9b
       mov       r11,[rbp+18]
       mov       r11,[r11+8]
       mov       [rbp-58],r11
       mov       eax,[rbp+2C]
       test      r9d,r9d
       je        near ptr M10_L20
M10_L00:
       mov       [rbp-3C],eax
M10_L01:
       mov       rax,[rbp+18]
       mov       rcx,[rax+18]
       mov       [rbp-60],rcx
       mov       r8,[rbp+10]
       cmp       [r8],r8d
       mov       rax,[rbp+18]
       mov       r10,[rax+10]
       mov       rax,[rbp+18]
       mov       r9d,[rbp-3C]
       imul      r9,[rax+28]
       shr       r9,20
       inc       r9
       mov       r11d,[r10+8]
       mov       ebx,r11d
       imul      r9,rbx
       shr       r9,20
       mov       eax,r9d
       xor       edx,edx
       div       dword ptr [rcx+8]
       mov       [rbp-40],edx
       cmp       r9d,r11d
       jae       near ptr M10_L27
       mov       ecx,r9d
       lea       rbx,[r10+rcx*8+10]
       xor       esi,esi
       xor       edi,edi
       xor       ecx,ecx
       mov       [rbp-48],ecx
       cmp       byte ptr [rbp+40],0
       je        short M10_L02
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M10_L13
       mov       rcx,[rbp-60]
       mov       edx,[rbp-40]
       mov       rcx,[rcx+rdx*8+10]
       lea       rdx,[rbp-48]
       call      qword ptr [7FFD6D981D58]; Precode of System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
M10_L02:
       mov       rcx,[rbp+18]
       mov       r8,[rbp+10]
       cmp       rcx,[r8+8]
       jne       near ptr M10_L05
       xor       r14d,r14d
       mov       r15,[rbx]
       test      r15,r15
       jne       near ptr M10_L08
M10_L03:
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981558]
       mov       rcx,rax
       call      qword ptr [7FFD6D981288]; CORINFO_HELP_NEWFAST
       mov       r15,rax
       mov       r13,[rbx]
       lea       rcx,[r15+8]
       mov       rdx,[rbp+20]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+18]
       mov       rdx,r13
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-3C]
       mov       [r15+20],ecx
       mov       rcx,rbx
       mov       rdx,r15
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+20]
       mov       eax,[rcx+8]
       cmp       [rbp-40],eax
       jae       near ptr M10_L13
       mov       eax,[rbp-40]
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M10_L14
       mov       [rcx],eax
       mov       r8,[rbp+10]
       cmp       eax,[r8+10]
       jg        near ptr M10_L15
M10_L04:
       cmp       r14d,64
       jbe       near ptr M10_L17
       jmp       near ptr M10_L16
M10_L05:
       mov       rcx,[r8+8]
       mov       [rbp+18],rcx
       mov       rcx,[rbp-58]
       mov       r11,[rbp+18]
       cmp       rcx,[r11+8]
       je        near ptr M10_L23
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+8]
       mov       [rbp-58],rcx
       cmp       byte ptr [r8+19],0
       jne       short M10_L06
       mov       r8,[rbp+10]
       mov       rcx,[r8]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M10_L07
M10_L06:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M10_L07:
       mov       [rbp-3C],eax
       mov       r8,[rbp+10]
       jmp       near ptr M10_L23
M10_L08:
       mov       ecx,[rbp-3C]
       cmp       ecx,[r15+20]
       jne       short M10_L09
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981500]
       mov       rcx,rax
       call      qword ptr [7FFD6D981AE8]
       mov       rdx,[r15+8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       r8,[rbp+20]
       call      qword ptr [rax]
       test      eax,eax
       mov       r8,[rbp+10]
       jne       short M10_L10
M10_L09:
       inc       r14d
       mov       r15,[r15+18]
       test      r15,r15
       jne       short M10_L08
       jmp       near ptr M10_L03
M10_L10:
       cmp       byte ptr [rbp+38],0
       je        short M10_L11
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M10_L12
M10_L11:
       mov       rdx,[r15+10]
       mov       rcx,[rbp+48]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
M10_L12:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       jmp       near ptr M10_L24
M10_L13:
       call      qword ptr [7FFD6D981258]
       int       3
M10_L14:
       call      qword ptr [7FFD6D981250]
       int       3
M10_L15:
       mov       esi,1
       jmp       near ptr M10_L04
M10_L16:
       mov       rcx,[rbp-58]
       call      qword ptr [7FFD6D981C10]
       mov       ecx,1
       test      rax,rax
       cmovne    edi,ecx
M10_L17:
       mov       r8,[rbp+10]
       cmp       byte ptr [rbp-48],0
       je        short M10_L18
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M10_L27
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
       mov       r8,[rbp+10]
M10_L18:
       mov       ecx,esi
       or        ecx,edi
       jne       short M10_L25
M10_L19:
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L20:
       cmp       byte ptr [rcx+19],0
       jne       short M10_L21
       mov       rcx,[rbp+10]
       mov       rcx,[rcx]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M10_L22
M10_L21:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M10_L22:
       mov       rcx,[rbp+10]
       jmp       near ptr M10_L00
M10_L23:
       call      M10_L28
       jmp       near ptr M10_L01
M10_L24:
       call      M10_L28
       jmp       short M10_L26
M10_L25:
       mov       rcx,r8
       mov       rdx,[rbp+18]
       mov       r8d,esi
       mov       r9d,edi
       call      qword ptr [7FFD6D982430]
       jmp       near ptr M10_L19
M10_L26:
       mov       eax,[rbp-4C]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L27:
       call      qword ptr [7FFD6D981258]
       int       3
M10_L28:
       sub       rsp,28
       cmp       byte ptr [rbp-48],0
       je        short M10_L29
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       short M10_L30
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
M10_L29:
       nop
       add       rsp,28
       ret
M10_L30:
       call      qword ptr [7FFD6D981258]
       int       3
; Total bytes of code 950
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M11_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M11_L09
M11_L00:
       test      dl,4
       jne       near ptr M11_L11
M11_L01:
       test      dl,2
       jne       short M11_L04
M11_L02:
       test      dl,1
       je        short M11_L03
       mov       [rcx+rax*2],r8w
M11_L03:
       vzeroupper
       ret
M11_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M11_L02
M11_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M11_L07
M11_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M11_L06
M11_L07:
       test      al,20
       je        short M11_L08
       vmovups   [rcx+r10],ymm0
M11_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M11_L03
M11_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M11_L10:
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
       jb        short M11_L10
       jmp       near ptr M11_L00
M11_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M11_L01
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
       mov       rcx,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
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
       jne       short M13_L01
       xor       ebp,ebp
       xor       r14d,r14d
M13_L00:
       test      rbx,rbx
       jne       near ptr M13_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M13_L10
M13_L01:
       test      rbx,rbx
       jne       short M13_L04
       mov       rcx,7FFCF5FEACEC
       call      CORINFO_HELP_COUNTPROFILE32
M13_L02:
       mov       rcx,7FFCF5FEACF4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M13_L08
       xor       r14d,r14d
M13_L03:
       mov       rbp,rsi
       jmp       short M13_L00
M13_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M13_L05
       mov       rcx,7FFCF5FEACE8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L02
M13_L05:
       cmp       dword ptr [r15+4],18
       je        short M13_L06
       mov       rcx,7FFCF5FEACE4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L02
M13_L06:
       cmp       edi,[rsi+8]
       jbe       short M13_L07
       mov       rcx,7FFCF5FEACE0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L02
M13_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M13_L13
       mov       rcx,7FFCF5FEACDC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M13_L02
M13_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M13_L03
M13_L09:
       mov       rcx,7FFCF5FEACF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M13_L12
       xor       r15d,r15d
M13_L10:
       mov       rcx,7FFCF5FEACFC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F56EC8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M13_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M13_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M13_L10
M13_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M13_L15
       mov       rcx,7FFCF5FEACD8
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M13_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M13_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M13_L11
M13_L14:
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
       jmp       qword ptr [7FFCF5EBEAF0]
M13_L15:
       mov       rcx,7FFCF5FEACF0
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M13_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M13_L11
M13_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M13_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       add       edx,[rbx+1C]
       cmp       edx,[rcx+0C]
       jg        short M14_L01
       cmp       dword ptr [rbx+20],0
       jl        short M14_L02
       cmp       qword ptr [rbx+10],0
       jne       short M14_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M14_L00:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M14_L01:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M14_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD64F0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M14_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M14_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6658]
       jmp       short M14_L00
M14_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6670]
       mov       rsi,rax
       cmp       rsi,rbx
       je        near ptr M14_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M14_L07
       cmp       ecx,400
       jge       short M14_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M14_L06
M14_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M14_L06:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M14_L08
M14_L07:
       mov       rdx,[rsi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M14_L08:
       mov       rdx,[rsi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsi+1C]
       mov       [rbx+1C],ecx
M14_L09:
       mov       ecx,[rsi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M14_L00
; Total bytes of code 380
```
```assembly
; System.Text.StringBuilder.set_Length(Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       test      esi,esi
       jl        short M15_L01
       cmp       esi,[rbx+20]
       jg        short M15_L02
       test      esi,esi
       jne       near ptr M15_L03
       cmp       qword ptr [rbx+10],0
       jne       short M15_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M15_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M15_L01:
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFCF5FD59F8]
       int       3
M15_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD64F0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M15_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M15_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6658]
       jmp       near ptr M15_L00
M15_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFCF5FD6670]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M15_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M15_L07
       cmp       ecx,400
       jge       short M15_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M15_L06
M15_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M15_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M15_L08
M15_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M15_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M15_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M15_L00
; Total bytes of code 399
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.FormatInvariantInlineArgument()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0C0]
       xor       eax,eax
       mov       [rbp-78],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       rcx,offset MT_System.Double
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,40934A0000000000
       mov       [rax+8],rcx
       mov       [rbp-40],rax
       mov       rcx,21134400240
       mov       rbx,[rcx]
       mov       rcx,[rbx+20]
       mov       [rbp-48],rcx
       cmp       qword ptr [rbp-48],0
       je        near ptr M00_L13
       lea       rcx,[rbx+20]
       mov       r8,[rbp-48]
       test      rcx,rcx
       je        near ptr M00_L12
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-48]
       jne       near ptr M00_L13
M00_L00:
       mov       rbx,[rbp-48]
M00_L01:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rbx+1C]
       cmp       ecx,0D
       jl        near ptr M00_L15
M00_L02:
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbp-70],rbx
       mov       rcx,21134400258
       mov       rbx,[rcx]
       mov       rcx,21134400248
       mov       rsi,[rcx]
       test      rbx,rbx
       je        near ptr M00_L16
M00_L03:
       mov       rdi,[rsi+8]
       mov       rcx,[rdi+8]
       cmp       byte ptr [rsi+19],0
       je        near ptr M00_L17
       mov       rcx,251B34A1454
       mov       edx,749C1363
       mov       r11d,4A5B3BEB
       mov       eax,3
M00_L04:
       add       edx,[rcx]
       mov       r8d,[rcx+4]
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       add       r8d,edx
       mov       edx,r11d
       xor       edx,r8d
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       rol       edx,13
       mov       r11d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,edx
       mov       edx,r11d
       mov       r11d,r8d
       jne       short M00_L04
       mov       ecx,[rcx-2]
       shr       ecx,8
       or        ecx,80000000
       shr       ecx,8
       add       ecx,edx
       mov       edx,r11d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r14d,ecx
       rol       r14d,14
       add       r14d,edx
       rol       edx,9
       xor       edx,r14d
       rol       r14d,1B
       add       r14d,edx
       mov       r15d,edx
       rol       r15d,13
       xor       r14d,r15d
M00_L05:
       mov       r15,[rdi+8]
       mov       r8,[rdi+10]
       mov       edx,r14d
       imul      rdx,[rdi+28]
       shr       rdx,20
       inc       rdx
       mov       ecx,[r8+8]
       imul      rdx,rcx
       shr       rdx,20
       cmp       edx,[r8+8]
       jae       near ptr M00_L27
       mov       edx,edx
       mov       r13,[r8+rdx*8+10]
       test      r13,r13
       je        near ptr M00_L26
       test      r15,r15
       je        near ptr M00_L10
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r15],r8
       jne       near ptr M00_L10
M00_L06:
       cmp       r14d,[r13+20]
       jne       near ptr M00_L21
       mov       rdx,[r13+8]
       mov       r8,251B34A1448
       cmp       rdx,r8
       jne       near ptr M00_L18
       mov       r12d,1
M00_L07:
       test      r12d,r12d
       je        near ptr M00_L21
M00_L08:
       mov       rdx,[r13+10]
       mov       [rbp-50],rdx
M00_L09:
       mov       r8,[rbp-50]
       xor       r9d,r9d
       mov       [rbp-50],r9
       lea       r9,[rbp-40]
       mov       [rbp-68],r9
       mov       dword ptr [rbp-60],1
       lea       r9,[rbp-68]
       mov       rdx,2111E400100
       mov       rdx,[rdx]
       mov       rcx,[rbp-70]
       call      qword ptr [7FFCF5F3EF70]; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AC2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-78],rax
       call      M00_L28
       nop
       mov       rcx,[rbp-78]
       mov       [rbp-58],rcx
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       lea       r8,[rbp-58]
       mov       rdx,7FFCF5FA7D88
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F3F300]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,88
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L10:
       cmp       r14d,[r13+20]
       jne       near ptr M00_L25
       mov       rdx,[r13+8]
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r15],r8
       jne       near ptr M00_L22
       mov       r8,251B34A1448
       cmp       rdx,r8
       jne       near ptr M00_L23
       mov       r12d,1
M00_L11:
       test      r12d,r12d
       je        near ptr M00_L25
       jmp       near ptr M00_L08
M00_L12:
       call      qword ptr [7FFCF5FB6040]
       int       3
M00_L13:
       mov       rcx,[rbx+18]
       lea       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F35770]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L14
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       near ptr M00_L00
M00_L14:
       mov       rax,[rbx+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbx,rax
       jmp       near ptr M00_L01
M00_L15:
       mov       rcx,rbx
       mov       edx,0D
       call      qword ptr [7FFCF5FB66D0]
       jmp       near ptr M00_L02
M00_L16:
       mov       rcx,offset MT_System.Func<System.String, System.Text.CompositeFormat>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,21134400250
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       call      qword ptr [7FFCF58D6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,21134400258
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L03
M00_L17:
       mov       rdx,251B34A1448
       mov       r11,7FFCF5820A20
       call      qword ptr [r11]
       mov       r14d,eax
       jmp       near ptr M00_L05
M00_L18:
       test      rdx,rdx
       je        short M00_L19
       cmp       dword ptr [rdx+8],0D
       je        short M00_L20
M00_L19:
       xor       r12d,r12d
       jmp       near ptr M00_L07
M00_L20:
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,251B34A1454
       call      qword ptr [7FFCF58DFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r12d,eax
       jmp       near ptr M00_L07
M00_L21:
       mov       r13,[r13+18]
       test      r13,r13
       jne       near ptr M00_L06
       jmp       short M00_L26
M00_L22:
       mov       rcx,r15
       mov       r8,251B34A1448
       mov       r11,7FFCF5820A28
       call      qword ptr [r11]
       mov       r12d,eax
       jmp       near ptr M00_L11
M00_L23:
       test      rdx,rdx
       je        short M00_L24
       cmp       dword ptr [rdx+8],0D
       jne       short M00_L24
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,251B34A1454
       call      qword ptr [7FFCF58DFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r12d,eax
       jmp       near ptr M00_L11
M00_L24:
       xor       r12d,r12d
       jmp       near ptr M00_L11
M00_L25:
       mov       r13,[r13+18]
       test      r13,r13
       jne       near ptr M00_L10
M00_L26:
       xor       edx,edx
       mov       [rbp-50],rdx
       mov       rdx,251B34A1448
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       dword ptr [rsp+30],1
       lea       r9,[rbp-50]
       mov       [rsp+38],r9
       mov       [rsp+20],rax
       mov       r9d,r14d
       shl       r9,20
       or        r9,1
       mov       rdx,rdi
       mov       r8,251B34A1448
       mov       rcx,rsi
       call      qword ptr [7FFCF5C5C7C8]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       jmp       near ptr M00_L09
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       sub       rsp,48
       mov       rdx,[rbp-70]
       cmp       dword ptr [rdx+20],0
       jge       short M00_L29
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5814000
       call      qword ptr [7FFCF5AF7798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FB6508]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5AFDAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L29:
       cmp       qword ptr [rdx+10],0
       jne       short M00_L30
       xor       ecx,ecx
       mov       [rdx+18],rcx
       jmp       near ptr M00_L40
M00_L30:
       mov       eax,[rdx+1C]
       add       eax,[rdx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L32
       mov       rcx,[rdx+8]
       mov       r8d,[rdx+18]
       mov       eax,r8d
       mov       r10d,ebx
       add       rax,r10
       mov       r10d,[rcx+8]
       cmp       rax,r10
       ja        short M00_L31
       mov       r8d,r8d
       lea       rcx,[rcx+r8*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFCF5D0C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rdx,[rbp-70]
       add       [rdx+18],ebx
       jmp       near ptr M00_L40
M00_L31:
       mov       rdx,[rbp-70]
       mov       rcx,rdx
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FB68F8]
       mov       rdx,[rbp-70]
       jmp       near ptr M00_L40
M00_L32:
       mov       rbx,rdx
       cmp       dword ptr [rdx+1C],0
       jle       short M00_L34
M00_L33:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L33
M00_L34:
       cmp       rbx,rdx
       je        near ptr M00_L39
       mov       rcx,[rdx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdx+1C]
       lea       eax,[rax+rax*2]
       add       eax,eax
       mov       r8d,66666667
       imul      r8d
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbp-70]
       mov       r8,[rax+8]
       mov       r8d,[r8+8]
       cmp       edx,r8d
       cmovl     edx,r8d
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L37
       cmp       ecx,400
       jge       short M00_L35
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L36
M00_L35:
       xor       edx,edx
       call      qword ptr [7FFCF5E9F240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L36:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A45050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rax,[rbp-70]
       lea       rcx,[rax+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L38
M00_L37:
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L38:
       mov       rdx,[rbx+10]
       mov       rax,[rbp-70]
       lea       rcx,[rax+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       rax,[rbp-70]
       mov       [rax+1C],edx
       mov       rdx,rax
M00_L39:
       mov       ecx,[rbx+1C]
       neg       ecx
       mov       [rdx+18],ecx
M00_L40:
       mov       rcx,21134400240
       mov       rbx,[rcx]
       mov       rsi,[rbx+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rcx
       jne       short M00_L41
       mov       rcx,[rdx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdx+1C]
       mov       rax,[rsi+8]
       cmp       ecx,[rax+0C]
       jg        short M00_L46
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFCF5F358C0]; System.Text.StringBuilder.set_Length(Int32)
       jmp       short M00_L42
M00_L41:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L46
M00_L42:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L44
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M00_L43
       call      qword ptr [7FFCF5FB6040]
       int       3
M00_L43:
       mov       rdx,[rbp-70]
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       je        short M00_L46
M00_L44:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M00_L45
       mov       rcx,[rbx+18]
       mov       rdx,[rbp-70]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F35908]
       jmp       short M00_L46
M00_L45:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L46:
       add       rsp,48
       ret
; Total bytes of code 1822
```
```assembly
; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-20],rax
       mov       rax,r8
       mov       r8,rdx
M01_L00:
       mov       rbx,[r9]
       mov       esi,[r9+8]
       test      rax,rax
       je        near ptr M01_L03
       cmp       esi,[rax+20]
       jl        near ptr M01_L04
       cmp       esi,1
       jne       short M01_L02
       mov       r9,[rbx]
       xor       edx,edx
       mov       [rsp+28],edx
       mov       [rsp+30],edx
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],1
       lea       rdx,[rbp-20]
       mov       [rsp+38],rdx
       mov       [rsp+20],r9
       mov       r9,rax
       mov       rdx,7FFCF5FA6B40
       call      qword ptr [7FFCF5F3F0D8]; System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)
M01_L01:
       nop
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       cmp       esi,2
       ja        short M01_L05
       mov       r9d,esi
       lea       rdx,[7FFCF60099C0]
       mov       edx,[rdx+r9*4]
       lea       r10,[M01_L00]
       add       rdx,r10
       jmp       rdx
       xor       edx,edx
       mov       [rsp+20],edx
       mov       [rsp+28],edx
       mov       [rbp-20],rbx
       mov       [rbp-18],edx
       lea       rdx,[rbp-20]
       mov       [rsp+30],rdx
       mov       rdx,r8
       mov       r8,rax
       xor       r9d,r9d
       call      qword ptr [7FFCF5FB66E8]
       jmp       short M01_L01
M01_L03:
       mov       ecx,3B9
       mov       rdx,7FFCF5814000
       call      qword ptr [7FFCF5AF7798]
       mov       rcx,rax
       call      qword ptr [7FFCF5FB5A40]
       int       3
M01_L04:
       call      qword ptr [7FFCF5FB6700]
       int       3
M01_L05:
       test      esi,esi
       je        near ptr M01_L06
       mov       r9,[rbx]
       cmp       esi,1
       jbe       near ptr M01_L06
       mov       rdx,[rbx+8]
       cmp       esi,2
       jbe       near ptr M01_L06
       mov       r10,[rbx+10]
       mov       [rbp-20],rbx
       mov       [rbp-18],esi
       lea       r11,[rbp-20]
       mov       [rsp+38],r11
       mov       [rsp+20],r9
       mov       [rsp+28],rdx
       mov       [rsp+30],r10
       mov       r9,rax
       mov       rdx,7FFCF5FA68D0
       call      qword ptr [7FFCF5F3F078]
       jmp       near ptr M01_L01
       mov       r9,[rbx]
       mov       rdx,[rbx+8]
       xor       r10d,r10d
       mov       [rsp+30],r10d
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],2
       lea       r10,[rbp-20]
       mov       [rsp+38],r10
       mov       [rsp+20],r9
       mov       [rsp+28],rdx
       mov       r9,rax
       mov       rdx,7FFCF5FA6A08
       call      qword ptr [7FFCF5F3F0A8]
       jmp       near ptr M01_L01
M01_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 399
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
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,251B3490008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5814000
       call      qword ptr [7FFCF5AF7798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FB6340]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5AFDAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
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
       jne       short M04_L01
       cmp       qword ptr [rdi+10],0
       je        short M04_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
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
; DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		return _cache.GetOrAdd(format, static value => CompositeFormat.Parse(value));
; 		                                               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,[rbp+18]
       call      qword ptr [7FFCF5D05518]; System.Text.CompositeFormat.Parse(System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M06_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       call      qword ptr [7FFCF5FB5EA8]
       int       3
; Total bytes of code 44
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rdi,rdx
       mov       rbx,r8
       cmp       rbx,8
       jb        near ptr M07_L14
       cmp       rsi,rdi
       je        near ptr M07_L04
       cmp       rbx,20
       jae       near ptr M07_L06
       mov       rcx,7FFCF5FAB6E0
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rbx,10
       jae       short M07_L01
       mov       rcx,7FFCF5FAB6F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFCF5FAB6FC
       call      CORINFO_HELP_COUNTPROFILE32
       add       rbx,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rdi]
       mov       rax,[rsi+rbx]
       sub       rax,[rdi+rbx]
       or        rcx,rax
       sete      bl
       movzx     ebx,bl
M07_L00:
       mov       rcx,7FFCF5FAB6C4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M07_L01:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFF0
       je        short M07_L03
       vmovups   xmm0,[rsi]
       vpcmpeqb  xmm0,xmm0,[rdi]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M07_L05
M07_L02:
       add       rbp,10
       cmp       rbx,rbp
       ja        near ptr M07_L18
       mov       rcx,7FFCF5FAB6E4
       call      CORINFO_HELP_COUNTPROFILE32
M07_L03:
       vmovups   xmm0,[rsi+rbx]
       vpcmpeqb  xmm0,xmm0,[rdi+rbx]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M07_L10
       mov       rcx,7FFCF5FAB6E8
       call      CORINFO_HELP_COUNTPROFILE32
M07_L04:
       mov       rcx,7FFCF5FAB6C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M07_L05:
       mov       rcx,7FFCF5FAB6F4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L09
M07_L06:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFE0
       je        near ptr M07_L12
       vmovups   ymm0,[rsi]
       vpcmpeqb  ymm0,ymm0,[rdi]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M07_L08
M07_L07:
       add       rbp,20
       cmp       rbx,rbp
       jbe       short M07_L11
       mov       rcx,7FFCF5FAB6D8
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   ymm0,[rsi+rbp]
       vpcmpeqb  ymm0,ymm0,[rdi+rbp]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       je        short M07_L07
M07_L08:
       mov       rcx,7FFCF5FAB6DC
       call      CORINFO_HELP_COUNTPROFILE32
M07_L09:
       mov       rcx,7FFCF5FAB700
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M07_L10:
       mov       rcx,7FFCF5FAB6EC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L09
M07_L11:
       mov       rcx,7FFCF5FAB6CC
       call      CORINFO_HELP_COUNTPROFILE32
M07_L12:
       vmovups   ymm0,[rsi+rbx]
       vpcmpeqb  ymm0,ymm0,[rdi+rbx]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M07_L13
       mov       rcx,7FFCF5FAB6D0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M07_L04
M07_L13:
       mov       rcx,7FFCF5FAB6D4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L09
M07_L14:
       cmp       rbx,4
       jb        short M07_L15
       mov       rcx,7FFCF5FAB6C0
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx-4]
       mov       eax,[rsi]
       sub       eax,[rdi]
       mov       edx,[rsi+rcx]
       sub       edx,[rdi+rcx]
       or        eax,edx
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M07_L00
M07_L15:
       xor       ebp,ebp
       mov       r14,rbx
       and       r14,2
       je        short M07_L16
       mov       rcx,7FFCF5FAB6B8
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ebp,word ptr [rsi]
       movzx     ecx,word ptr [rdi]
       sub       ebp,ecx
M07_L16:
       test      bl,1
       je        short M07_L17
       mov       rcx,7FFCF5FAB6BC
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ecx,byte ptr [rsi+r14]
       movzx     eax,byte ptr [rdi+r14]
       sub       ecx,eax
       or        ebp,ecx
M07_L17:
       test      ebp,ebp
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M07_L00
M07_L18:
       mov       rcx,7FFCF5FAB6F0
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   xmm0,[rsi+rbp]
       vpcmpeqb  xmm0,xmm0,[rdi+rbp]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M07_L05
       jmp       near ptr M07_L02
; Total bytes of code 686
```
```assembly
; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-58],rax
       mov       [rbp-38],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       movzx     r9d,r9b
       mov       r11,[rbp+18]
       mov       r11,[r11+8]
       mov       [rbp-58],r11
       mov       eax,[rbp+2C]
       test      r9d,r9d
       je        near ptr M08_L20
M08_L00:
       mov       [rbp-3C],eax
M08_L01:
       mov       rax,[rbp+18]
       mov       rcx,[rax+18]
       mov       [rbp-60],rcx
       mov       r8,[rbp+10]
       cmp       [r8],r8d
       mov       rax,[rbp+18]
       mov       r10,[rax+10]
       mov       rax,[rbp+18]
       mov       r9d,[rbp-3C]
       imul      r9,[rax+28]
       shr       r9,20
       inc       r9
       mov       r11d,[r10+8]
       mov       ebx,r11d
       imul      r9,rbx
       shr       r9,20
       mov       eax,r9d
       xor       edx,edx
       div       dword ptr [rcx+8]
       mov       [rbp-40],edx
       cmp       r9d,r11d
       jae       near ptr M08_L27
       mov       ecx,r9d
       lea       rbx,[r10+rcx*8+10]
       xor       esi,esi
       xor       edi,edi
       xor       ecx,ecx
       mov       [rbp-48],ecx
       cmp       byte ptr [rbp+40],0
       je        short M08_L02
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M08_L13
       mov       rcx,[rbp-60]
       mov       edx,[rbp-40]
       mov       rcx,[rcx+rdx*8+10]
       lea       rdx,[rbp-48]
       call      qword ptr [7FFD6D981D58]; Precode of System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
M08_L02:
       mov       rcx,[rbp+18]
       mov       r8,[rbp+10]
       cmp       rcx,[r8+8]
       jne       near ptr M08_L05
       xor       r14d,r14d
       mov       r15,[rbx]
       test      r15,r15
       jne       near ptr M08_L08
M08_L03:
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981558]
       mov       rcx,rax
       call      qword ptr [7FFD6D981288]; CORINFO_HELP_NEWFAST
       mov       r15,rax
       mov       r13,[rbx]
       lea       rcx,[r15+8]
       mov       rdx,[rbp+20]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+18]
       mov       rdx,r13
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-3C]
       mov       [r15+20],ecx
       mov       rcx,rbx
       mov       rdx,r15
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+20]
       mov       eax,[rcx+8]
       cmp       [rbp-40],eax
       jae       near ptr M08_L13
       mov       eax,[rbp-40]
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M08_L14
       mov       [rcx],eax
       mov       r8,[rbp+10]
       cmp       eax,[r8+10]
       jg        near ptr M08_L15
M08_L04:
       cmp       r14d,64
       jbe       near ptr M08_L17
       jmp       near ptr M08_L16
M08_L05:
       mov       rcx,[r8+8]
       mov       [rbp+18],rcx
       mov       rcx,[rbp-58]
       mov       r11,[rbp+18]
       cmp       rcx,[r11+8]
       je        near ptr M08_L23
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+8]
       mov       [rbp-58],rcx
       cmp       byte ptr [r8+19],0
       jne       short M08_L06
       mov       r8,[rbp+10]
       mov       rcx,[r8]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M08_L07
M08_L06:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M08_L07:
       mov       [rbp-3C],eax
       mov       r8,[rbp+10]
       jmp       near ptr M08_L23
M08_L08:
       mov       ecx,[rbp-3C]
       cmp       ecx,[r15+20]
       jne       short M08_L09
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981500]
       mov       rcx,rax
       call      qword ptr [7FFD6D981AE8]
       mov       rdx,[r15+8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       r8,[rbp+20]
       call      qword ptr [rax]
       test      eax,eax
       mov       r8,[rbp+10]
       jne       short M08_L10
M08_L09:
       inc       r14d
       mov       r15,[r15+18]
       test      r15,r15
       jne       short M08_L08
       jmp       near ptr M08_L03
M08_L10:
       cmp       byte ptr [rbp+38],0
       je        short M08_L11
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M08_L12
M08_L11:
       mov       rdx,[r15+10]
       mov       rcx,[rbp+48]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
M08_L12:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       jmp       near ptr M08_L24
M08_L13:
       call      qword ptr [7FFD6D981258]
       int       3
M08_L14:
       call      qword ptr [7FFD6D981250]
       int       3
M08_L15:
       mov       esi,1
       jmp       near ptr M08_L04
M08_L16:
       mov       rcx,[rbp-58]
       call      qword ptr [7FFD6D981C10]
       mov       ecx,1
       test      rax,rax
       cmovne    edi,ecx
M08_L17:
       mov       r8,[rbp+10]
       cmp       byte ptr [rbp-48],0
       je        short M08_L18
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M08_L27
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
       mov       r8,[rbp+10]
M08_L18:
       mov       ecx,esi
       or        ecx,edi
       jne       short M08_L25
M08_L19:
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L20:
       cmp       byte ptr [rcx+19],0
       jne       short M08_L21
       mov       rcx,[rbp+10]
       mov       rcx,[rcx]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M08_L22
M08_L21:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M08_L22:
       mov       rcx,[rbp+10]
       jmp       near ptr M08_L00
M08_L23:
       call      M08_L28
       jmp       near ptr M08_L01
M08_L24:
       call      M08_L28
       jmp       short M08_L26
M08_L25:
       mov       rcx,r8
       mov       rdx,[rbp+18]
       mov       r8d,esi
       mov       r9d,edi
       call      qword ptr [7FFD6D982430]
       jmp       near ptr M08_L19
M08_L26:
       mov       eax,[rbp-4C]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L27:
       call      qword ptr [7FFD6D981258]
       int       3
M08_L28:
       sub       rsp,28
       cmp       byte ptr [rbp-48],0
       je        short M08_L29
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       short M08_L30
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
M08_L29:
       nop
       add       rsp,28
       ret
M08_L30:
       call      qword ptr [7FFD6D981258]
       int       3
; Total bytes of code 950
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M09_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M09_L09
M09_L00:
       test      dl,4
       jne       near ptr M09_L11
M09_L01:
       test      dl,2
       jne       short M09_L04
M09_L02:
       test      dl,1
       je        short M09_L03
       mov       [rcx+rax*2],r8w
M09_L03:
       vzeroupper
       ret
M09_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M09_L02
M09_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M09_L07
M09_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M09_L06
M09_L07:
       test      al,20
       je        short M09_L08
       vmovups   [rcx+r10],ymm0
M09_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M09_L03
M09_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M09_L10:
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
       jb        short M09_L10
       jmp       near ptr M09_L00
M09_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M09_L01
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
       mov       rcx,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
       mov       [rbp-0B0],rcx
       mov       edx,r8d
       mov       [rbp-0A4],edx
       mov       r8d,[rbp-3C]
       mov       [rbp-0A8],r8d
       lea       r9,[rbp-48]
       mov       [rbp-0B8],r9
       lea       rcx,[rbp-0A0]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, Int32, Int32, System.ReadOnlySpan`1<System.Object>)]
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
       jne       short M11_L01
       xor       ebp,ebp
       xor       r14d,r14d
M11_L00:
       test      rbx,rbx
       jne       near ptr M11_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M11_L10
M11_L01:
       test      rbx,rbx
       jne       short M11_L04
       mov       rcx,7FFCF5FCA9C4
       call      CORINFO_HELP_COUNTPROFILE32
M11_L02:
       mov       rcx,7FFCF5FCA9CC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M11_L08
       xor       r14d,r14d
M11_L03:
       mov       rbp,rsi
       jmp       short M11_L00
M11_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M11_L05
       mov       rcx,7FFCF5FCA9C0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M11_L02
M11_L05:
       cmp       dword ptr [r15+4],18
       je        short M11_L06
       mov       rcx,7FFCF5FCA9BC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M11_L02
M11_L06:
       cmp       edi,[rsi+8]
       jbe       short M11_L07
       mov       rcx,7FFCF5FCA9B8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M11_L02
M11_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M11_L13
       mov       rcx,7FFCF5FCA9B4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M11_L02
M11_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M11_L03
M11_L09:
       mov       rcx,7FFCF5FCA9D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M11_L12
       xor       r15d,r15d
M11_L10:
       mov       rcx,7FFCF5FCA9D4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F36EE0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M11_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M11_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M11_L10
M11_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M11_L15
       mov       rcx,7FFCF5FCA9B0
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M11_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M11_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M11_L11
M11_L14:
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
       jmp       qword ptr [7FFCF5E9EAF0]
M11_L15:
       mov       rcx,7FFCF5FCA9C8
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M11_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M11_L11
M11_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M11_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rdx
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       add       edx,[rbx+1C]
       cmp       edx,[rcx+0C]
       jg        short M12_L01
       cmp       dword ptr [rbx+20],0
       jl        short M12_L02
       cmp       qword ptr [rbx+10],0
       jne       short M12_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M12_L00:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M12_L01:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M12_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5814000
       call      qword ptr [7FFCF5AF7798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FB6508]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5AFDAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M12_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M12_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FB6658]
       jmp       short M12_L00
M12_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FB6670]
       mov       rsi,rax
       cmp       rsi,rbx
       je        near ptr M12_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M12_L07
       cmp       ecx,400
       jge       short M12_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M12_L06
M12_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5E9F240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M12_L06:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFCF5A45050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M12_L08
M12_L07:
       mov       rdx,[rsi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M12_L08:
       mov       rdx,[rsi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsi+1C]
       mov       [rbx+1C],ecx
M12_L09:
       mov       ecx,[rsi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M12_L00
; Total bytes of code 380
```
```assembly
; System.Text.StringBuilder.set_Length(Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       test      esi,esi
       jl        short M13_L01
       cmp       esi,[rbx+20]
       jg        short M13_L02
       test      esi,esi
       jne       near ptr M13_L03
       cmp       qword ptr [rbx+10],0
       jne       short M13_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M13_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M13_L01:
       mov       ecx,3AD
       mov       rdx,7FFCF5814000
       call      qword ptr [7FFCF5AF7798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFCF5FB5A10]
       int       3
M13_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5814000
       call      qword ptr [7FFCF5AF7798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FB6508]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5AFDAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M13_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M13_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FB6658]
       jmp       near ptr M13_L00
M13_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFCF5FB6670]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M13_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M13_L07
       cmp       ecx,400
       jge       short M13_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M13_L06
M13_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5E9F240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M13_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A45050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M13_L08
M13_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M13_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M13_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M13_L00
; Total bytes of code 399
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.Remove_ForComparison()
       push      rsi
       push      rbx
       sub       rsp,58
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,[rbx+38]
       test      rdx,rdx
       je        near ptr M00_L01
       mov       r9d,[rdx+8]
M00_L00:
       mov       dword ptr [rsp+20],10
       mov       rcx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFCF5F5F000]; System.Text.StringBuilder..ctor(System.String, Int32, Int32, Int32)
       mov       edx,[rsi+1C]
       add       edx,[rsi+18]
       mov       r8,240681A1454
       mov       rcx,24068190014
       mov       [rsp+40],r8
       mov       dword ptr [rsp+48],3
       mov       [rsp+30],rcx
       xor       r8d,r8d
       mov       [rsp+38],r8d
       mov       [rsp+20],edx
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       mov       rcx,rsi
       xor       r9d,r9d
       call      qword ptr [7FFCF5F55860]; System.Text.StringBuilder.Replace(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, Int32, Int32)
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AE2200]; System.Text.StringBuilder.ToString()
       mov       [rsp+50],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,58
       pop       rbx
       pop       rsi
       ret
M00_L01:
       xor       r9d,r9d
       jmp       near ptr M00_L00
; Total bytes of code 217
```
```assembly
; System.Text.StringBuilder..ctor(System.String, Int32, Int32, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbp,rcx
       mov       rsi,rdx
       mov       edi,r8d
       mov       ebx,r9d
       mov       r14d,[rsp+80]
       test      r14d,r14d
       jl        near ptr M01_L03
       test      ebx,ebx
       jl        near ptr M01_L04
       test      edi,edi
       jl        near ptr M01_L05
       mov       rcx,24068190008
       test      rsi,rsi
       cmove     rsi,rcx
       mov       r15d,[rsi+8]
       mov       ecx,r15d
       sub       ecx,ebx
       cmp       ecx,edi
       jl        near ptr M01_L06
       mov       dword ptr [rbp+20],7FFFFFFF
       mov       ecx,10
       test      r14d,r14d
       cmove     r14d,ecx
       cmp       r14d,ebx
       mov       ecx,ebx
       cmovge    ecx,r14d
       cmp       ecx,400
       jl        short M01_L00
       xor       edx,edx
       call      qword ptr [7FFCF5EBF240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       jmp       short M01_L01
M01_L00:
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
M01_L01:
       lea       rcx,[rbp+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+18],ebx
       mov       r8d,edi
       mov       ecx,ebx
       add       r8,rcx
       mov       ecx,r15d
       cmp       r8,rcx
       ja        near ptr M01_L07
       mov       r8d,edi
       lea       rdx,[rsi+r8*2+0C]
       mov       r8,[rbp+8]
       test      r8,r8
       je        near ptr M01_L08
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M01_L02:
       cmp       ebx,r8d
       ja        near ptr M01_L09
       mov       r8d,ebx
       add       r8,r8
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       nop
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M01_L03:
       mov       ecx,13CC2
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,r14d
       call      qword ptr [7FFCF5FD5770]
       int       3
M01_L04:
       mov       ecx,0B3
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFCF5FD5770]
       int       3
M01_L05:
       mov       ecx,0B8F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,edi
       call      qword ptr [7FFCF5FD5770]
       int       3
M01_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       ecx,0B3
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD6478]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rdi
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M01_L07:
       mov       ecx,21
       call      qword ptr [7FFCF5B178D0]
       int       3
M01_L08:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M01_L02
M01_L09:
       call      qword ptr [7FFCF5D2D1A0]
       int       3
; Total bytes of code 455
```
```assembly
; System.Text.StringBuilder.Replace(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,118
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+0B0],ymm4
       vmovdqa   xmmword ptr [rbp+0D0],xmm4
       xor       eax,eax
       mov       [rbp+0E0],rax
       mov       rax,0EA834DD0FD1B
       mov       [rbp],rax
       mov       rdi,rcx
       mov       rsi,r8
       mov       ebx,[rbp+150]
       mov       r14,[rdx]
       mov       r15d,[rdx+8]
       mov       ecx,[rdi+1C]
       mov       edx,ecx
       add       edx,[rdi+18]
       cmp       r9d,edx
       ja        near ptr M02_L54
       test      ebx,ebx
       jl        near ptr M02_L55
       sub       edx,ebx
       cmp       edx,r9d
       jl        near ptr M02_L55
       test      r15d,r15d
       je        near ptr M02_L56
       test      [rsp],esp
       sub       rsp,200
       lea       rdx,[rsp+30]
       xor       r8d,r8d
       mov       [rbp+0C8],r8
       mov       [rbp+0D0],r8d
       mov       [rbp+0D8],rdx
       mov       dword ptr [rbp+0E0],80
       mov       r13,rdi
       cmp       ecx,r9d
       jle       short M02_L01
M02_L00:
       mov       r13,[r13+10]
       cmp       [r13+1C],r9d
       jg        short M02_L00
M02_L01:
       mov       r12d,r9d
       sub       r12d,[r13+1C]
       test      ebx,ebx
       jle       near ptr M02_L27
M02_L02:
       mov       rcx,[r13+8]
       mov       eax,[r13+18]
       sub       eax,r12d
       cmp       eax,ebx
       jg        near ptr M02_L07
M02_L03:
       test      rcx,rcx
       je        near ptr M02_L57
       mov       edx,r12d
       mov       r8d,eax
       add       rdx,r8
       mov       r8d,[rcx+8]
       cmp       rdx,r8
       ja        near ptr M02_L79
       mov       edx,r12d
       lea       r10,[rcx+rdx*2+10]
       mov       r11d,eax
M02_L04:
       mov       rax,r10
       mov       r10d,r11d
       cmp       r15d,r10d
       jg        near ptr M02_L13
M02_L05:
       mov       [rbp+18],rax
       mov       rcx,rax
       mov       [rbp+68],r10d
       mov       edx,r10d
       mov       r8,r14
       mov       r9d,r15d
       call      qword ptr [7FFCF5F55878]; System.SpanHelpers.IndexOf(Char ByRef, Int32, Char ByRef, Int32)
       mov       [rbp+0C4],eax
       test      eax,eax
       jl        short M02_L08
       add       r12d,eax
       mov       ecx,[rbp+0D0]
       mov       rdx,[rbp+0D8]
       mov       r8d,[rbp+0E0]
       cmp       ecx,r8d
       jae       near ptr M02_L58
       mov       r8d,ecx
       mov       [rdx+r8*4],r12d
       inc       ecx
       mov       [rbp+0D0],ecx
M02_L06:
       mov       eax,[rbp+0C4]
       lea       ecx,[rax+r15]
       mov       edx,[rbp+68]
       cmp       ecx,edx
       ja        near ptr M02_L79
       mov       r8d,ecx
       mov       r10,[rbp+18]
       lea       r10,[r10+r8*2]
       sub       edx,ecx
       mov       rcx,r10
       add       r12d,r15d
       add       eax,r15d
       sub       ebx,eax
       je        near ptr M02_L13
       cmp       r15d,edx
       mov       rax,rcx
       mov       r10d,edx
       jle       near ptr M02_L05
       jmp       short M02_L13
M02_L07:
       mov       eax,ebx
       jmp       near ptr M02_L03
M02_L08:
       lea       ecx,[r15-1]
       mov       edx,[rbp+68]
       sub       edx,ecx
       add       r12d,edx
       sub       ebx,edx
       jmp       short M02_L13
M02_L09:
       test      ebx,ebx
       jle       short M02_L14
       mov       rdx,r13
       mov       eax,r12d
       mov       r8d,ebx
       xor       r10d,r10d
       mov       [rbp+50],r10
M02_L10:
       mov       [rbp+0C0],r8d
       test      r8d,r8d
       je        short M02_L12
       cmp       eax,[rdx+18]
       jge       near ptr M02_L59
M02_L11:
       mov       r10,[rbp+50]
       movzx     ecx,word ptr [r14+r10*2]
       mov       r9,[rdx+8]
       cmp       eax,[r9+8]
       jae       near ptr M02_L95
       mov       r11d,eax
       cmp       cx,[r9+r11*2+10]
       je        near ptr M02_L60
M02_L12:
       inc       r12d
       dec       ebx
M02_L13:
       cmp       r12d,[r13+18]
       jl        short M02_L09
M02_L14:
       add       r12d,[r13+1C]
       cmp       dword ptr [rbp+0D0],0
       je        near ptr M02_L24
       mov       eax,[rbp+0D0]
       cmp       eax,[rbp+0E0]
       ja        near ptr M02_L79
       mov       r10,[rbp+0D8]
       mov       [rbp+8],r10
       mov       [rbp+60],eax
       mov       edx,r15d
       mov       r11,[rsi]
       mov       [rbp+10],r11
       mov       r8d,[rsi+8]
       mov       [rbp+64],r8d
       mov       r9d,r8d
       sub       r9d,edx
       movsxd    rdx,r9d
       mov       r9d,eax
       imul      rdx,r9
       mov       ecx,edx
       mov       [rbp+0BC],ecx
       movsxd    r9,ecx
       cmp       r9,rdx
       jne       near ptr M02_L78
       mov       [rbp+0B0],r13
       test      eax,eax
       je        near ptr M02_L95
       mov       edx,[r10]
       mov       [rbp+0A8],edx
       test      ecx,ecx
       jg        near ptr M02_L63
M02_L15:
       xor       r9d,r9d
       mov       [rbp+48],r9
M02_L16:
       mov       r11,[rbp+10]
       mov       rdx,r11
       mov       r8d,[rbp+64]
       mov       r11d,r8d
       test      r11d,r11d
       jne       near ptr M02_L33
M02_L17:
       mov       r10,[rbp+8]
       mov       r9,[rbp+48]
       mov       r11d,r15d
       add       r11d,[r10+r9*4]
       inc       r9d
       mov       eax,[rbp+60]
       cmp       r9d,eax
       jb        near ptr M02_L38
       mov       ecx,[rbp+0BC]
       test      ecx,ecx
       jge       near ptr M02_L23
       mov       rdx,[rbp+0B0]
       mov       edx,[rdx+1C]
       add       edx,[rbp+0A8]
       neg       ecx
       lea       eax,[rdx+rcx]
       mov       [rbp+0B0],rdi
       xor       r13d,r13d
       xor       r8d,r8d
M02_L18:
       mov       r10,[rbp+0B0]
       mov       r10d,[r10+1C]
       mov       r9d,eax
       sub       r9d,r10d
       js        near ptr M02_L71
       test      r13,r13
       jne       short M02_L19
       mov       r13,[rbp+0B0]
       mov       r8d,r9d
M02_L19:
       mov       r9d,edx
       sub       r9d,r10d
       js        near ptr M02_L72
       mov       [rbp+0A8],r9d
       mov       eax,[rbp+0A8]
       mov       r10d,[r13+18]
       mov       [rbp+90],r8d
       sub       r10d,r8d
       mov       [rbp+88],r10d
       cmp       r13,[rbp+0B0]
       jne       near ptr M02_L73
M02_L20:
       mov       r8d,[rbp+90]
       mov       ecx,r8d
       sub       ecx,eax
       sub       [r13+18],ecx
       cmp       eax,r8d
       je        short M02_L23
       mov       rcx,[r13+8]
       mov       rdx,rcx
       test      rdx,rdx
       je        near ptr M02_L74
       mov       r9d,r8d
       mov       r10d,[rbp+88]
       mov       r11d,r10d
       add       r9,r11
       mov       r11d,[rdx+8]
       cmp       r9,r11
       ja        near ptr M02_L79
       mov       r8d,r8d
       lea       rdx,[rdx+r8*2+10]
M02_L21:
       test      rcx,rcx
       je        near ptr M02_L77
       cmp       [rcx+8],eax
       jb        near ptr M02_L79
       mov       r8d,eax
       lea       r8,[rcx+r8*2+10]
       mov       ecx,[rcx+8]
       sub       ecx,eax
       mov       r9,r8
M02_L22:
       cmp       r10d,ecx
       jg        near ptr M02_L80
       mov       r8d,r10d
       add       r8,r8
       mov       rcx,r9
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M02_L23:
       xor       eax,eax
       mov       [rbp+0B0],rax
       mov       eax,[rsi+8]
       sub       eax,r15d
       imul      eax,[rbp+0D0]
       add       r12d,eax
       xor       eax,eax
       mov       [rbp+0D0],eax
M02_L24:
       mov       r13,rdi
       cmp       [rdi+1C],r12d
       jle       short M02_L26
M02_L25:
       mov       r13,[r13+10]
       cmp       [r13+1C],r12d
       jg        short M02_L25
M02_L26:
       sub       r12d,[r13+1C]
       test      ebx,ebx
       jg        near ptr M02_L02
M02_L27:
       mov       rbx,[rbp+0C8]
       test      rbx,rbx
       je        near ptr M02_L31
       xor       ecx,ecx
       mov       [rbp+0C8],rcx
       mov       rcx,1FFD3001DA8
       mov       rsi,[rcx]
       mov       ecx,[rbx+8]
       dec       ecx
       or        ecx,0F
       xor       r14d,r14d
       lzcnt     r14d,ecx
       xor       r14d,1F
       add       r14d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+38]
       cmp       dword ptr [rcx+238],7
       jle       near ptr M02_L81
       mov       rcx,[rcx+240]
       mov       rax,[rcx+38]
       test      rax,rax
       je        near ptr M02_L81
M02_L28:
       mov       rax,[rax+10]
       test      rax,rax
       je        near ptr M02_L44
M02_L29:
       xor       r15d,r15d
       mov       r13d,1
       cmp       [rax+8],r14d
       jbe       short M02_L30
       mov       r15d,1
       mov       ecx,10
       shlx      ecx,ecx,r14d
       cmp       [rbx+8],ecx
       jne       near ptr M02_L82
       cmp       r14d,[rax+8]
       jae       near ptr M02_L95
       mov       ecx,r14d
       shl       rcx,4
       lea       r12,[rax+rcx+10]
       mov       rax,[r12]
       mov       [rbp+28],rax
       mov       rcx,r12
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r12+8],ecx
       mov       r12,[rbp+28]
       test      r12,r12
       jne       near ptr M02_L45
M02_L30:
       mov       rcx,1FFD3000C90
       mov       r12,[rcx]
       cmp       byte ptr [r12+9D],0
       jne       near ptr M02_L92
M02_L31:
       mov       rax,rdi
       mov       r8,0EA834DD0FD1B
       cmp       [rbp],r8
       je        short M02_L32
       call      CORINFO_HELP_FAIL_FAST
M02_L32:
       nop
       lea       rsp,[rbp+0E8]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L33:
       mov       r8,[rbp+0B0]
       mov       r8d,[r8+18]
       sub       r8d,[rbp+0A8]
       cmp       r8d,r11d
       jg        near ptr M02_L37
M02_L34:
       mov       r10,[rbp+0B0]
       mov       r10,[r10+8]
       mov       eax,[rbp+0A8]
       test      r10,r10
       je        near ptr M02_L64
       cmp       [r10+8],eax
       jb        near ptr M02_L79
       mov       ecx,eax
       lea       rcx,[r10+rcx*2+10]
       mov       r10d,[r10+8]
       sub       r10d,eax
M02_L35:
       cmp       r8d,r10d
       mov       [rbp+0A0],r11d
       ja        near ptr M02_L80
       mov       [rbp+9C],r8d
       mov       eax,r8d
       lea       r8,[rax+rax]
       mov       [rbp+38],rdx
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       eax,[rbp+9C]
       mov       ecx,eax
       add       ecx,[rbp+0A8]
       mov       [rbp+0A8],ecx
       mov       ecx,[rbp+0A8]
       mov       rdx,[rbp+0B0]
       cmp       ecx,[rdx+18]
       jge       near ptr M02_L65
M02_L36:
       mov       r11d,[rbp+0A0]
       mov       eax,[rbp+9C]
       sub       r11d,eax
       je        near ptr M02_L17
       jmp       near ptr M02_L66
M02_L37:
       mov       [rbp+0A0],r11d
       mov       r8d,r11d
       mov       r11d,[rbp+0A0]
       jmp       near ptr M02_L34
M02_L38:
       mov       [rbp+48],r9
       mov       edx,[r10+r9*4]
       mov       [rbp+0A4],edx
       cmp       dword ptr [rbp+0BC],0
       je        near ptr M02_L70
       mov       rdx,[r13+8]
       cmp       r11d,[rdx+8]
       jae       near ptr M02_L95
       mov       r8d,r11d
       lea       rdx,[rdx+r8*2+10]
       mov       r8d,[rbp+0A4]
       sub       r8d,r11d
       mov       r11d,r8d
       test      r11d,r11d
       je        near ptr M02_L16
M02_L39:
       mov       r8,[rbp+0B0]
       mov       r8d,[r8+18]
       sub       r8d,[rbp+0A8]
       cmp       r8d,r11d
       jg        near ptr M02_L43
       mov       [rbp+94],r8d
M02_L40:
       mov       r8,[rbp+0B0]
       mov       r8,[r8+8]
       mov       r10d,[rbp+0A8]
       test      r8,r8
       je        near ptr M02_L67
       cmp       [r8+8],r10d
       jb        near ptr M02_L79
       mov       eax,r10d
       lea       rax,[r8+rax*2+10]
       mov       r8d,[r8+8]
       sub       r8d,r10d
M02_L41:
       mov       r10d,[rbp+94]
       cmp       r10d,r8d
       mov       [rbp+98],r11d
       ja        near ptr M02_L80
       mov       [rbp+94],r10d
       mov       r8d,r10d
       add       r8,r8
       mov       rcx,rax
       mov       [rbp+30],rdx
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       eax,[rbp+94]
       mov       ecx,eax
       add       ecx,[rbp+0A8]
       mov       [rbp+0A8],ecx
       mov       ecx,[rbp+0A8]
       mov       rdx,[rbp+0B0]
       cmp       ecx,[rdx+18]
       jge       near ptr M02_L68
M02_L42:
       mov       r11d,[rbp+98]
       mov       eax,[rbp+94]
       sub       r11d,eax
       mov       [rbp+98],r11d
       mov       [rbp+94],eax
       je        near ptr M02_L16
       jmp       near ptr M02_L69
M02_L43:
       mov       [rbp+98],r11d
       mov       [rbp+94],r11d
       mov       r11d,[rbp+98]
       jmp       near ptr M02_L40
M02_L44:
       mov       rcx,rsi
       call      qword ptr [7FFCF5EBF5A0]; System.Buffers.SharedArrayPool`1[[System.Int32, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       jmp       near ptr M02_L29
M02_L45:
       mov       rcx,[rsi+10]
       cmp       r14d,[rcx+8]
       jae       near ptr M02_L95
       mov       edx,r14d
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       je        near ptr M02_L83
M02_L46:
       mov       r13,[rax+8]
       test      byte ptr [7FFCF60B41D0],1
       je        near ptr M02_L84
M02_L47:
       cmp       byte ptr [7FFCF583B184],0
       je        near ptr M02_L85
       call      qword ptr [7FFCF5FD75D0]
       mov       edx,eax
M02_L48:
       test      byte ptr [7FFCF60B4060],1
       je        near ptr M02_L87
M02_L49:
       mov       eax,edx
       xor       edx,edx
       div       dword ptr [7FFCF583B178]
       mov       eax,edx
       mov       edx,[r13+8]
       mov       [rbp+5C],edx
       test      edx,edx
       jle       near ptr M02_L91
       mov       [rbp+44],edx
M02_L50:
       cmp       eax,edx
       jae       near ptr M02_L95
       mov       [rbp+7C],eax
       mov       ecx,eax
       mov       r10,[r13+rcx*8+10]
       mov       [rbp+20],r10
       cmp       [r10],r10b
       xor       r9d,r9d
       mov       [rbp+70],r9d
       mov       rcx,r10
       call      qword ptr [7FFCF5E3E328]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rbp+20]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rbp+6C],r8d
       cmp       [rcx+8],r8d
       jbe       short M02_L52
       test      r8d,r8d
       je        near ptr M02_L88
M02_L51:
       movsxd    rdx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp+6C]
       inc       ecx
       mov       rax,[rbp+20]
       mov       [rax+10],ecx
       mov       dword ptr [rbp+70],1
M02_L52:
       mov       rcx,rax
       call      qword ptr [7FFCF58F6820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rbp+70],0
       je        near ptr M02_L89
       mov       r13d,1
M02_L53:
       jmp       near ptr M02_L30
M02_L54:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,0B8F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6088]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L55:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,28F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6088]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L56:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFCF5FD65F8]
       mov       rsi,rax
       mov       ecx,0BF7
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5C76310]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L57:
       mov       r10d,r12d
       or        r10d,eax
       jne       near ptr M02_L79
       xor       r10d,r10d
       xor       eax,eax
       xor       r11d,r11d
       mov       r10,rax
       jmp       near ptr M02_L04
M02_L58:
       lea       rcx,[rbp+0C8]
       mov       edx,r12d
       call      qword ptr [7FFCF5EBF4E0]; System.Collections.Generic.ValueListBuilder`1[[System.Int32, System.Private.CoreLib]].AddWithResize(Int32)
       jmp       near ptr M02_L06
M02_L59:
       mov       rcx,rdi
       call      qword ptr [7FFCF5FD7510]
       mov       rdx,rax
       test      rdx,rdx
       je        near ptr M02_L12
       xor       eax,eax
       jmp       near ptr M02_L11
M02_L60:
       inc       eax
       mov       r8d,[rbp+0C0]
       dec       r8d
       inc       r10d
       mov       rcx,r10
       cmp       ecx,r15d
       mov       [rbp+50],rcx
       jl        near ptr M02_L10
       mov       ecx,[rbp+0D0]
       mov       rdx,[rbp+0D8]
       mov       eax,[rbp+0E0]
       cmp       ecx,eax
       jae       short M02_L61
       mov       eax,ecx
       mov       [rdx+rax*4],r12d
       inc       ecx
       mov       [rbp+0D0],ecx
       jmp       short M02_L62
M02_L61:
       lea       rcx,[rbp+0C8]
       mov       edx,r12d
       call      qword ptr [7FFCF5EBF4E0]; System.Collections.Generic.ValueListBuilder`1[[System.Int32, System.Private.CoreLib]].AddWithResize(Int32)
M02_L62:
       add       r12d,r15d
       sub       ebx,r15d
       jmp       near ptr M02_L13
M02_L63:
       lea       rdx,[rbp+0A8]
       mov       [rsp+20],rdx
       mov       dword ptr [rsp+28],1
       mov       rdx,[rbp+0B0]
       mov       edx,[rdx+1C]
       add       edx,[rbp+0A8]
       lea       r9,[rbp+0B0]
       mov       rcx,rdi
       mov       r8d,[rbp+0BC]
       call      qword ptr [7FFCF5FD6610]
       jmp       near ptr M02_L15
M02_L64:
       test      eax,eax
       jne       near ptr M02_L79
       xor       r10d,r10d
       xor       eax,eax
       mov       rcx,r10
       mov       r10d,eax
       jmp       near ptr M02_L35
M02_L65:
       mov       rcx,rdi
       mov       rdx,[rbp+0B0]
       call      qword ptr [7FFCF5FD7510]
       mov       [rbp+0B0],rax
       xor       r8d,r8d
       mov       [rbp+0A8],r8d
       jmp       near ptr M02_L36
M02_L66:
       movsxd    r8,eax
       mov       rcx,[rbp+38]
       lea       rcx,[rcx+r8*2]
       mov       rdx,rcx
       jmp       near ptr M02_L33
M02_L67:
       test      r10d,r10d
       jne       near ptr M02_L79
       xor       r8d,r8d
       xor       r10d,r10d
       mov       rax,r10
       jmp       near ptr M02_L41
M02_L68:
       mov       rcx,rdi
       mov       rdx,[rbp+0B0]
       call      qword ptr [7FFCF5FD7510]
       mov       [rbp+0B0],rax
       xor       ecx,ecx
       mov       [rbp+0A8],ecx
       jmp       near ptr M02_L42
M02_L69:
       movsxd    rdx,dword ptr [rbp+94]
       mov       r11,[rbp+30]
       lea       r11,[r11+rdx*2]
       mov       rdx,r11
       mov       r11d,[rbp+98]
       jmp       near ptr M02_L39
M02_L70:
       mov       edx,[rbp+0A4]
       sub       edx,r11d
       add       edx,[rbp+0A8]
       mov       [rbp+0A8],edx
       jmp       near ptr M02_L16
M02_L71:
       mov       r9,[rbp+0B0]
       sub       r10d,ecx
       mov       [r9+1C],r10d
M02_L72:
       mov       r10,[rbp+0B0]
       mov       r10,[r10+10]
       mov       [rbp+0B0],r10
       jmp       near ptr M02_L18
M02_L73:
       xor       eax,eax
       mov       [rbp+8C],eax
       mov       rcx,[rbp+0B0]
       mov       edx,[rbp+0A8]
       mov       [rcx+18],edx
       lea       rcx,[r13+10]
       mov       rdx,[rbp+0B0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+0B0]
       mov       ecx,[rcx+1C]
       mov       rdx,[rbp+0B0]
       add       ecx,[rdx+18]
       mov       [r13+1C],ecx
       cmp       dword ptr [rbp+0A8],0
       jne       short M02_L75
       mov       rcx,[rbp+0B0]
       mov       rdx,[rcx+10]
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+0B0],r13
       mov       eax,[rbp+8C]
       jmp       near ptr M02_L20
M02_L74:
       or        r8d,[rbp+88]
       je        short M02_L76
       jmp       short M02_L79
M02_L75:
       mov       eax,[rbp+8C]
       jmp       near ptr M02_L20
M02_L76:
       xor       edx,edx
       xor       r10d,r10d
       jmp       near ptr M02_L21
M02_L77:
       test      eax,eax
       jne       short M02_L79
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       near ptr M02_L22
M02_L78:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5FD61D8]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L79:
       call      qword ptr [7FFCF5A67198]
       int       3
M02_L80:
       call      qword ptr [7FFCF5D2D1A0]
       int       3
M02_L81:
       mov       ecx,7
       call      qword ptr [7FFCF5FD5AB8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M02_L28
M02_L82:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFCF5FD75A0]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rdi
       call      qword ptr [7FFCF5C76310]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M02_L83:
       mov       rcx,rsi
       mov       edx,r14d
       call      qword ptr [7FFCF5FD75B8]
       jmp       near ptr M02_L46
M02_L84:
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFCF58F5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M02_L47
M02_L85:
       mov       ecx,9
       call      qword ptr [7FFCF5FD75E8]
       mov       eax,[rax+10]
       mov       [rbp+74],eax
       mov       ecx,9
       call      qword ptr [7FFCF5FD75E8]
       mov       edx,[rbp+74]
       lea       ecx,[rdx-1]
       mov       [rax+10],ecx
       movzx     eax,dx
       test      eax,eax
       jne       short M02_L86
       call      qword ptr [7FFCF5FD7600]
       mov       edx,eax
       jmp       near ptr M02_L48
M02_L86:
       sar       edx,10
       mov       [rbp+78],edx
       mov       edx,[rbp+78]
       jmp       near ptr M02_L48
M02_L87:
       mov       [rbp+78],edx
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFCF58F5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       edx,[rbp+78]
       jmp       near ptr M02_L49
M02_L88:
       xor       edx,edx
       mov       [rax+14],edx
       jmp       near ptr M02_L51
M02_L89:
       mov       eax,[rbp+7C]
       inc       eax
       mov       ecx,eax
       mov       edx,[rbp+5C]
       cmp       edx,ecx
       jne       short M02_L90
       xor       ecx,ecx
M02_L90:
       mov       r8d,[rbp+44]
       dec       r8d
       mov       [rbp+44],r8d
       mov       eax,ecx
       jne       near ptr M02_L50
M02_L91:
       xor       r13d,r13d
       jmp       near ptr M02_L53
M02_L92:
       cmp       dword ptr [rbx+8],0
       je        near ptr M02_L31
       mov       rcx,rbx
       call      qword ptr [7FFCF5D2D848]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rbp+84],eax
       mov       edx,[rbx+8]
       mov       [rbp+80],edx
       mov       rcx,rsi
       call      qword ptr [7FFCF5D2D848]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,r12
       mov       r8d,[rbp+84]
       mov       r9d,[rbp+80]
       mov       edx,3
       call      qword ptr [7FFCF5FD62F8]
       test      r13d,r15d
       jne       near ptr M02_L31
       mov       rcx,rbx
       call      qword ptr [7FFCF5D2D848]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r13d,eax
       mov       ebx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFCF5D2D848]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r15d,r15d
       jne       short M02_L93
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M02_L94
M02_L93:
       mov       ecx,r14d
       xor       edx,edx
M02_L94:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r12
       mov       edx,r13d
       mov       r8d,ebx
       call      qword ptr [7FFCF5FD7618]
       jmp       near ptr M02_L31
M02_L95:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 3507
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
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,24068190008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD6088]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.Format()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0D8
       lea       rbp,[rsp+110]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L59
       mov       ecx,[rsi+8]
       test      ecx,ecx
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L59
       mov       rcx,2B027C00240
       mov       rdi,[rcx]
       mov       r14,rdi
       mov       rcx,[r14+20]
       mov       [rbp-40],rcx
       cmp       qword ptr [rbp-40],0
       je        near ptr M00_L61
       lea       rcx,[r14+20]
       mov       r8,[rbp-40]
       test      rcx,rcx
       je        near ptr M00_L60
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-40]
       jne       near ptr M00_L61
M00_L00:
       mov       r14,[rbp-40]
M00_L01:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       lea       rdx,[rsi+10]
       mov       eax,[rsi+8]
       test      eax,eax
       jle       short M00_L04
       xor       r8d,r8d
M00_L02:
       mov       r10,[rdx+r8]
       test      r10,r10
       je        short M00_L03
       add       ecx,[r10+8]
       jo        near ptr M00_L65
M00_L03:
       add       r8,8
       dec       eax
       jne       short M00_L02
M00_L04:
       mov       r15d,ecx
       cmp       [r14],r14b
       test      r15d,r15d
       jl        near ptr M00_L63
       mov       rcx,[r14+8]
       mov       ecx,[rcx+8]
       add       ecx,[r14+1C]
       cmp       ecx,r15d
       jl        near ptr M00_L64
M00_L05:
       mov       r8,[r14+8]
       mov       r8d,[r8+8]
       mov       [rbp-0C8],r14
       mov       r8,2B011C00100
       mov       r15,[r8]
       lea       r14,[rsi+10]
       mov       esi,[rsi+8]
       xor       r8d,r8d
       mov       [rbp-48],r8d
       jmp       near ptr M00_L14
M00_L06:
       mov       rdx,offset MT_System.String
       cmp       [r10],rdx
       jne       near ptr M00_L38
       xor       r10d,r10d
M00_L07:
       mov       [rbp-0D8],r10
       test      r10,r10
       jne       near ptr M00_L39
M00_L08:
       mov       r10,rax
       test      r10,r10
       je        short M00_L09
       mov       rdx,offset MT_System.String
       cmp       [r10],rdx
       jne       near ptr M00_L40
       xor       r10d,r10d
M00_L09:
       mov       rdx,r10
       mov       [rbp-0E0],rdx
       test      rdx,rdx
       jne       near ptr M00_L41
       test      rax,rax
       je        near ptr M00_L43
       mov       rcx,offset MT_System.String
       cmp       [rax],rcx
       jne       near ptr M00_L44
M00_L10:
       mov       r13,rax
M00_L11:
       test      r13,r13
       je        near ptr M00_L45
M00_L12:
       cmp       [r13+8],r12d
       jl        near ptr M00_L46
M00_L13:
       mov       rcx,[rbp-0C8]
       mov       rdx,r13
       call      qword ptr [7FFCF5A5F228]; System.Text.StringBuilder.Append(System.String)
M00_L14:
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L20
       mov       r8d,[rbp-48]
       mov       r13,2F0A6BA1478
       mov       edx,r8d
       lea       r12,[r13+rdx*2+0C]
       mov       eax,r8d
       neg       eax
       add       eax,1F
       mov       [rbp-0AC],eax
       mov       r8d,7D
       mov       edx,7B
       mov       rcx,r12
       mov       r9d,eax
       call      qword ptr [7FFCF5B0C630]; System.PackedSpanHelpers.IndexOfAny[[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.PackedSpanHelpers+NopTransform, System.Private.CoreLib]](Int16 ByRef, Int16, Int16, Int32)
       mov       [rbp-98],eax
       test      eax,eax
       jl        near ptr M00_L48
       cmp       eax,[rbp-0AC]
       ja        near ptr M00_L49
       test      eax,eax
       je        short M00_L16
       mov       rdx,[rbp-0C8]
       mov       r8,[rdx+8]
       mov       r10d,[rdx+18]
       mov       [rbp-9C],r10d
       lea       ecx,[r10+rax]
       cmp       ecx,[r8+8]
       ja        near ptr M00_L22
       movsxd    rcx,r10d
       lea       rcx,[r8+rcx*2+10]
       cmp       eax,2
       jle       near ptr M00_L19
       mov       r8d,eax
       add       r8,r8
       mov       rdx,r12
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L15:
       mov       eax,[rbp-98]
       mov       r10d,eax
       add       r10d,[rbp-9C]
       mov       rdx,[rbp-0C8]
       mov       [rdx+18],r10d
M00_L16:
       add       eax,[rbp-48]
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     edx,word ptr [r13+rdx*2+0C]
       mov       ecx,[rbp-48]
       inc       ecx
       mov       [rbp-48],ecx
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       ecx,[rbp-48]
       movzx     eax,word ptr [r13+rcx*2+0C]
       cmp       edx,eax
       je        near ptr M00_L23
       cmp       edx,7B
       jne       near ptr M00_L50
       xor       r12d,r12d
       xor       r8d,r8d
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-60],xmm0
       lea       r10d,[rax-30]
       cmp       r10d,0A
       jae       near ptr M00_L51
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     eax,word ptr [r13+rdx*2+0C]
       cmp       eax,7D
       jne       near ptr M00_L24
M00_L17:
       mov       edx,[rbp-48]
       inc       edx
       mov       [rbp-48],edx
       xor       r13d,r13d
       cmp       r10d,esi
       jae       near ptr M00_L54
       cmp       r10d,esi
       jae       near ptr M00_L56
       mov       edx,r10d
       mov       rax,[r14+rdx*8]
       mov       [rbp-0D0],rax
       mov       [rbp-4C],r8d
       test      r8d,r8d
       jne       short M00_L18
       test      r12d,r12d
       jne       near ptr M00_L08
M00_L18:
       mov       r10,rax
       test      r10,r10
       je        near ptr M00_L07
       jmp       near ptr M00_L06
M00_L19:
       movzx     r8d,word ptr [r12]
       mov       [rcx],r8w
       cmp       eax,2
       je        short M00_L21
       jmp       near ptr M00_L15
M00_L20:
       mov       rcx,[rbp-0C8]
       call      qword ptr [7FFCF5AD2200]; System.Text.StringBuilder.ToString()
       mov       rsi,rax
       jmp       near ptr M00_L57
M00_L21:
       movzx     r8d,word ptr [r12+2]
       mov       [rcx+2],r8w
       jmp       near ptr M00_L15
M00_L22:
       mov       rdx,[rbp-0C8]
       mov       rcx,rdx
       mov       rdx,r12
       mov       r8d,eax
       call      qword ptr [7FFCF5A5F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       mov       eax,[rbp-98]
       jmp       near ptr M00_L16
M00_L23:
       mov       rcx,[rbp-0C8]
       mov       edx,eax
       call      qword ptr [7FFCF5A5F180]; System.Text.StringBuilder.Append(Char)
       mov       ecx,[rbp-48]
       inc       ecx
       mov       [rbp-48],ecx
       jmp       near ptr M00_L14
M00_L24:
       lea       edx,[rax-30]
       cmp       edx,9
       ja        short M00_L27
       jmp       short M00_L26
M00_L25:
       lea       r10d,[r10+r10*4]
       lea       r10d,[rax+r10*2-30]
       mov       [rbp-64],r10d
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     eax,word ptr [r13+rdx*2+0C]
       mov       r10d,[rbp-64]
       jmp       short M00_L24
M00_L26:
       cmp       r10d,0F4240
       jl        short M00_L25
M00_L27:
       cmp       eax,20
       jne       short M00_L28
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     eax,word ptr [r13+rdx*2+0C]
       jmp       short M00_L27
M00_L28:
       cmp       eax,2C
       jne       near ptr M00_L35
M00_L29:
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     eax,word ptr [r13+rdx*2+0C]
       cmp       eax,20
       je        short M00_L29
       cmp       eax,2D
       jne       short M00_L30
       mov       dword ptr [rbp-4C],1
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     eax,word ptr [r13+rdx*2+0C]
       mov       r8d,[rbp-4C]
M00_L30:
       lea       r12d,[rax-30]
       cmp       r12d,0A
       mov       [rbp-64],r10d
       mov       [rbp-4C],r8d
       jb        short M00_L32
       jmp       near ptr M00_L51
M00_L31:
       lea       edx,[r12+r12*4]
       lea       r12d,[rax+rdx*2-30]
M00_L32:
       lea       rdx,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFCF5FC7B28]
       lea       edx,[rax-30]
       cmp       edx,9
       ja        short M00_L33
       cmp       r12d,0F4240
       jl        short M00_L31
M00_L33:
       cmp       eax,20
       je        short M00_L34
       mov       r8d,[rbp-4C]
       mov       r10d,[rbp-64]
       jmp       short M00_L35
M00_L34:
       mov       eax,[rbp-48]
       inc       eax
       mov       [rbp-48],eax
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L52
       cmp       dword ptr [rbp-48],1F
       jae       near ptr M00_L56
       mov       edx,[rbp-48]
       movzx     eax,word ptr [r13+rdx*2+0C]
       jmp       short M00_L33
M00_L35:
       cmp       eax,7D
       je        near ptr M00_L17
       cmp       eax,3A
       jne       near ptr M00_L53
       mov       r9d,[rbp-48]
       mov       [rbp-94],r9d
       mov       [rbp-64],r10d
       mov       [rbp-4C],r8d
M00_L36:
       lea       rdx,[rbp-48]
       mov       rcx,r13
       call      qword ptr [7FFCF5FC7B28]
       cmp       eax,7D
       je        short M00_L37
       cmp       eax,7B
       jne       short M00_L36
       jmp       near ptr M00_L53
M00_L37:
       mov       r9d,[rbp-94]
       inc       r9d
       mov       ecx,[rbp-48]
       mov       [rbp-94],r9d
       sub       ecx,r9d
       mov       r9d,ecx
       lea       rcx,[rbp-60]
       mov       r8d,[rbp-94]
       mov       rdx,r13
       call      qword ptr [7FFCF5FC7B40]
       mov       r8d,[rbp-4C]
       mov       r10d,[rbp-64]
       jmp       near ptr M00_L17
M00_L38:
       mov       rdx,rax
       mov       rcx,offset MT_System.ISpanFormattable
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       r10,rax
       mov       rax,[rbp-0D0]
       jmp       near ptr M00_L07
M00_L39:
       lea       rdx,[rbp-80]
       mov       rcx,[rbp-0C8]
       call      qword ptr [7FFCF5FC7B58]
       vmovdqu   xmm0,xmmword ptr [rbp-60]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       mov       [rsp+20],r15
       lea       r9,[rbp-0C0]
       lea       r8,[rbp-70]
       lea       rdx,[rbp-80]
       mov       rcx,[rbp-0D8]
       mov       r11,7FFCF5830A38
       call      qword ptr [r11]
       test      eax,eax
       mov       rax,[rbp-0D0]
       je        near ptr M00_L08
       mov       r13d,[rbp-70]
       lea       rdx,[rbp-90]
       mov       rcx,[rbp-0C8]
       call      qword ptr [7FFCF5FC7B58]
       cmp       r13d,[rbp-88]
       ja        near ptr M00_L55
       mov       r8d,[rbp-70]
       mov       rcx,[rbp-0C8]
       add       [rcx+18],r8d
       cmp       dword ptr [rbp-4C],0
       je        near ptr M00_L14
       cmp       r12d,[rbp-70]
       jle       near ptr M00_L14
       mov       r8d,r12d
       sub       r8d,[rbp-70]
       mov       rcx,[rbp-0C8]
       mov       edx,20
       call      qword ptr [7FFCF5FC6550]
       jmp       near ptr M00_L14
M00_L40:
       mov       rdx,rax
       mov       rcx,offset MT_System.IFormattable
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       r10,rax
       mov       rax,[rbp-0D0]
       jmp       near ptr M00_L09
M00_L41:
       mov       rdx,[rbp-0E0]
       cmp       dword ptr [rbp-58],0
       je        short M00_L42
       vmovdqu   xmm0,xmmword ptr [rbp-60]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rcx,[rbp-0C0]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       r13,rax
       mov       rdx,[rbp-0E0]
M00_L42:
       mov       rcx,rdx
       mov       r8,r15
       mov       rdx,r13
       mov       r11,7FFCF5830A30
       call      qword ptr [r11]
       mov       r13,rax
       jmp       near ptr M00_L11
M00_L43:
       xor       r13d,r13d
       jmp       near ptr M00_L11
M00_L44:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+8]
       jmp       near ptr M00_L10
M00_L45:
       mov       r13,2F0A6B90008
       jmp       near ptr M00_L12
M00_L46:
       cmp       dword ptr [rbp-4C],0
       je        short M00_L47
       mov       rcx,[rbp-0C8]
       mov       rdx,r13
       call      qword ptr [7FFCF5A5F228]; System.Text.StringBuilder.Append(System.String)
       mov       r8d,r12d
       sub       r8d,[r13+8]
       mov       rcx,[rbp-0C8]
       mov       edx,20
       call      qword ptr [7FFCF5FC6550]
       jmp       near ptr M00_L14
M00_L47:
       mov       r8d,r12d
       sub       r8d,[r13+8]
       mov       rcx,[rbp-0C8]
       mov       edx,20
       call      qword ptr [7FFCF5FC6550]
       jmp       near ptr M00_L13
M00_L48:
       mov       [rbp-0C0],r12
       mov       esi,[rbp-0AC]
       mov       [rbp-0B8],esi
       lea       rdx,[rbp-0C0]
       mov       rcx,[rbp-0C8]
       call      qword ptr [7FFCF5F36CD0]; System.Text.StringBuilder.Append(System.ReadOnlySpan`1<Char>)
       jmp       near ptr M00_L20
M00_L49:
       call      qword ptr [7FFCF5A57198]
       int       3
M00_L50:
       mov       ecx,[rbp-48]
       mov       edx,4B
       call      qword ptr [7FFCF5FC6958]
       int       3
M00_L51:
       mov       ecx,[rbp-48]
       mov       edx,4D
       call      qword ptr [7FFCF5FC6958]
       int       3
M00_L52:
       mov       ecx,[rbp-48]
       mov       edx,4C
       call      qword ptr [7FFCF5FC6958]
       int       3
M00_L53:
       mov       ecx,[rbp-48]
       mov       edx,4C
       call      qword ptr [7FFCF5FC6958]
       int       3
M00_L54:
       call      qword ptr [7FFCF5FC6970]
       int       3
M00_L55:
       call      qword ptr [7FFCF5FC6988]
       int       3
M00_L56:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L57:
       mov       rcx,[rbp-0C8]
       xor       edx,edx
       call      qword ptr [7FFCF5F35368]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,rdi
       mov       rdx,[rbp-0C8]
       call      qword ptr [7FFCF5F35380]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
M00_L58:
       mov       [rbp-0A8],rsi
       mov       rcx,[rbx+90]
       lea       r8,[rbp-0A8]
       mov       rdx,7FFCF5F958E0
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F3ED00]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,0D8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L59:
       mov       rsi,2F0A6B90008
       jmp       short M00_L58
M00_L60:
       call      qword ptr [7FFCF5FC61C0]
       int       3
M00_L61:
       mov       rcx,[r14+18]
       lea       rdx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F35218]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L62
       add       r14,2C
       lock dec  dword ptr [r14]
       jmp       near ptr M00_L00
M00_L62:
       mov       rax,[r14+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r14,rax
       jmp       near ptr M00_L01
M00_L63:
       mov       ecx,13CC2
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       ecx,r15d
       call      qword ptr [7FFCF5FC58C0]
       int       3
M00_L64:
       mov       rcx,r14
       mov       edx,r15d
       call      qword ptr [7FFCF5FC6610]
       jmp       near ptr M00_L05
M00_L65:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       mov       rcx,[rbp-0C8]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFCF5F35368]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,2B027C00240
       mov       rdi,[rcx]
       mov       rcx,rdi
       mov       rdx,[rbp-0C8]
       call      qword ptr [7FFCF5F35380]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,28
       ret
; Total bytes of code 2322
```
```assembly
; System.Text.StringBuilder.Append(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rdx,rdx
       je        short M01_L01
       lea       rax,[rdx+0C]
       mov       r8d,[rdx+8]
       test      r8d,r8d
       je        short M01_L01
       mov       rcx,[rbx+8]
       mov       edx,[rbx+18]
       lea       esi,[rdx+r8]
       cmp       esi,[rcx+8]
       ja        short M01_L03
       movsxd    rdx,edx
       lea       rcx,[rcx+rdx*2+10]
       cmp       r8d,2
       jle       short M01_L02
       mov       r8d,r8d
       add       r8,r8
       mov       rdx,rax
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L00:
       mov       [rbx+18],esi
M01_L01:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L02:
       movzx     edx,word ptr [rax]
       mov       [rcx],dx
       cmp       r8d,2
       jne       short M01_L00
       movzx     eax,word ptr [rax+2]
       mov       [rcx+2],ax
       jmp       short M01_L00
M01_L03:
       mov       rcx,rbx
       mov       rdx,rax
       call      qword ptr [7FFCF5A5F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L01
; Total bytes of code 121
```
```assembly
; System.PackedSpanHelpers.IndexOfAny[[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.PackedSpanHelpers+NopTransform, System.Private.CoreLib]](Int16 ByRef, Int16, Int16, Int32)
       push      rbx
       cmp       r9d,8
       jl        near ptr M02_L07
       mov       rax,rcx
       cmp       r9d,10
       jle       short M02_L04
       vmovd     xmm0,edx
       vpbroadcastb ymm0,xmm0
       vmovd     xmm1,r8d
       vpbroadcastb ymm1,xmm1
       cmp       r9d,20
       jg        near ptr M02_L22
M02_L00:
       add       r9d,0FFFFFFF0
       movsxd    rdx,r9d
       lea       rdx,[rcx+rdx*2]
       cmp       rax,rdx
       cmova     rax,rdx
       vmovups   ymm2,[rax]
       vpackuswb ymm2,ymm2,[rdx]
       vpcmpeqb  ymm0,ymm2,ymm0
       vpcmpeqb  ymm1,ymm2,ymm1
       vpor      ymm0,ymm1,ymm0
       vptest    ymm0,ymm0
       je        near ptr M02_L21
       vpermq    ymm0,ymm0,0D8
       vpmovmskb r8d,ymm0
       tzcnt     r8d,r8d
       cmp       r8d,10
       jge       short M02_L03
M02_L01:
       sub       rax,rcx
       shr       rax,1
       add       eax,r8d
M02_L02:
       vzeroupper
       pop       rbx
       ret
M02_L03:
       mov       rax,rdx
       add       r8d,0FFFFFFF0
       jmp       short M02_L01
M02_L04:
       vmovd     xmm0,edx
       vpbroadcastb xmm0,xmm0
       vmovd     xmm1,r8d
       vpbroadcastb xmm1,xmm1
       lea       eax,[r9-8]
       movsxd    r9,eax
       lea       rax,[rcx+r9*2]
       cmp       rcx,rax
       mov       rdx,rcx
       cmova     rdx,rax
       vmovups   xmm2,[rdx]
       vpackuswb xmm2,xmm2,[rax]
       vpcmpeqb  xmm0,xmm2,xmm0
       vpcmpeqb  xmm1,xmm2,xmm1
       vpor      xmm0,xmm1,xmm0
       vptest    xmm0,xmm0
       je        near ptr M02_L21
       vpmovmskb r8d,xmm0
       tzcnt     r8d,r8d
       cmp       r8d,8
       jge       short M02_L06
M02_L05:
       sub       rdx,rcx
       shr       rdx,1
       lea       eax,[rdx+r8]
       jmp       short M02_L02
M02_L06:
       mov       rdx,rax
       add       r8d,0FFFFFFF8
       jmp       short M02_L05
M02_L07:
       xor       eax,eax
       cmp       r9d,4
       jl        near ptr M02_L19
       add       r9d,0FFFFFFFC
       movsx     r10,word ptr [rcx]
       movsx     r11,dx
       cmp       r10d,r11d
       je        short M02_L08
       movsx     rbx,r8w
       cmp       r10d,ebx
       jne       short M02_L09
M02_L08:
       xor       eax,eax
       vzeroupper
       pop       rbx
       ret
M02_L09:
       movsx     r10,word ptr [rcx+2]
       cmp       r10d,r11d
       je        short M02_L10
       cmp       r10d,ebx
       jne       short M02_L11
M02_L10:
       mov       eax,1
       vzeroupper
       pop       rbx
       ret
M02_L11:
       movsx     r10,word ptr [rcx+4]
       cmp       r10d,r11d
       je        short M02_L12
       cmp       r10d,ebx
       jne       short M02_L13
M02_L12:
       mov       eax,2
       vzeroupper
       pop       rbx
       ret
M02_L13:
       movsx     r10,word ptr [rcx+6]
       cmp       r10d,r11d
       je        short M02_L14
       cmp       r10d,ebx
       jne       short M02_L15
M02_L14:
       mov       eax,3
       jmp       near ptr M02_L02
M02_L15:
       mov       eax,4
       jmp       short M02_L19
M02_L16:
       movsx     rbx,r8w
       cmp       r10d,ebx
       jne       short M02_L18
M02_L17:
       jmp       near ptr M02_L02
M02_L18:
       inc       rax
       test      r9d,r9d
       jg        short M02_L20
       jmp       short M02_L21
M02_L19:
       test      r9d,r9d
       jle       short M02_L21
M02_L20:
       dec       r9d
       movsx     r10,word ptr [rcx+rax*2]
       movsx     r11,dx
       cmp       r10d,r11d
       je        short M02_L17
       jmp       short M02_L16
M02_L21:
       mov       eax,0FFFFFFFF
       jmp       near ptr M02_L02
M02_L22:
       lea       edx,[r9-20]
       movsxd    r8,edx
       lea       rdx,[rax+r8*2]
M02_L23:
       vmovups   ymm2,[rax]
       vpackuswb ymm2,ymm2,[rax+20]
       vpcmpeqb  ymm3,ymm0,ymm2
       vpcmpeqb  ymm2,ymm1,ymm2
       vpor      ymm2,ymm2,ymm3
       vptest    ymm2,ymm2
       jne       short M02_L24
       add       rax,40
       cmp       rax,rdx
       jb        short M02_L23
       jmp       near ptr M02_L00
M02_L24:
       sub       rax,rcx
       shr       rax,1
       vpermq    ymm0,ymm2,0D8
       vpmovmskb ecx,ymm0
       tzcnt     ecx,ecx
       add       eax,ecx
       jmp       near ptr M02_L02
; Total bytes of code 514
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L12
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L12
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M03_L07
       cmp       r8,40
       ja        short M03_L03
M03_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M03_L06
M03_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M03_L02:
       vzeroupper
       ret
M03_L03:
       cmp       r8,800
       ja        near ptr M03_L13
       cmp       r8,100
       jae       near ptr M03_L11
M03_L04:
       mov       r9,r8
       shr       r9,6
M03_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L05
       and       r8,3F
       cmp       r8,10
       ja        short M03_L00
       jmp       short M03_L01
M03_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M03_L01
       jmp       short M03_L08
M03_L07:
       test      r8b,18
       je        short M03_L09
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M03_L02
M03_L08:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M03_L01
M03_L09:
       test      r8b,4
       je        short M03_L10
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       near ptr M03_L02
M03_L10:
       test      r8,r8
       je        near ptr M03_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M03_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M03_L02
M03_L11:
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
       jmp       near ptr M03_L04
M03_L12:
       cmp       rcx,rdx
       jne       short M03_L13
       cmp       [rdx],dl
       jmp       near ptr M03_L02
M03_L13:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF58E66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 348
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M04_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       rsi,rax
M04_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M04_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M04_L03
       cmp       [rdx+8],r8d
       jb        short M04_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M04_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M04_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L02:
       mov       rax,2F0A6B90008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FC62B0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5B0DAD0]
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
       jg        near ptr M05_L06
       cmp       eax,esi
       jl        near ptr M05_L06
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jg        short M05_L01
M05_L00:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M05_L09
       cmp       edx,esi
       jl        near ptr M05_L09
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
       jl        near ptr M05_L10
       cmp       eax,400
       jge       short M05_L03
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M05_L04
M05_L01:
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M05_L07
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M05_L08
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M05_L02:
       cmp       ebp,edx
       ja        near ptr M05_L12
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M05_L00
M05_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFCF5EAED18]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M05_L04:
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
       je        near ptr M05_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M05_L05:
       cmp       esi,r8d
       ja        near ptr M05_L12
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M05_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FC63B8]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B0DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M05_L07:
       test      ecx,ecx
       jne       short M05_L08
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M05_L02
M05_L08:
       call      qword ptr [7FFCF5A57198]
       int       3
M05_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FC6400]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B0DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M05_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5FC6418]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M05_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M05_L05
M05_L12:
       call      qword ptr [7FFCF5D1D1A0]
       int       3
; Total bytes of code 626
```
```assembly
; System.Text.StringBuilder.Append(Char)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       ecx,[rbx+18]
       mov       eax,ecx
       mov       r8,[rbx+8]
       mov       r10d,[r8+8]
       cmp       r10d,eax
       jbe       short M06_L01
       mov       [r8+rax*2+10],dx
       inc       ecx
       mov       [rbx+18],ecx
M06_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M06_L01:
       movzx     edx,dx
       mov       rcx,rbx
       call      qword ptr [7FFCF5A5F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       short M06_L00
; Total bytes of code 60
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M07_L04
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M07_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M07_L01
       cmp       [r10],rcx
       je        short M07_L04
M07_L00:
       cmp       [r10+8],rcx
       je        short M07_L04
       cmp       [r10+10],rcx
       je        short M07_L04
       cmp       [r10+18],rcx
       je        short M07_L04
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M07_L05
       test      r8,r8
       je        short M07_L03
M07_L01:
       cmp       [r10],rcx
       je        short M07_L04
M07_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jg        short M07_L06
M07_L03:
       test      dword ptr [rax],500C0000
       jne       short M07_L07
       xor       edx,edx
M07_L04:
       mov       rax,rdx
       ret
M07_L05:
       cmp       [r10],rcx
       je        short M07_L04
       jmp       short M07_L00
M07_L06:
       cmp       [r10],rcx
       je        short M07_L04
       jmp       short M07_L02
M07_L07:
       jmp       qword ptr [7FFCF5C6D9B0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
; Total bytes of code 121
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M08_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFCF58E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M08_L00:
       mov       rax,2F0A6B90008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.Text.StringBuilder.Append(System.ReadOnlySpan`1<Char>)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,[rdx]
       mov       r8d,[rdx+8]
       mov       rcx,rbx
       mov       rdx,rax
       call      qword ptr [7FFD433E37B0]; Precode of System.Text.StringBuilder.Append(Char ByRef, Int32)
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 36
```
```assembly
; System.Text.StringBuilder.set_Length(Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       test      esi,esi
       jl        short M10_L01
       cmp       esi,[rbx+20]
       jg        short M10_L02
       test      esi,esi
       jne       near ptr M10_L03
       cmp       qword ptr [rbx+10],0
       jne       short M10_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M10_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M10_L01:
       mov       ecx,3AD
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFCF5FC58C0]
       int       3
M10_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FC6400]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B0DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M10_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M10_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FC6550]
       jmp       near ptr M10_L00
M10_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFCF5FC6568]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M10_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M10_L07
       cmp       ecx,400
       jge       short M10_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M10_L06
M10_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5EAED18]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M10_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A55050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M10_L08
M10_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M10_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M10_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M10_L00
; Total bytes of code 399
```
```assembly
; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rcx
       jne       near ptr M11_L10
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rbx+1C]
       mov       rdx,[rdi+8]
       cmp       ecx,[rdx+0C]
       jg        near ptr M11_L11
       cmp       dword ptr [rbx+20],0
       jl        short M11_L02
       cmp       qword ptr [rbx+10],0
       jne       near ptr M11_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M11_L00:
       cmp       qword ptr [rsi+20],0
       jne       near ptr M11_L13
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M11_L12
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       jne       near ptr M11_L13
M11_L01:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M11_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5824000
       call      qword ptr [7FFCF5B07798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FC6400]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B0DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M11_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M11_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FC6550]
       jmp       near ptr M11_L00
M11_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FC6568]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M11_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M11_L07
       cmp       ecx,400
       jge       short M11_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M11_L06
M11_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5EAED18]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M11_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A55050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M11_L08
M11_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M11_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M11_L09:
       mov       ecx,[rdi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M11_L00
M11_L10:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M11_L00
M11_L11:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M11_L12:
       call      qword ptr [7FFCF5FC61C0]
       int       3
M11_L13:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M11_L14
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F353B0]
       jmp       near ptr M11_L01
M11_L14:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M11_L11
; Total bytes of code 543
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
       jne       short M13_L01
       cmp       qword ptr [rdi+10],0
       je        short M13_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M13_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M13_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.FormatCurrentCulture()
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
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+1A8]
       test      r8,r8
       je        near ptr M00_L17
       lea       rbx,[r8+10]
       mov       esi,[r8+8]
M00_L00:
       test      esi,esi
       je        near ptr M00_L20
       mov       r8,213ED002238
       mov       rdi,[r8]
       mov       r8,[rdi+20]
       mov       [rbp-40],r8
       cmp       qword ptr [rbp-40],0
       je        near ptr M00_L22
       lea       r8,[rdi+20]
       mov       rdx,[rbp-40]
       test      r8,r8
       je        near ptr M00_L21
       mov       rcx,r8
       mov       r8,rdx
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-40]
       jne       near ptr M00_L22
M00_L01:
       mov       rdi,[rbp-40]
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdi+1C]
       cmp       ecx,1F
       jl        near ptr M00_L24
M00_L03:
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       mov       [rbp-88],rdi
       mov       rcx,213ED002250
       mov       rdi,[rcx]
       mov       rcx,213ED002240
       mov       r14,[rcx]
       test      rdi,rdi
       je        near ptr M00_L25
M00_L04:
       mov       r15,[r14+8]
       mov       rcx,[r15+8]
       cmp       byte ptr [r14+19],0
       je        near ptr M00_L26
       mov       rcx,25482051454
       mov       edx,36D5A749
       mov       r11d,7B9EEB3E
       mov       eax,7
       xchg      ax,ax
M00_L05:
       add       edx,[rcx]
       mov       r8d,[rcx+4]
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       add       r8d,edx
       mov       edx,r11d
       xor       edx,r8d
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       rol       edx,13
       mov       r11d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,edx
       mov       edx,r11d
       mov       r11d,r8d
       jne       short M00_L05
       add       edx,[rcx]
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       mov       ecx,[rcx+2]
       shr       ecx,8
       or        ecx,80000000
       shr       ecx,8
       add       ecx,edx
       mov       edx,r11d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r13d,ecx
       rol       r13d,14
       add       r13d,edx
       rol       edx,9
       xor       edx,r13d
       rol       r13d,1B
       add       r13d,edx
       mov       r12d,edx
       rol       r12d,13
       xor       r13d,r12d
M00_L06:
       mov       r12,[r15+8]
       mov       r8,[r15+10]
       mov       edx,r13d
       imul      rdx,[r15+28]
       shr       rdx,20
       inc       rdx
       mov       ecx,[r8+8]
       imul      rdx,rcx
       shr       rdx,20
       cmp       edx,[r8+8]
       jae       near ptr M00_L38
       mov       edx,edx
       mov       rax,[r8+rdx*8+10]
       test      rax,rax
       je        near ptr M00_L37
       test      r12,r12
       je        near ptr M00_L18
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r12],r8
       jne       near ptr M00_L18
M00_L07:
       cmp       r13d,[rax+20]
       jne       near ptr M00_L27
       mov       [rbp-98],rax
       mov       rdx,[rax+8]
       mov       r8,25482051448
       cmp       rdx,r8
       jne       near ptr M00_L28
       mov       r12d,1
M00_L08:
       test      r12d,r12d
       je        near ptr M00_L31
M00_L09:
       mov       rax,[rbp-98]
       mov       rdx,[rax+10]
       mov       [rbp-48],rdx
M00_L10:
       mov       rdi,[rbp-48]
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+38]
       cmp       dword ptr [rcx+238],2
       jle       short M00_L13
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M00_L13
M00_L11:
       mov       rdx,[rax+10]
       test      rdx,rdx
       jne       short M00_L12
       mov       rdx,213ED000110
       mov       rdx,[rdx]
       test      rdx,rdx
       jne       short M00_L12
       mov       rdx,213ED0000F0
       mov       rdx,[rdx]
       test      rdx,rdx
       je        short M00_L14
M00_L12:
       mov       [rbp-80],rbx
       mov       [rbp-78],esi
       lea       r9,[rbp-80]
       mov       r8,rdi
       mov       rcx,[rbp-88]
       call      qword ptr [7FFCF5F5EF58]; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AE2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-90],rax
       jmp       short M00_L15
M00_L13:
       mov       ecx,2
       call      qword ptr [7FFCF5FD5CB0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M00_L11
M00_L14:
       call      qword ptr [7FFCF5B15E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       mov       rdx,rax
       jmp       short M00_L12
M00_L15:
       call      M00_L39
       nop
       mov       rbx,[rbp-90]
M00_L16:
       mov       [rbp-70],rbx
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       lea       r8,[rbp-70]
       mov       rdx,7FFCF5FC7440
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F5F150]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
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
M00_L17:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L18:
       cmp       r13d,[rax+20]
       jne       near ptr M00_L36
       mov       [rbp-98],rax
       mov       rdx,[rax+8]
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r12],r8
       jne       near ptr M00_L32
       mov       r8,25482051448
       cmp       rdx,r8
       jne       near ptr M00_L33
       mov       r10d,1
M00_L19:
       test      r10d,r10d
       je        near ptr M00_L35
       jmp       near ptr M00_L09
M00_L20:
       mov       rbx,25482040008
       jmp       near ptr M00_L16
M00_L21:
       call      qword ptr [7FFCF5FD6268]
       int       3
M00_L22:
       mov       rcx,[rdi+18]
       lea       rdx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F560B8]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L23
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L01
M00_L23:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L24:
       mov       rcx,rdi
       mov       edx,1F
       call      qword ptr [7FFCF5FD6790]
       jmp       near ptr M00_L03
M00_L25:
       mov       rcx,offset MT_System.Func<System.String, System.Text.CompositeFormat>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,213ED002248
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       call      qword ptr [7FFCF58F6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,213ED002250
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L04
M00_L26:
       mov       rdx,25482051448
       mov       r11,7FFCF5840A38
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L06
M00_L27:
       mov       [rbp-98],rax
       jmp       short M00_L31
M00_L28:
       test      rdx,rdx
       je        short M00_L29
       cmp       dword ptr [rdx+8],1F
       je        short M00_L30
M00_L29:
       xor       r12d,r12d
       jmp       near ptr M00_L08
M00_L30:
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,25482051454
       call      qword ptr [7FFCF58FFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r12d,eax
       jmp       near ptr M00_L08
M00_L31:
       mov       rax,[rbp-98]
       mov       rax,[rax+18]
       test      rax,rax
       jne       near ptr M00_L07
       jmp       short M00_L37
M00_L32:
       mov       rcx,r12
       mov       r8,25482051448
       mov       r11,7FFCF5840A40
       call      qword ptr [r11]
       mov       r10d,eax
       jmp       near ptr M00_L19
M00_L33:
       test      rdx,rdx
       je        short M00_L34
       cmp       dword ptr [rdx+8],1F
       jne       short M00_L34
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,25482051454
       call      qword ptr [7FFCF58FFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10d,eax
       jmp       near ptr M00_L19
M00_L34:
       xor       ecx,ecx
       mov       r10d,ecx
       jmp       near ptr M00_L19
M00_L35:
       mov       rax,[rbp-98]
M00_L36:
       mov       rax,[rax+18]
       test      rax,rax
       jne       near ptr M00_L18
M00_L37:
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rdx,25482051448
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       dword ptr [rsp+30],1
       lea       r9,[rbp-48]
       mov       [rsp+38],r9
       mov       [rsp+20],rax
       mov       r9d,r13d
       shl       r9,20
       or        r9,1
       mov       rdx,r15
       mov       r8,25482051448
       mov       rcx,r14
       call      qword ptr [7FFCF5C7C7C8]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       jmp       near ptr M00_L10
M00_L38:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L39:
       sub       rsp,48
       mov       rcx,[rbp-88]
       cmp       dword ptr [rcx+20],0
       jge       short M00_L40
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6448]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L40:
       cmp       qword ptr [rcx+10],0
       jne       short M00_L41
       xor       edx,edx
       mov       [rcx+18],rdx
       jmp       near ptr M00_L47
M00_L41:
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       mov       ebx,edx
       neg       ebx
       test      ebx,ebx
       jle       near ptr M00_L43
       mov       ecx,ebx
       mov       rdx,254820514E0
       call      qword ptr [7FFCF5B1DAA0]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       mov       rcx,[rbp-88]
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       r9d,r8d
       mov       eax,ebx
       add       r9,rax
       mov       eax,[rdx+8]
       cmp       r9,rax
       ja        short M00_L42
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-68],xmm0
       lea       rcx,[rbp-68]
       mov       r9d,ebx
       call      qword ptr [7FFCF5FD79F0]
       vmovdqu   xmm0,xmmword ptr [rbp-68]
       vmovdqu   xmmword ptr [rbp-58],xmm0
       lea       rcx,[rbp-58]
       xor       edx,edx
       call      qword ptr [7FFCF5F55080]
       mov       rcx,[rbp-88]
       add       [rcx+18],ebx
       jmp       near ptr M00_L47
M00_L42:
       mov       rcx,[rbp-88]
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FD66B8]
       jmp       near ptr M00_L47
M00_L43:
       xor       edx,edx
       call      qword ptr [7FFCF5FD6760]
       mov       rbx,rax
       mov       rcx,[rbp-88]
       cmp       rbx,rcx
       je        near ptr M00_L46
       call      qword ptr [7FFCF5F56298]; System.Text.StringBuilder.get_Capacity()
       mov       esi,eax
       mov       rcx,[rbp-88]
       call      qword ptr [7FFCF5FD7A08]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       ecx,66666667
       mov       eax,ecx
       imul      edx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,1
       add       ecx,edx
       mov       rax,[rbp-88]
       mov       rdx,[rax+8]
       mov       edx,[rdx+8]
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       esi,ecx
       cmovg     esi,ecx
       mov       ecx,esi
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L44
       xor       edx,edx
       call      qword ptr [7FFCF5B1F030]; System.GC.AllocateUninitializedArray[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rax,[rbp-88]
       lea       rcx,[rax+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L45
M00_L44:
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L45:
       mov       rdx,[rbx+10]
       mov       rax,[rbp-88]
       lea       rcx,[rax+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+1C]
       mov       rax,[rbp-88]
       mov       [rax+1C],ecx
       mov       rcx,rax
M00_L46:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rcx+18],edx
M00_L47:
       mov       rdx,213ED002238
       mov       rcx,[rdx]
       mov       rdx,[rbp-88]
       call      qword ptr [7FFCF5F56250]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,48
       ret
; Total bytes of code 1946
```
```assembly
; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-20],rax
       mov       rax,r8
M01_L00:
       mov       rbx,[r9]
       mov       esi,[r9+8]
       test      rax,rax
       je        near ptr M01_L03
       cmp       esi,[rax+20]
       jl        near ptr M01_L04
       cmp       esi,2
       jbe       short M01_L02
       test      esi,esi
       je        near ptr M01_L05
       mov       r8,[rbx]
       cmp       esi,1
       jbe       near ptr M01_L05
       mov       r9,[rbx+8]
       cmp       esi,2
       jbe       near ptr M01_L05
       mov       r10,[rbx+10]
       mov       [rbp-20],rbx
       mov       [rbp-18],esi
       lea       r11,[rbp-20]
       mov       [rsp+38],r11
       mov       [rsp+20],r8
       mov       [rsp+28],r9
       mov       [rsp+30],r10
       mov       r8,rdx
       mov       r9,rax
       mov       rdx,7FFCF5FC6A78
       call      qword ptr [7FFCF5F5F060]; System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)
M01_L01:
       nop
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       r9d,esi
       lea       r8,[7FFCF60276C8]
       mov       r8d,[r8+r9*4]
       lea       r10,[M01_L00]
       add       r8,r10
       jmp       r8
       xor       r8d,r8d
       mov       [rsp+20],r8d
       mov       [rsp+28],r8d
       mov       [rbp-20],rbx
       mov       [rbp-18],r8d
       lea       r8,[rbp-20]
       mov       [rsp+30],r8
       mov       r8,rax
       xor       r9d,r9d
       call      qword ptr [7FFCF5FD67A8]
       jmp       short M01_L01
M01_L03:
       mov       ecx,3B9
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rcx,rax
       call      qword ptr [7FFCF5FD5998]
       int       3
M01_L04:
       call      qword ptr [7FFCF5FD67C0]
       int       3
       mov       r8,[rbx]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       [rsp+30],r9d
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],1
       lea       r9,[rbp-20]
       mov       [rsp+38],r9
       mov       [rsp+20],r8
       mov       r8,rdx
       mov       r9,rax
       mov       rdx,7FFCF5FC6CE8
       call      qword ptr [7FFCF5F5F0C0]
       jmp       near ptr M01_L01
       mov       r9,[rbx]
       mov       r8,[rbx+8]
       xor       r10d,r10d
       mov       [rsp+30],r10d
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],2
       lea       r10,[rbp-20]
       mov       [rsp+38],r10
       mov       [rsp+20],r9
       mov       [rsp+28],r8
       mov       r9,rax
       mov       r8,rdx
       mov       rdx,7FFCF5FC6BB0
       call      qword ptr [7FFCF5F5F090]
       jmp       near ptr M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 405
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
       mov       rax,25482040008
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
       call      qword ptr [7FFCF5FD6280]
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
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFD433E1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M03_L01
       cmp       [rax],ecx
       jle       short M03_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M03_L03
M03_L00:
       add       rsp,20
       pop       rbx
       ret
M03_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M03_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M03_L00
M03_L02:
       cmp       [rax+4],edx
       jle       short M03_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M03_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M03_L03
       jmp       short M03_L00
M03_L03:
       mov       ecx,ebx
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       push      rsi
       push      rbx
       sub       rsp,28
       call      qword ptr [7FFD433C97E8]
       mov       rbx,rax
       mov       rsi,rbx
       call      qword ptr [7FFD433E0A30]
       mov       rdx,rax
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFD433E1BD0]
       mov       rax,[rbx]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFD433DF418]
       int       3
; Total bytes of code 61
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
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)]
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
; DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		return _cache.GetOrAdd(format, static value => CompositeFormat.Parse(value));
; 		                                               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,[rbp+18]
       call      qword ptr [7FFCF5D25518]; System.Text.CompositeFormat.Parse(System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M08_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFCF5FD5E00]
       int       3
; Total bytes of code 44
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rdi,rdx
       mov       rbx,r8
       cmp       rbx,8
       jb        near ptr M09_L14
       cmp       rsi,rdi
       je        near ptr M09_L04
       cmp       rbx,20
       jae       near ptr M09_L06
       mov       rcx,7FFCF5FCB668
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rbx,10
       jae       short M09_L01
       mov       rcx,7FFCF5FCB680
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFCF5FCB684
       call      CORINFO_HELP_COUNTPROFILE32
       add       rbx,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rdi]
       mov       rax,[rsi+rbx]
       sub       rax,[rdi+rbx]
       or        rcx,rax
       sete      bl
       movzx     ebx,bl
M09_L00:
       mov       rcx,7FFCF5FCB64C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L01:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFF0
       je        short M09_L03
       vmovups   xmm0,[rsi]
       vpcmpeqb  xmm0,xmm0,[rdi]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M09_L05
M09_L02:
       add       rbp,10
       cmp       rbx,rbp
       ja        near ptr M09_L18
       mov       rcx,7FFCF5FCB66C
       call      CORINFO_HELP_COUNTPROFILE32
M09_L03:
       vmovups   xmm0,[rsi+rbx]
       vpcmpeqb  xmm0,xmm0,[rdi+rbx]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M09_L10
       mov       rcx,7FFCF5FCB670
       call      CORINFO_HELP_COUNTPROFILE32
M09_L04:
       mov       rcx,7FFCF5FCB650
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L05:
       mov       rcx,7FFCF5FCB67C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L09
M09_L06:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFE0
       je        near ptr M09_L12
       vmovups   ymm0,[rsi]
       vpcmpeqb  ymm0,ymm0,[rdi]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M09_L08
M09_L07:
       add       rbp,20
       cmp       rbx,rbp
       jbe       short M09_L11
       mov       rcx,7FFCF5FCB660
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   ymm0,[rsi+rbp]
       vpcmpeqb  ymm0,ymm0,[rdi+rbp]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       je        short M09_L07
M09_L08:
       mov       rcx,7FFCF5FCB664
       call      CORINFO_HELP_COUNTPROFILE32
M09_L09:
       mov       rcx,7FFCF5FCB688
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L10:
       mov       rcx,7FFCF5FCB674
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L09
M09_L11:
       mov       rcx,7FFCF5FCB654
       call      CORINFO_HELP_COUNTPROFILE32
M09_L12:
       vmovups   ymm0,[rsi+rbx]
       vpcmpeqb  ymm0,ymm0,[rdi+rbx]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M09_L13
       mov       rcx,7FFCF5FCB658
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L04
M09_L13:
       mov       rcx,7FFCF5FCB65C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L09
M09_L14:
       cmp       rbx,4
       jb        short M09_L15
       mov       rcx,7FFCF5FCB648
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx-4]
       mov       eax,[rsi]
       sub       eax,[rdi]
       mov       edx,[rsi+rcx]
       sub       edx,[rdi+rcx]
       or        eax,edx
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M09_L00
M09_L15:
       xor       ebp,ebp
       mov       r14,rbx
       and       r14,2
       je        short M09_L16
       mov       rcx,7FFCF5FCB640
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ebp,word ptr [rsi]
       movzx     ecx,word ptr [rdi]
       sub       ebp,ecx
M09_L16:
       test      bl,1
       je        short M09_L17
       mov       rcx,7FFCF5FCB644
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ecx,byte ptr [rsi+r14]
       movzx     eax,byte ptr [rdi+r14]
       sub       ecx,eax
       or        ebp,ecx
M09_L17:
       test      ebp,ebp
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M09_L00
M09_L18:
       mov       rcx,7FFCF5FCB678
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   xmm0,[rsi+rbp]
       vpcmpeqb  xmm0,xmm0,[rdi+rbp]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M09_L05
       jmp       near ptr M09_L02
; Total bytes of code 686
```
```assembly
; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-58],rax
       mov       [rbp-38],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       movzx     r9d,r9b
       mov       r11,[rbp+18]
       mov       r11,[r11+8]
       mov       [rbp-58],r11
       mov       eax,[rbp+2C]
       test      r9d,r9d
       je        near ptr M10_L20
M10_L00:
       mov       [rbp-3C],eax
M10_L01:
       mov       rax,[rbp+18]
       mov       rcx,[rax+18]
       mov       [rbp-60],rcx
       mov       r8,[rbp+10]
       cmp       [r8],r8d
       mov       rax,[rbp+18]
       mov       r10,[rax+10]
       mov       rax,[rbp+18]
       mov       r9d,[rbp-3C]
       imul      r9,[rax+28]
       shr       r9,20
       inc       r9
       mov       r11d,[r10+8]
       mov       ebx,r11d
       imul      r9,rbx
       shr       r9,20
       mov       eax,r9d
       xor       edx,edx
       div       dword ptr [rcx+8]
       mov       [rbp-40],edx
       cmp       r9d,r11d
       jae       near ptr M10_L27
       mov       ecx,r9d
       lea       rbx,[r10+rcx*8+10]
       xor       esi,esi
       xor       edi,edi
       xor       ecx,ecx
       mov       [rbp-48],ecx
       cmp       byte ptr [rbp+40],0
       je        short M10_L02
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M10_L13
       mov       rcx,[rbp-60]
       mov       edx,[rbp-40]
       mov       rcx,[rcx+rdx*8+10]
       lea       rdx,[rbp-48]
       call      qword ptr [7FFD6D981D58]; Precode of System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
M10_L02:
       mov       rcx,[rbp+18]
       mov       r8,[rbp+10]
       cmp       rcx,[r8+8]
       jne       near ptr M10_L05
       xor       r14d,r14d
       mov       r15,[rbx]
       test      r15,r15
       jne       near ptr M10_L08
M10_L03:
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981558]
       mov       rcx,rax
       call      qword ptr [7FFD6D981288]; CORINFO_HELP_NEWFAST
       mov       r15,rax
       mov       r13,[rbx]
       lea       rcx,[r15+8]
       mov       rdx,[rbp+20]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+18]
       mov       rdx,r13
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-3C]
       mov       [r15+20],ecx
       mov       rcx,rbx
       mov       rdx,r15
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+20]
       mov       eax,[rcx+8]
       cmp       [rbp-40],eax
       jae       near ptr M10_L13
       mov       eax,[rbp-40]
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M10_L14
       mov       [rcx],eax
       mov       r8,[rbp+10]
       cmp       eax,[r8+10]
       jg        near ptr M10_L15
M10_L04:
       cmp       r14d,64
       jbe       near ptr M10_L17
       jmp       near ptr M10_L16
M10_L05:
       mov       rcx,[r8+8]
       mov       [rbp+18],rcx
       mov       rcx,[rbp-58]
       mov       r11,[rbp+18]
       cmp       rcx,[r11+8]
       je        near ptr M10_L23
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+8]
       mov       [rbp-58],rcx
       cmp       byte ptr [r8+19],0
       jne       short M10_L06
       mov       r8,[rbp+10]
       mov       rcx,[r8]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M10_L07
M10_L06:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M10_L07:
       mov       [rbp-3C],eax
       mov       r8,[rbp+10]
       jmp       near ptr M10_L23
M10_L08:
       mov       ecx,[rbp-3C]
       cmp       ecx,[r15+20]
       jne       short M10_L09
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981500]
       mov       rcx,rax
       call      qword ptr [7FFD6D981AE8]
       mov       rdx,[r15+8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       r8,[rbp+20]
       call      qword ptr [rax]
       test      eax,eax
       mov       r8,[rbp+10]
       jne       short M10_L10
M10_L09:
       inc       r14d
       mov       r15,[r15+18]
       test      r15,r15
       jne       short M10_L08
       jmp       near ptr M10_L03
M10_L10:
       cmp       byte ptr [rbp+38],0
       je        short M10_L11
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M10_L12
M10_L11:
       mov       rdx,[r15+10]
       mov       rcx,[rbp+48]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
M10_L12:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       jmp       near ptr M10_L24
M10_L13:
       call      qword ptr [7FFD6D981258]
       int       3
M10_L14:
       call      qword ptr [7FFD6D981250]
       int       3
M10_L15:
       mov       esi,1
       jmp       near ptr M10_L04
M10_L16:
       mov       rcx,[rbp-58]
       call      qword ptr [7FFD6D981C10]
       mov       ecx,1
       test      rax,rax
       cmovne    edi,ecx
M10_L17:
       mov       r8,[rbp+10]
       cmp       byte ptr [rbp-48],0
       je        short M10_L18
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M10_L27
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
       mov       r8,[rbp+10]
M10_L18:
       mov       ecx,esi
       or        ecx,edi
       jne       short M10_L25
M10_L19:
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L20:
       cmp       byte ptr [rcx+19],0
       jne       short M10_L21
       mov       rcx,[rbp+10]
       mov       rcx,[rcx]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M10_L22
M10_L21:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M10_L22:
       mov       rcx,[rbp+10]
       jmp       near ptr M10_L00
M10_L23:
       call      M10_L28
       jmp       near ptr M10_L01
M10_L24:
       call      M10_L28
       jmp       short M10_L26
M10_L25:
       mov       rcx,r8
       mov       rdx,[rbp+18]
       mov       r8d,esi
       mov       r9d,edi
       call      qword ptr [7FFD6D982430]
       jmp       near ptr M10_L19
M10_L26:
       mov       eax,[rbp-4C]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L27:
       call      qword ptr [7FFD6D981258]
       int       3
M10_L28:
       sub       rsp,28
       cmp       byte ptr [rbp-48],0
       je        short M10_L29
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       short M10_L30
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
M10_L29:
       nop
       add       rsp,28
       ret
M10_L30:
       call      qword ptr [7FFD6D981258]
       int       3
; Total bytes of code 950
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M11_L00
       add       rsp,28
       ret
M11_L00:
       call      qword ptr [7FFD433F1910]
       int       3
; Total bytes of code 20
```
```assembly
; System.Text.StringBuilder.get_Capacity()
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       add       eax,[rcx+1C]
       ret
; Total bytes of code 11
```
```assembly
; System.GC.AllocateUninitializedArray[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       sub       rsp,28
       movzx     edx,dl
       test      edx,edx
       jne       short M13_L00
       cmp       ecx,400
       jl        short M13_L01
M13_L00:
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)]
       add       rsp,28
       jmp       qword ptr [rax]
M13_L01:
       movsxd    rcx,ecx
       call      qword ptr [7FFD433D6B28]
       nop
       add       rsp,28
       ret
; Total bytes of code 48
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
       jne       short M14_L01
       xor       ebp,ebp
       xor       r14d,r14d
M14_L00:
       test      rbx,rbx
       jne       near ptr M14_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M14_L10
M14_L01:
       test      rbx,rbx
       jne       short M14_L04
       mov       rcx,7FFCF5FEA6A4
       call      CORINFO_HELP_COUNTPROFILE32
M14_L02:
       mov       rcx,7FFCF5FEA6AC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M14_L08
       xor       r14d,r14d
M14_L03:
       mov       rbp,rsi
       jmp       short M14_L00
M14_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M14_L05
       mov       rcx,7FFCF5FEA6A0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L02
M14_L05:
       cmp       dword ptr [r15+4],18
       je        short M14_L06
       mov       rcx,7FFCF5FEA69C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L02
M14_L06:
       cmp       edi,[rsi+8]
       jbe       short M14_L07
       mov       rcx,7FFCF5FEA698
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L02
M14_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M14_L13
       mov       rcx,7FFCF5FEA694
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M14_L02
M14_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M14_L03
M14_L09:
       mov       rcx,7FFCF5FEA6B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M14_L12
       xor       r15d,r15d
M14_L10:
       mov       rcx,7FFCF5FEA6B4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F56EE0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M14_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M14_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M14_L10
M14_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M14_L15
       mov       rcx,7FFCF5FEA690
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M14_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M14_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M14_L11
M14_L14:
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
       jmp       qword ptr [7FFCF5EBEAF0]
M14_L15:
       mov       rcx,7FFCF5FEA6A8
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M14_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M14_L11
M14_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M14_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rax
       jne       near ptr M15_L13
       mov       rbp,[rbx+8]
       mov       eax,[rbp+8]
       mov       ecx,[rbx+1C]
       add       eax,ecx
       mov       rdx,[rdi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M15_L14
       cmp       dword ptr [rbx+20],0
       jl        near ptr M15_L11
       cmp       qword ptr [rbx+10],0
       je        near ptr M15_L08
       mov       eax,ecx
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M15_L07
       mov       rdi,rbx
       test      ecx,ecx
       jle       short M15_L01
M15_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M15_L00
M15_L01:
       cmp       rdi,rbx
       je        near ptr M15_L06
       add       ecx,[rbp+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       eax,[rbp+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M15_L02
       cmp       ecx,400
       jge       short M15_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M15_L04
M15_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M15_L05
M15_L03:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF240]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M15_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
M15_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M15_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M15_L09
M15_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rbp+8]
       cmp       rcx,r8
       ja        near ptr M15_L12
       mov       edx,edx
       lea       rcx,[rbp+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D2C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M15_L09
M15_L08:
       xor       ecx,ecx
       mov       [rbx+18],rcx
M15_L09:
       cmp       qword ptr [rsi+20],0
       jne       near ptr M15_L16
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M15_L15
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       jne       near ptr M15_L16
M15_L10:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M15_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6448]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M15_L12:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFCF5FD66B8]
       jmp       near ptr M15_L09
M15_L13:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M15_L09
M15_L14:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M15_L15:
       call      qword ptr [7FFCF5FD6268]
       int       3
M15_L16:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M15_L17
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F56280]
       jmp       near ptr M15_L10
M15_L17:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M15_L14
; Total bytes of code 578
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.FormatInvariant()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,98
       lea       rbp,[rsp+0D0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+1A8]
       test      r8,r8
       je        near ptr M00_L12
       lea       rbx,[r8+10]
       mov       esi,[r8+8]
M00_L00:
       test      esi,esi
       je        near ptr M00_L15
       mov       r8,217A7400240
       mov       rdi,[r8]
       mov       r8,[rdi+20]
       mov       [rbp-40],r8
       cmp       qword ptr [rbp-40],0
       je        near ptr M00_L17
       lea       r8,[rdi+20]
       mov       rdx,[rbp-40]
       test      r8,r8
       je        near ptr M00_L16
       mov       rcx,r8
       mov       r8,rdx
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-40]
       jne       near ptr M00_L17
M00_L01:
       mov       rdi,[rbp-40]
M00_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       add       ecx,[rdi+1C]
       cmp       ecx,1F
       jl        near ptr M00_L19
M00_L03:
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       mov       [rbp-78],rdi
       mov       rcx,217A7400258
       mov       rdi,[rcx]
       mov       rcx,217A7400248
       mov       r14,[rcx]
       test      rdi,rdi
       je        near ptr M00_L20
M00_L04:
       mov       r15,[r14+8]
       mov       rcx,[r15+8]
       cmp       byte ptr [r14+19],0
       je        near ptr M00_L21
       mov       rcx,258261E1454
       mov       edx,0A92CB74C
       mov       r11d,2A418F42
       mov       eax,7
M00_L05:
       add       edx,[rcx]
       mov       r8d,[rcx+4]
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       add       r8d,edx
       mov       edx,r11d
       xor       edx,r8d
       rol       r8d,14
       add       r8d,edx
       rol       edx,9
       xor       edx,r8d
       rol       r8d,1B
       add       r8d,edx
       rol       edx,13
       mov       r11d,r8d
       add       rcx,8
       dec       eax
       mov       r8d,edx
       mov       edx,r11d
       mov       r11d,r8d
       jne       short M00_L05
       add       edx,[rcx]
       xor       r11d,edx
       rol       edx,14
       add       edx,r11d
       rol       r11d,9
       xor       r11d,edx
       rol       edx,1B
       add       edx,r11d
       rol       r11d,13
       mov       ecx,[rcx+2]
       shr       ecx,8
       or        ecx,80000000
       shr       ecx,8
       add       ecx,edx
       mov       edx,r11d
       xor       edx,ecx
       rol       ecx,14
       add       ecx,edx
       rol       edx,9
       xor       edx,ecx
       rol       ecx,1B
       add       ecx,edx
       rol       edx,13
       xor       edx,ecx
       mov       r13d,ecx
       rol       r13d,14
       add       r13d,edx
       rol       edx,9
       xor       edx,r13d
       rol       r13d,1B
       add       r13d,edx
       mov       r12d,edx
       rol       r12d,13
       xor       r13d,r12d
M00_L06:
       mov       r12,[r15+8]
       mov       r8,[r15+10]
       mov       edx,r13d
       imul      rdx,[r15+28]
       shr       rdx,20
       inc       rdx
       mov       ecx,[r8+8]
       imul      rdx,rcx
       shr       rdx,20
       cmp       edx,[r8+8]
       jae       near ptr M00_L33
       mov       edx,edx
       mov       rax,[r8+rdx*8+10]
       test      rax,rax
       je        near ptr M00_L32
       test      r12,r12
       je        near ptr M00_L13
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r12],r8
       jne       near ptr M00_L13
M00_L07:
       cmp       r13d,[rax+20]
       jne       near ptr M00_L22
       mov       [rbp-88],rax
       mov       rdx,[rax+8]
       mov       r8,258261E1448
       cmp       rdx,r8
       jne       near ptr M00_L23
       mov       r12d,1
M00_L08:
       test      r12d,r12d
       je        near ptr M00_L26
M00_L09:
       mov       rax,[rbp-88]
       mov       rdx,[rax+10]
       mov       [rbp-48],rdx
M00_L10:
       mov       r8,[rbp-48]
       xor       r9d,r9d
       mov       [rbp-48],r9
       mov       [rbp-70],rbx
       mov       [rbp-68],esi
       lea       r9,[rbp-70]
       mov       rdx,21791400100
       mov       rdx,[rdx]
       mov       rcx,[rbp-78]
       call      qword ptr [7FFCF5F6EF28]; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AF2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-80],rax
       call      M00_L34
       nop
       mov       rbx,[rbp-80]
M00_L11:
       mov       [rbp-60],rbx
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       lea       r8,[rbp-60]
       mov       rdx,7FFCF5FD85C8
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F6F120]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,98
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L12:
       xor       ebx,ebx
       xor       esi,esi
       jmp       near ptr M00_L00
M00_L13:
       cmp       r13d,[rax+20]
       jne       near ptr M00_L31
       mov       [rbp-88],rax
       mov       rdx,[rax+8]
       mov       r8,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [r12],r8
       jne       near ptr M00_L27
       mov       r8,258261E1448
       cmp       rdx,r8
       jne       near ptr M00_L28
       mov       r10d,1
M00_L14:
       test      r10d,r10d
       je        near ptr M00_L30
       jmp       near ptr M00_L09
M00_L15:
       mov       rbx,258261D0008
       jmp       near ptr M00_L11
M00_L16:
       call      qword ptr [7FFCF5FE6268]
       int       3
M00_L17:
       mov       rcx,[rdi+18]
       lea       rdx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F65710]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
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
       mov       rcx,rdi
       mov       edx,1F
       call      qword ptr [7FFCF5FE6778]
       jmp       near ptr M00_L03
M00_L20:
       mov       rcx,offset MT_System.Func<System.String, System.Text.CompositeFormat>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,217A7400250
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       call      qword ptr [7FFCF5906BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,217A7400258
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L04
M00_L21:
       mov       rdx,258261E1448
       mov       r11,7FFCF5850A38
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L06
M00_L22:
       mov       [rbp-88],rax
       jmp       short M00_L26
M00_L23:
       test      rdx,rdx
       je        short M00_L24
       cmp       dword ptr [rdx+8],1F
       je        short M00_L25
M00_L24:
       xor       r12d,r12d
       jmp       near ptr M00_L08
M00_L25:
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,258261E1454
       call      qword ptr [7FFCF590FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r12d,eax
       jmp       near ptr M00_L08
M00_L26:
       mov       rax,[rbp-88]
       mov       rax,[rax+18]
       test      rax,rax
       jne       near ptr M00_L07
       jmp       short M00_L32
M00_L27:
       mov       rcx,r12
       mov       r8,258261E1448
       mov       r11,7FFCF5850A40
       call      qword ptr [r11]
       mov       r10d,eax
       jmp       near ptr M00_L14
M00_L28:
       test      rdx,rdx
       je        short M00_L29
       cmp       dword ptr [rdx+8],1F
       jne       short M00_L29
       lea       rcx,[rdx+0C]
       mov       r8d,[rdx+8]
       add       r8d,r8d
       mov       rdx,258261E1454
       call      qword ptr [7FFCF590FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10d,eax
       jmp       near ptr M00_L14
M00_L29:
       xor       ecx,ecx
       mov       r10d,ecx
       jmp       near ptr M00_L14
M00_L30:
       mov       rax,[rbp-88]
M00_L31:
       mov       rax,[rax+18]
       test      rax,rax
       jne       near ptr M00_L13
M00_L32:
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       rdx,258261E1448
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       dword ptr [rsp+30],1
       lea       r9,[rbp-48]
       mov       [rsp+38],r9
       mov       [rsp+20],rax
       mov       r9d,r13d
       shl       r9,20
       or        r9,1
       mov       rdx,r15
       mov       r8,258261E1448
       mov       rcx,r14
       call      qword ptr [7FFCF5C8C7C8]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       jmp       near ptr M00_L10
M00_L33:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L34:
       sub       rsp,48
       mov       rcx,[rbp-78]
       cmp       dword ptr [rcx+20],0
       jge       short M00_L35
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE6448]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L35:
       cmp       qword ptr [rcx+10],0
       jne       short M00_L36
       xor       edx,edx
       mov       [rcx+18],rdx
       jmp       near ptr M00_L44
M00_L36:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L38
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       r9d,r8d
       mov       eax,ebx
       add       r9,rax
       mov       eax,[rdx+8]
       cmp       r9,rax
       ja        short M00_L37
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-58],xmm0
       lea       rcx,[rbp-58]
       mov       r9d,ebx
       call      qword ptr [7FFCF5FE79F0]
       mov       rcx,[rbp-58]
       mov       edx,[rbp-50]
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-78]
       add       [rcx+18],ebx
       jmp       near ptr M00_L44
M00_L37:
       mov       rcx,[rbp-78]
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FE66A0]
       jmp       near ptr M00_L44
M00_L38:
       mov       rbx,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M00_L40
M00_L39:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L39
M00_L40:
       cmp       rbx,rcx
       je        near ptr M00_L43
       call      qword ptr [7FFCF5F658C0]; System.Text.StringBuilder.get_Capacity()
       mov       esi,eax
       mov       rcx,[rbp-78]
       call      qword ptr [7FFCF5FE7A08]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       ecx,66666667
       mov       eax,ecx
       imul      edx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,1
       add       ecx,edx
       mov       rax,[rbp-78]
       mov       rdx,[rax+8]
       mov       edx,[rdx+8]
       cmp       ecx,edx
       cmovl     ecx,edx
       cmp       esi,ecx
       cmovg     esi,ecx
       mov       ecx,esi
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L41
       xor       edx,edx
       call      qword ptr [7FFCF5B2F030]; System.GC.AllocateUninitializedArray[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rax,[rbp-78]
       lea       rcx,[rax+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L42
M00_L41:
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L42:
       mov       rdx,[rbx+10]
       mov       rax,[rbp-78]
       lea       rcx,[rax+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+1C]
       mov       rax,[rbp-78]
       mov       [rax+1C],ecx
       mov       rcx,rax
M00_L43:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rcx+18],edx
M00_L44:
       mov       rdx,217A7400240
       mov       rcx,[rdx]
       mov       rdx,[rbp-78]
       call      qword ptr [7FFCF5F65878]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,48
       ret
; Total bytes of code 1765
```
```assembly
; System.Text.StringBuilder.AppendFormat(System.IFormatProvider, System.Text.CompositeFormat, System.ReadOnlySpan`1<System.Object>)
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-20],rax
       mov       rax,r8
M01_L00:
       mov       rbx,[r9]
       mov       esi,[r9+8]
       test      rax,rax
       je        short M01_L02
       cmp       esi,[rax+20]
       jl        near ptr M01_L03
       cmp       esi,2
       jbe       near ptr M01_L04
       test      esi,esi
       je        near ptr M01_L05
       mov       r8,[rbx]
       cmp       esi,1
       jbe       near ptr M01_L05
       mov       r9,[rbx+8]
       cmp       esi,2
       jbe       near ptr M01_L05
       mov       r10,[rbx+10]
       mov       [rbp-20],rbx
       mov       [rbp-18],esi
       lea       r11,[rbp-20]
       mov       [rsp+38],r11
       mov       [rsp+20],r8
       mov       [rsp+28],r9
       mov       [rsp+30],r10
       mov       r8,rdx
       mov       r9,rax
       mov       rdx,7FFCF5FD7C00
       call      qword ptr [7FFCF5F6F030]; System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)
M01_L01:
       nop
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rbp
       ret
M01_L02:
       mov       ecx,3B9
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rcx,rax
       call      qword ptr [7FFCF5FE5998]
       int       3
M01_L03:
       call      qword ptr [7FFCF5FE67A8]
       int       3
M01_L04:
       mov       r9d,esi
       lea       r8,[7FFCF6037668]
       mov       r8d,[r8+r9*4]
       lea       r10,[M01_L00]
       add       r8,r10
       jmp       r8
       xor       r8d,r8d
       mov       [rsp+20],r8d
       mov       [rsp+28],r8d
       mov       [rbp-20],rbx
       mov       [rbp-18],r8d
       lea       r8,[rbp-20]
       mov       [rsp+30],r8
       mov       r8,rax
       xor       r9d,r9d
       call      qword ptr [7FFCF5FE6790]
       jmp       short M01_L01
       mov       r8,[rbx]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       [rsp+30],r9d
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],1
       lea       r9,[rbp-20]
       mov       [rsp+38],r9
       mov       [rsp+20],r8
       mov       r8,rdx
       mov       r9,rax
       mov       rdx,7FFCF5FD7E70
       call      qword ptr [7FFCF5F6F090]
       jmp       near ptr M01_L01
       mov       r9,[rbx]
       mov       r8,[rbx+8]
       xor       r10d,r10d
       mov       [rsp+30],r10d
       mov       [rbp-20],rbx
       mov       dword ptr [rbp-18],2
       lea       r10,[rbp-20]
       mov       [rsp+38],r10
       mov       [rsp+20],r9
       mov       [rsp+28],r8
       mov       r9,rax
       mov       r8,rdx
       mov       rdx,7FFCF5FD7D38
       call      qword ptr [7FFCF5F6F060]
       jmp       near ptr M01_L01
M01_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 405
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
       mov       rax,258261D0008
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
       call      qword ptr [7FFCF5FE6280]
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
       jne       short M04_L01
       cmp       qword ptr [rdi+10],0
       je        short M04_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)]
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
; DotNetTips.Spargine.Core.ResourceFormatCache+<>c.<GetOrAdd>b__1_0(System.String)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		return _cache.GetOrAdd(format, static value => CompositeFormat.Parse(value));
; 		                                               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,[rbp+18]
       call      qword ptr [7FFCF5D35518]; System.Text.CompositeFormat.Parse(System.String)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M06_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       call      qword ptr [7FFCF5FE5E00]
       int       3
; Total bytes of code 44
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rdi,rdx
       mov       rbx,r8
       cmp       rbx,8
       jb        near ptr M07_L14
       cmp       rsi,rdi
       je        near ptr M07_L04
       cmp       rbx,20
       jae       near ptr M07_L06
       mov       rcx,7FFCF5FDC538
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rbx,10
       jae       short M07_L01
       mov       rcx,7FFCF5FDC550
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFCF5FDC554
       call      CORINFO_HELP_COUNTPROFILE32
       add       rbx,0FFFFFFFFFFFFFFF8
       mov       rcx,[rsi]
       sub       rcx,[rdi]
       mov       rax,[rsi+rbx]
       sub       rax,[rdi+rbx]
       or        rcx,rax
       sete      bl
       movzx     ebx,bl
M07_L00:
       mov       rcx,7FFCF5FDC51C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M07_L01:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFF0
       je        short M07_L03
       vmovups   xmm0,[rsi]
       vpcmpeqb  xmm0,xmm0,[rdi]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M07_L05
M07_L02:
       add       rbp,10
       cmp       rbx,rbp
       ja        near ptr M07_L18
       mov       rcx,7FFCF5FDC53C
       call      CORINFO_HELP_COUNTPROFILE32
M07_L03:
       vmovups   xmm0,[rsi+rbx]
       vpcmpeqb  xmm0,xmm0,[rdi+rbx]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M07_L10
       mov       rcx,7FFCF5FDC540
       call      CORINFO_HELP_COUNTPROFILE32
M07_L04:
       mov       rcx,7FFCF5FDC520
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,1
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M07_L05:
       mov       rcx,7FFCF5FDC54C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L09
M07_L06:
       xor       ebp,ebp
       add       rbx,0FFFFFFFFFFFFFFE0
       je        near ptr M07_L12
       vmovups   ymm0,[rsi]
       vpcmpeqb  ymm0,ymm0,[rdi]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M07_L08
M07_L07:
       add       rbp,20
       cmp       rbx,rbp
       jbe       short M07_L11
       mov       rcx,7FFCF5FDC530
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   ymm0,[rsi+rbp]
       vpcmpeqb  ymm0,ymm0,[rdi+rbp]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       je        short M07_L07
M07_L08:
       mov       rcx,7FFCF5FDC534
       call      CORINFO_HELP_COUNTPROFILE32
M07_L09:
       mov       rcx,7FFCF5FDC558
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M07_L10:
       mov       rcx,7FFCF5FDC544
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L09
M07_L11:
       mov       rcx,7FFCF5FDC524
       call      CORINFO_HELP_COUNTPROFILE32
M07_L12:
       vmovups   ymm0,[rsi+rbx]
       vpcmpeqb  ymm0,ymm0,[rdi+rbx]
       vpmovmskb ecx,ymm0
       cmp       ecx,0FFFFFFFF
       jne       short M07_L13
       mov       rcx,7FFCF5FDC528
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M07_L04
M07_L13:
       mov       rcx,7FFCF5FDC52C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L09
M07_L14:
       cmp       rbx,4
       jb        short M07_L15
       mov       rcx,7FFCF5FDC518
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbx-4]
       mov       eax,[rsi]
       sub       eax,[rdi]
       mov       edx,[rsi+rcx]
       sub       edx,[rdi+rcx]
       or        eax,edx
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M07_L00
M07_L15:
       xor       ebp,ebp
       mov       r14,rbx
       and       r14,2
       je        short M07_L16
       mov       rcx,7FFCF5FDC510
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ebp,word ptr [rsi]
       movzx     ecx,word ptr [rdi]
       sub       ebp,ecx
M07_L16:
       test      bl,1
       je        short M07_L17
       mov       rcx,7FFCF5FDC514
       call      CORINFO_HELP_COUNTPROFILE32
       movzx     ecx,byte ptr [rsi+r14]
       movzx     eax,byte ptr [rdi+r14]
       sub       ecx,eax
       or        ebp,ecx
M07_L17:
       test      ebp,ebp
       sete      bl
       movzx     ebx,bl
       jmp       near ptr M07_L00
M07_L18:
       mov       rcx,7FFCF5FDC548
       call      CORINFO_HELP_COUNTPROFILE32
       vmovups   xmm0,[rsi+rbp]
       vpcmpeqb  xmm0,xmm0,[rdi+rbp]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M07_L05
       jmp       near ptr M07_L02
; Total bytes of code 686
```
```assembly
; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-58],rax
       mov       [rbp-38],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       movzx     r9d,r9b
       mov       r11,[rbp+18]
       mov       r11,[r11+8]
       mov       [rbp-58],r11
       mov       eax,[rbp+2C]
       test      r9d,r9d
       je        near ptr M08_L20
M08_L00:
       mov       [rbp-3C],eax
M08_L01:
       mov       rax,[rbp+18]
       mov       rcx,[rax+18]
       mov       [rbp-60],rcx
       mov       r8,[rbp+10]
       cmp       [r8],r8d
       mov       rax,[rbp+18]
       mov       r10,[rax+10]
       mov       rax,[rbp+18]
       mov       r9d,[rbp-3C]
       imul      r9,[rax+28]
       shr       r9,20
       inc       r9
       mov       r11d,[r10+8]
       mov       ebx,r11d
       imul      r9,rbx
       shr       r9,20
       mov       eax,r9d
       xor       edx,edx
       div       dword ptr [rcx+8]
       mov       [rbp-40],edx
       cmp       r9d,r11d
       jae       near ptr M08_L27
       mov       ecx,r9d
       lea       rbx,[r10+rcx*8+10]
       xor       esi,esi
       xor       edi,edi
       xor       ecx,ecx
       mov       [rbp-48],ecx
       cmp       byte ptr [rbp+40],0
       je        short M08_L02
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M08_L13
       mov       rcx,[rbp-60]
       mov       edx,[rbp-40]
       mov       rcx,[rcx+rdx*8+10]
       lea       rdx,[rbp-48]
       call      qword ptr [7FFD6D981D58]; Precode of System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
M08_L02:
       mov       rcx,[rbp+18]
       mov       r8,[rbp+10]
       cmp       rcx,[r8+8]
       jne       near ptr M08_L05
       xor       r14d,r14d
       mov       r15,[rbx]
       test      r15,r15
       jne       near ptr M08_L08
M08_L03:
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981558]
       mov       rcx,rax
       call      qword ptr [7FFD6D981288]; CORINFO_HELP_NEWFAST
       mov       r15,rax
       mov       r13,[rbx]
       lea       rcx,[r15+8]
       mov       rdx,[rbp+20]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+18]
       mov       rdx,r13
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-3C]
       mov       [r15+20],ecx
       mov       rcx,rbx
       mov       rdx,r15
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+20]
       mov       eax,[rcx+8]
       cmp       [rbp-40],eax
       jae       near ptr M08_L13
       mov       eax,[rbp-40]
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M08_L14
       mov       [rcx],eax
       mov       r8,[rbp+10]
       cmp       eax,[r8+10]
       jg        near ptr M08_L15
M08_L04:
       cmp       r14d,64
       jbe       near ptr M08_L17
       jmp       near ptr M08_L16
M08_L05:
       mov       rcx,[r8+8]
       mov       [rbp+18],rcx
       mov       rcx,[rbp-58]
       mov       r11,[rbp+18]
       cmp       rcx,[r11+8]
       je        near ptr M08_L23
       mov       rcx,[rbp+18]
       mov       rcx,[rcx+8]
       mov       [rbp-58],rcx
       cmp       byte ptr [r8+19],0
       jne       short M08_L06
       mov       r8,[rbp+10]
       mov       rcx,[r8]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M08_L07
M08_L06:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M08_L07:
       mov       [rbp-3C],eax
       mov       r8,[rbp+10]
       jmp       near ptr M08_L23
M08_L08:
       mov       ecx,[rbp-3C]
       cmp       ecx,[r15+20]
       jne       short M08_L09
       mov       rcx,[r8]
       call      qword ptr [7FFD6D981500]
       mov       rcx,rax
       call      qword ptr [7FFD6D981AE8]
       mov       rdx,[r15+8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       r8,[rbp+20]
       call      qword ptr [rax]
       test      eax,eax
       mov       r8,[rbp+10]
       jne       short M08_L10
M08_L09:
       inc       r14d
       mov       r15,[r15+18]
       test      r15,r15
       jne       short M08_L08
       jmp       near ptr M08_L03
M08_L10:
       cmp       byte ptr [rbp+38],0
       je        short M08_L11
       lea       rcx,[r15+10]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981260]; CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M08_L12
M08_L11:
       mov       rdx,[r15+10]
       mov       rcx,[rbp+48]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
M08_L12:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       jmp       near ptr M08_L24
M08_L13:
       call      qword ptr [7FFD6D981258]
       int       3
M08_L14:
       call      qword ptr [7FFD6D981250]
       int       3
M08_L15:
       mov       esi,1
       jmp       near ptr M08_L04
M08_L16:
       mov       rcx,[rbp-58]
       call      qword ptr [7FFD6D981C10]
       mov       ecx,1
       test      rax,rax
       cmovne    edi,ecx
M08_L17:
       mov       r8,[rbp+10]
       cmp       byte ptr [rbp-48],0
       je        short M08_L18
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       near ptr M08_L27
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
       mov       r8,[rbp+10]
M08_L18:
       mov       ecx,esi
       or        ecx,edi
       jne       short M08_L25
M08_L19:
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      qword ptr [7FFD6D981268]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L20:
       cmp       byte ptr [rcx+19],0
       jne       short M08_L21
       mov       rcx,[rbp+10]
       mov       rcx,[rcx]
       call      qword ptr [7FFD6D9818E8]
       mov       rcx,[rbp-58]
       mov       r11,rax
       mov       rdx,[rbp+20]
       call      qword ptr [rax]
       jmp       short M08_L22
M08_L21:
       mov       rcx,[rbp+20]
       lea       r11,[System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAdd[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Func`3<System.__Canon,System.__Canon,System.__Canon>, System.__Canon)]
       cmp       [rcx],ecx
       call      qword ptr [r11]
M08_L22:
       mov       rcx,[rbp+10]
       jmp       near ptr M08_L00
M08_L23:
       call      M08_L28
       jmp       near ptr M08_L01
M08_L24:
       call      M08_L28
       jmp       short M08_L26
M08_L25:
       mov       rcx,r8
       mov       rdx,[rbp+18]
       mov       r8d,esi
       mov       r9d,edi
       call      qword ptr [7FFD6D982430]
       jmp       near ptr M08_L19
M08_L26:
       mov       eax,[rbp-4C]
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L27:
       call      qword ptr [7FFD6D981258]
       int       3
M08_L28:
       sub       rsp,28
       cmp       byte ptr [rbp-48],0
       je        short M08_L29
       mov       rcx,[rbp-60]
       mov       ecx,[rcx+8]
       cmp       [rbp-40],ecx
       jae       short M08_L30
       mov       rcx,[rbp-60]
       mov       eax,[rbp-40]
       mov       rcx,[rcx+rax*8+10]
       call      qword ptr [7FFD6D981D60]; Precode of System.Threading.Monitor.Exit(System.Object)
M08_L29:
       nop
       add       rsp,28
       ret
M08_L30:
       call      qword ptr [7FFD6D981258]
       int       3
; Total bytes of code 950
```
```assembly
; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       cmp       rdx,10
       jae       short M09_L05
       xor       eax,eax
       cmp       rdx,8
       jae       short M09_L09
M09_L00:
       test      dl,4
       jne       near ptr M09_L11
M09_L01:
       test      dl,2
       jne       short M09_L04
M09_L02:
       test      dl,1
       je        short M09_L03
       mov       [rcx+rax*2],r8w
M09_L03:
       vzeroupper
       ret
M09_L04:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       add       rax,2
       jmp       short M09_L02
M09_L05:
       vmovd     xmm0,r8d
       vpbroadcastw ymm0,xmm0
       lea       rax,[rdx+rdx]
       mov       r8,rax
       and       r8,0FFFFFFFFFFFFFFC0
       xor       r10d,r10d
       cmp       rdx,20
       jb        short M09_L07
M09_L06:
       vmovups   [rcx+r10],ymm0
       vmovups   [rcx+r10+20],ymm0
       add       r10,40
       cmp       r10,r8
       jb        short M09_L06
M09_L07:
       test      al,20
       je        short M09_L08
       vmovups   [rcx+r10],ymm0
M09_L08:
       vmovups   [rcx+rax-20],ymm0
       jmp       short M09_L03
M09_L09:
       mov       r10,rdx
       and       r10,0FFFFFFFFFFFFFFF8
M09_L10:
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
       jb        short M09_L10
       jmp       near ptr M09_L00
M09_L11:
       mov       [rcx+rax*2],r8w
       mov       [rcx+rax*2+2],r8w
       mov       [rcx+rax*2+4],r8w
       mov       [rcx+rax*2+6],r8w
       add       rax,4
       jmp       near ptr M09_L01
; Total bytes of code 229
```
```assembly
; System.Text.StringBuilder.get_Capacity()
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       add       eax,[rcx+1C]
       ret
; Total bytes of code 11
```
```assembly
; System.GC.AllocateUninitializedArray[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       sub       rsp,28
       movzx     edx,dl
       test      edx,edx
       jne       short M11_L00
       cmp       ecx,400
       jl        short M11_L01
M11_L00:
       lea       rax,[System.Text.StringBuilder.AppendFormat[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.IFormatProvider, System.Text.CompositeFormat, System.__Canon, System.__Canon, System.__Canon, System.ReadOnlySpan`1<System.Object>)]
       add       rsp,28
       jmp       qword ptr [rax]
M11_L01:
       movsxd    rcx,ecx
       call      qword ptr [7FFD433D6B28]
       nop
       add       rsp,28
       ret
; Total bytes of code 48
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
       jne       short M12_L01
       xor       ebp,ebp
       xor       r14d,r14d
M12_L00:
       test      rbx,rbx
       jne       near ptr M12_L09
       xor       ebx,ebx
       xor       r15d,r15d
       jmp       near ptr M12_L10
M12_L01:
       test      rbx,rbx
       jne       short M12_L04
       mov       rcx,7FFCF5FFE16C
       call      CORINFO_HELP_COUNTPROFILE32
M12_L02:
       mov       rcx,7FFCF5FFE174
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M12_L08
       xor       r14d,r14d
M12_L03:
       mov       rbp,rsi
       jmp       short M12_L00
M12_L04:
       mov       r15,[rsi]
       cmp       r15,[rbx]
       je        short M12_L05
       mov       rcx,7FFCF5FFE168
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L02
M12_L05:
       cmp       dword ptr [r15+4],18
       je        short M12_L06
       mov       rcx,7FFCF5FFE164
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L02
M12_L06:
       cmp       edi,[rsi+8]
       jbe       short M12_L07
       mov       rcx,7FFCF5FFE160
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L02
M12_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M12_L13
       mov       rcx,7FFCF5FFE15C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M12_L02
M12_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M12_L03
M12_L09:
       mov       rcx,7FFCF5FFE178
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M12_L12
       xor       r15d,r15d
M12_L10:
       mov       rcx,7FFCF5FFE17C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F66EB0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
M12_L11:
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M12_L12:
       movsxd    rcx,ecx
       mov       r15d,[rbx+rcx*4+10]
       jmp       short M12_L10
M12_L13:
       mov       edi,edi
       movzx     ebp,word ptr [r15]
       imul      rdi,rbp
       add       rsi,10
       add       rbx,10
       test      dword ptr [r15],1000000
       je        short M12_L15
       mov       rcx,7FFCF5FFE158
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,4000
       ja        short M12_L14
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M12_L11
       call      CORINFO_HELP_POLL_GC
       jmp       short M12_L11
M12_L14:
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
M12_L15:
       mov       rcx,7FFCF5FFE170
       call      CORINFO_HELP_COUNTPROFILE32
       cmp       rdi,19
       jne       short M12_L16
       vmovdqu   xmm0,xmmword ptr [rsi]
       vmovdqu   xmm1,xmmword ptr [rsi+9]
       vmovdqu   xmmword ptr [rbx],xmm0
       vmovdqu   xmmword ptr [rbx+9],xmm1
       jmp       near ptr M12_L11
M12_L16:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M12_L11
; Total bytes of code 488
```
```assembly
; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rax
       jne       near ptr M13_L13
       mov       rbp,[rbx+8]
       mov       eax,[rbp+8]
       mov       ecx,[rbx+1C]
       add       eax,ecx
       mov       rdx,[rdi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M13_L14
       cmp       dword ptr [rbx+20],0
       jl        near ptr M13_L11
       cmp       qword ptr [rbx+10],0
       je        near ptr M13_L08
       mov       eax,ecx
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M13_L07
       mov       rdi,rbx
       test      ecx,ecx
       jle       short M13_L01
M13_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M13_L00
M13_L01:
       cmp       rdi,rbx
       je        near ptr M13_L06
       add       ecx,[rbp+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       eax,[rbp+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M13_L02
       cmp       ecx,400
       jge       short M13_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M13_L04
M13_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M13_L05
M13_L03:
       xor       edx,edx
       call      qword ptr [7FFCF5ECF210]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M13_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A75050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
M13_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M13_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M13_L09
M13_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rbp+8]
       cmp       rcx,r8
       ja        near ptr M13_L12
       mov       edx,edx
       lea       rcx,[rbp+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFCF5D3C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M13_L09
M13_L08:
       xor       ecx,ecx
       mov       [rbx+18],rcx
M13_L09:
       cmp       qword ptr [rsi+20],0
       jne       near ptr M13_L16
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M13_L15
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       jne       near ptr M13_L16
M13_L10:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M13_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5844000
       call      qword ptr [7FFCF5B27798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FE6448]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B2DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M13_L12:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFCF5FE66A0]
       jmp       near ptr M13_L09
M13_L13:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M13_L09
M13_L14:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M13_L15:
       call      qword ptr [7FFCF5FE6268]
       int       3
M13_L16:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M13_L17
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F658A8]
       jmp       near ptr M13_L10
M13_L17:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M13_L14
; Total bytes of code 578
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.FastStringBuilderBenchmark.Remove()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+38]
       test      rbx,rbx
       je        near ptr M00_L24
       mov       esi,[rbx+8]
       test      esi,esi
       je        near ptr M00_L24
       mov       r8,220F8400240
       mov       rdi,[r8]
       mov       r8,[rdi+20]
       mov       [rbp-40],r8
       cmp       qword ptr [rbp-40],0
       je        near ptr M00_L26
       lea       r8,[rdi+20]
       mov       rdx,[rbp-40]
       test      r8,r8
       je        near ptr M00_L25
       mov       rcx,r8
       mov       r8,rdx
       xor       edx,edx
       call      00007FFD555257D0
       cmp       rax,[rbp-40]
       jne       near ptr M00_L26
M00_L00:
       mov       rdi,[rbp-40]
M00_L01:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-50],rdi
       xor       edi,edi
       jmp       near ptr M00_L06
M00_L02:
       mov       r15d,eax
M00_L03:
       cmp       r15d,0FFFFFFFF
       je        near ptr M00_L07
       mov       r13d,r15d
       sub       r13d,edi
       jo        near ptr M00_L20
       mov       r12,[rbp-50]
       cmp       [r12],r12b
       test      edi,edi
       jl        near ptr M00_L16
       test      r13d,r13d
       jl        near ptr M00_L12
       test      r13d,r13d
       je        short M00_L05
       mov       r8d,esi
       sub       r8d,r13d
       cmp       r8d,edi
       jl        near ptr M00_L13
       mov       r8d,edi
       lea       rdx,[r14+r8*2]
       mov       r8,[r12+8]
       mov       edi,[r12+18]
       lea       ecx,[rdi+r13]
       cmp       ecx,[r8+8]
       ja        near ptr M00_L11
       movsxd    rcx,edi
       lea       rcx,[r8+rcx*2+10]
       cmp       r13d,2
       jle       near ptr M00_L10
       mov       r8d,r13d
       add       r8,r8
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L04:
       add       r13d,edi
       mov       [r12+18],r13d
M00_L05:
       mov       edi,r15d
       add       edi,3
       jo        near ptr M00_L20
M00_L06:
       mov       edx,esi
       sub       edx,edi
       mov       ecx,edi
       mov       r8d,edx
       add       rcx,r8
       mov       r8d,esi
       cmp       rcx,r8
       ja        near ptr M00_L14
       lea       r14,[rbx+0C]
       mov       ecx,edi
       lea       rcx,[r14+rcx*2]
       mov       r8,261774B1454
       mov       r9d,3
       call      qword ptr [7FFCF5F56160]; System.SpanHelpers.IndexOf(Char ByRef, Int32, Char ByRef, Int32)
       test      eax,eax
       jl        near ptr M00_L02
       lea       r15d,[rax+rdi]
       jmp       near ptr M00_L03
M00_L07:
       cmp       esi,edi
       jle       short M00_L09
       mov       ebx,esi
       sub       ebx,edi
       jo        near ptr M00_L20
       mov       r12,[rbp-50]
       cmp       [r12],r12b
       test      edi,edi
       jl        near ptr M00_L16
       test      ebx,ebx
       jl        near ptr M00_L17
       test      ebx,ebx
       je        short M00_L09
       sub       esi,ebx
       cmp       esi,edi
       jl        near ptr M00_L18
       mov       r8d,edi
       lea       rdx,[r14+r8*2]
       mov       r8,[r12+8]
       mov       edi,[r12+18]
       lea       ecx,[rdi+rbx]
       cmp       ecx,[r8+8]
       ja        near ptr M00_L21
       movsxd    rcx,edi
       lea       rcx,[r8+rcx*2+10]
       cmp       ebx,2
       jle       near ptr M00_L19
       mov       r8d,ebx
       add       r8,r8
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L08:
       add       ebx,edi
       mov       [r12+18],ebx
M00_L09:
       mov       r12,[rbp-50]
       mov       rcx,r12
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5AE2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-58],rax
       jmp       near ptr M00_L22
M00_L10:
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       r13d,2
       jne       near ptr M00_L04
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L04
M00_L11:
       mov       rcx,r12
       mov       r8d,r13d
       call      qword ptr [7FFCF5A6F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L05
M00_L12:
       mov       ecx,28F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,r13d
       call      qword ptr [7FFCF5FD56F8]
       int       3
M00_L13:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       ecx,0B8F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,r13
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,r13
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       cmp       esi,edi
       jae       short M00_L15
       mov       ecx,8
       xor       edx,edx
       call      qword ptr [7FFCF5EB6718]
       int       3
M00_L15:
       mov       ecx,1B
       mov       edx,4
       call      qword ptr [7FFCF5EB6718]
       int       3
M00_L16:
       mov       ecx,0B8F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,edi
       call      qword ptr [7FFCF5FD56F8]
       int       3
M00_L17:
       mov       ecx,28F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFCF5FD56F8]
       int       3
M00_L18:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,0B8F
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L19:
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       ebx,2
       jne       near ptr M00_L08
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L08
M00_L20:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L21:
       mov       rcx,r12
       mov       r8d,ebx
       call      qword ptr [7FFCF5A6F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L09
M00_L22:
       call      M00_L28
       nop
       mov       r12,[rbp-58]
M00_L23:
       mov       [rbp-48],r12
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       lea       r8,[rbp-48]
       mov       rdx,7FFCF5FC5E90
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F5EF10]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,48
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L24:
       mov       r8,261774A0008
       test      rbx,rbx
       cmove     rbx,r8
       mov       r12,rbx
       jmp       short M00_L23
M00_L25:
       call      qword ptr [7FFCF5FD5FF8]
       int       3
M00_L26:
       mov       rcx,[rdi+18]
       lea       rdx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F56058]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L27
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L00
M00_L27:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L01
M00_L28:
       sub       rsp,28
       mov       r12,[rbp-50]
       cmp       dword ptr [r12+20],0
       jge       short M00_L29
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD6148]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r12
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,r12
       call      CORINFO_HELP_THROW
       int       3
M00_L29:
       cmp       qword ptr [r12+10],0
       jne       short M00_L30
       xor       ecx,ecx
       mov       [r12+18],rcx
       jmp       near ptr M00_L40
M00_L30:
       mov       eax,[r12+1C]
       add       eax,[r12+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M00_L32
       mov       rdx,[r12+8]
       mov       ecx,[r12+18]
       mov       r8d,ecx
       mov       eax,ebx
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M00_L31
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFCF5D2C168]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r12+18],ebx
       jmp       near ptr M00_L40
M00_L31:
       mov       rcx,r12
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFCF5FD79C0]
       jmp       near ptr M00_L40
M00_L32:
       mov       rbx,r12
       cmp       dword ptr [r12+1C],0
       jle       short M00_L34
M00_L33:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M00_L33
M00_L34:
       cmp       rbx,r12
       je        near ptr M00_L39
       mov       rdx,[r12+8]
       mov       ecx,[rdx+8]
       add       ecx,[r12+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r12+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M00_L37
       cmp       ecx,400
       jge       short M00_L35
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M00_L36
M00_L35:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF1E0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M00_L36:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r12+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L38
M00_L37:
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
M00_L38:
       mov       rdx,[rbx+10]
       lea       rcx,[r12+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       [r12+1C],edx
M00_L39:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [r12+18],edx
M00_L40:
       mov       rcx,220F8400240
       mov       rbx,[rcx]
       mov       rsi,[rbx+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rcx
       jne       short M00_L41
       mov       rcx,[r12+8]
       mov       ecx,[rcx+8]
       add       ecx,[r12+1C]
       mov       rdx,[rsi+8]
       cmp       ecx,[rdx+0C]
       jg        short M00_L46
       mov       rcx,r12
       xor       edx,edx
       call      qword ptr [7FFCF5F561D8]; System.Text.StringBuilder.set_Length(Int32)
       jmp       short M00_L42
M00_L41:
       mov       rdx,r12
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M00_L46
M00_L42:
       cmp       qword ptr [rbx+20],0
       jne       short M00_L44
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M00_L43
       call      qword ptr [7FFCF5FD5FF8]
       int       3
M00_L43:
       mov       rdx,r12
       xor       r8d,r8d
       call      00007FFD555257D0
       test      rax,rax
       je        short M00_L46
M00_L44:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M00_L45
       mov       rcx,[rbx+18]
       mov       rdx,r12
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5F56220]
       jmp       short M00_L46
M00_L45:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M00_L46:
       add       rsp,28
       ret
; Total bytes of code 1638
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L08
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L08
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M01_L05
       cmp       r8,40
       jbe       near ptr M01_L04
       cmp       r8,800
       ja        near ptr M01_L09
       cmp       r8,100
       jb        short M01_L00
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
M01_L00:
       mov       r9,r8
       shr       r9,6
M01_L01:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L01
       and       r8,3F
       cmp       r8,10
       ja        short M01_L04
M01_L02:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M01_L03:
       vzeroupper
       ret
M01_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M01_L02
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L02
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L02
M01_L05:
       test      r8b,18
       je        short M01_L06
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M01_L03
M01_L06:
       test      r8b,4
       je        short M01_L07
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M01_L03
M01_L07:
       test      r8,r8
       je        short M01_L03
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L03
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M01_L03
M01_L08:
       cmp       rcx,rdx
       jne       short M01_L09
       cmp       [rdx],dl
       jmp       short M01_L03
M01_L09:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF58F66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.SpanHelpers.IndexOf(Char ByRef, Int32, Char ByRef, Int32)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       vmovaps   [rsp+40],xmm6
       vmovaps   [rsp+30],xmm7
       mov       rbx,rcx
       mov       rdi,r8
       mov       r8d,edx
       mov       esi,r9d
       test      esi,esi
       je        near ptr M02_L11
       lea       ebp,[rsi-1]
       test      ebp,ebp
       je        near ptr M02_L12
       xor       r14d,r14d
       movzx     r15d,word ptr [rdi]
       sub       r8d,ebp
       mov       r13d,r8d
       cmp       r13d,8
       jl        near ptr M02_L14
       lea       ecx,[r13-10]
       test      ecx,ecx
       jl        near ptr M02_L29
       movsxd    rcx,ebp
       movzx     ecx,word ptr [rdi+rcx*2]
       movsxd    r8,ebp
M02_L00:
       cmp       ecx,r15d
       je        near ptr M02_L18
M02_L01:
       vmovd     xmm0,r15d
       vpbroadcastw ymm0,xmm0
       vmovd     xmm1,ecx
       vpbroadcastw ymm1,xmm1
       mov       r12d,r13d
       lea       rcx,[r12-10]
M02_L02:
       vpcmpeqw  ymm2,ymm0,[rbx+r14*2]
       lea       rdx,[r14+r8]
       vpcmpeqw  ymm3,ymm1,[rbx+rdx*2]
       vpand     ymm2,ymm3,ymm2
       vptest    ymm2,ymm2
       jne       short M02_L04
M02_L03:
       add       r14,10
       cmp       r14,r12
       je        near ptr M02_L10
       cmp       r14,rcx
       jle       short M02_L02
       mov       r14,rcx
       jmp       short M02_L02
M02_L04:
       vpmovmskb edx,ymm2
M02_L05:
       xor       eax,eax
       tzcnt     eax,edx
       shr       eax,1
       cmp       esi,2
       je        short M02_L08
       lea       r10,[r14+rax]
       lea       r10,[rbx+r10*2]
       mov       r9d,esi
       add       r9,r9
       cmp       r9,8
       jae       near ptr M02_L22
       cmp       r9,4
       jb        near ptr M02_L19
       add       r9,0FFFFFFFFFFFFFFFC
       mov       r11d,[r10]
       sub       r11d,[rdi]
       mov       r10d,[r10+r9]
       sub       r10d,[rdi+r9]
       or        r10d,r11d
       sete      r10b
       movzx     r10d,r10b
M02_L06:
       test      r10d,r10d
       jne       short M02_L08
M02_L07:
       blsr      edx,edx
       blsr      edx,edx
       jne       short M02_L05
       jmp       short M02_L03
M02_L08:
       add       eax,r14d
M02_L09:
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L10:
       mov       eax,0FFFFFFFF
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L11:
       xor       eax,eax
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L12:
       movsx     rdx,word ptr [rdi]
       movzx     ecx,dx
       dec       ecx
       cmp       ecx,0FE
       jae       short M02_L13
       mov       rcx,rbx
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFCF5A67798]; System.PackedSpanHelpers.IndexOf[[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib],[System.PackedSpanHelpers+NopTransform, System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
M02_L13:
       mov       rcx,rbx
       vzeroupper
       vmovaps   xmm6,[rsp+40]
       vmovaps   xmm7,[rsp+30]
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFCF5B14B10]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
M02_L14:
       add       rdi,2
       test      r13d,r13d
       jle       near ptr M02_L10
M02_L15:
       lea       rcx,[rbx+r14*2]
       movsx     rdx,r15w
       mov       r8d,r13d
       call      qword ptr [7FFCF5B14B10]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Int16, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int16, System.Private.CoreLib]], System.Private.CoreLib]](Int16 ByRef, Int16, Int32)
       test      eax,eax
       jl        near ptr M02_L10
       sub       r13d,eax
       mov       ecx,eax
       add       r14,rcx
       test      r13d,r13d
       jle       near ptr M02_L10
       lea       rcx,[rbx+r14*2+2]
       mov       r8d,ebp
       add       r8,r8
       mov       rdx,rdi
       call      qword ptr [7FFCF58FFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       short M02_L16
       dec       r13d
       inc       r14
       test      r13d,r13d
       jg        short M02_L15
       jmp       near ptr M02_L10
M02_L16:
       mov       eax,r14d
       jmp       near ptr M02_L09
M02_L17:
       dec       r8
       movzx     ecx,word ptr [rdi+r8*2]
       jmp       near ptr M02_L00
M02_L18:
       cmp       r8,1
       jg        short M02_L17
       jmp       near ptr M02_L01
M02_L19:
       xor       r11d,r11d
       mov       rbp,r9
       and       rbp,2
       je        short M02_L20
       movzx     r11d,word ptr [r10]
       movzx     r15d,word ptr [rdi]
       sub       r11d,r15d
M02_L20:
       test      r9b,1
       je        short M02_L21
       movzx     r10d,byte ptr [r10+rbp]
       movzx     r9d,byte ptr [rdi+rbp]
       sub       r10d,r9d
       or        r11d,r10d
M02_L21:
       test      r11d,r11d
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M02_L06
M02_L22:
       cmp       r10,rdi
       je        near ptr M02_L08
       cmp       r9,20
       jb        short M02_L25
       xor       r11d,r11d
       add       r9,0FFFFFFFFFFFFFFE0
       je        short M02_L24
M02_L23:
       vmovups   ymm2,[r10+r11]
       vpcmpeqb  ymm2,ymm2,[rdi+r11]
       vpmovmskb r13d,ymm2
       cmp       r13d,0FFFFFFFF
       jne       near ptr M02_L07
       add       r11,20
       cmp       r9,r11
       ja        short M02_L23
M02_L24:
       vmovups   ymm2,[r10+r9]
       vpcmpeqb  ymm2,ymm2,[rdi+r9]
       vpmovmskb r10d,ymm2
       cmp       r10d,0FFFFFFFF
       jne       near ptr M02_L07
       jmp       near ptr M02_L08
M02_L25:
       cmp       r9,10
       jb        short M02_L28
       xor       r11d,r11d
       add       r9,0FFFFFFFFFFFFFFF0
       je        short M02_L27
M02_L26:
       vmovups   xmm2,[r10+r11]
       vpcmpeqb  xmm2,xmm2,[rdi+r11]
       vpmovmskb ebp,xmm2
       cmp       ebp,0FFFF
       jne       near ptr M02_L07
       add       r11,10
       cmp       r9,r11
       ja        short M02_L26
M02_L27:
       vmovups   xmm2,[r10+r9]
       vpcmpeqb  xmm2,xmm2,[rdi+r9]
       vpmovmskb r10d,xmm2
       cmp       r10d,0FFFF
       jne       near ptr M02_L07
       jmp       near ptr M02_L08
M02_L28:
       add       r9,0FFFFFFFFFFFFFFF8
       mov       r11,[r10]
       sub       r11,[rdi]
       mov       r10,[r10+r9]
       sub       r10,[rdi+r9]
       or        r10,r11
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M02_L06
M02_L29:
       movsxd    rcx,ebp
       movzx     ecx,word ptr [rdi+rcx*2]
       movsxd    rbp,ebp
       jmp       short M02_L31
M02_L30:
       dec       rbp
       movzx     ecx,word ptr [rdi+rbp*2]
M02_L31:
       cmp       ecx,r15d
       jne       short M02_L32
       cmp       rbp,1
       jg        short M02_L30
M02_L32:
       vmovd     xmm6,r15d
       vpbroadcastw xmm6,xmm6
       vmovd     xmm7,ecx
       vpbroadcastw xmm7,xmm7
       mov       r12d,r13d
       lea       r13,[r12-8]
M02_L33:
       vpcmpeqw  xmm0,xmm6,[rbx+r14*2]
       lea       rcx,[r14+rbp]
       vpcmpeqw  xmm1,xmm7,[rbx+rcx*2]
       vpand     xmm0,xmm1,xmm0
       vptest    xmm0,xmm0
       jne       short M02_L35
       jmp       short M02_L37
M02_L34:
       cmp       r14,r13
       jle       short M02_L33
       mov       r14,r13
       jmp       short M02_L33
M02_L35:
       vpmovmskb r15d,xmm0
M02_L36:
       xor       ecx,ecx
       tzcnt     ecx,r15d
       shr       ecx,1
       mov       eax,ecx
       mov       [rsp+28],rax
       cmp       esi,2
       je        short M02_L38
       lea       rcx,[r14+rax]
       lea       rcx,[rbx+rcx*2]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rdi
       call      qword ptr [7FFCF58FFBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       mov       rax,[rsp+28]
       jne       short M02_L38
       blsr      ecx,r15d
       blsr      r15d,ecx
       jne       short M02_L36
M02_L37:
       add       r14,8
       cmp       r14,r12
       je        near ptr M02_L10
       jmp       short M02_L34
M02_L38:
       add       eax,r14d
       jmp       near ptr M02_L09
; Total bytes of code 1076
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
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rax,261774A0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rbx,rax
       call      qword ptr [7FFCF5FD6010]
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
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M04_L00
M04_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFCF5EBF1E0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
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
M04_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6100]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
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
       call      qword ptr [7FFCF5A67198]
       int       3
M04_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6148]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5FD6160]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M04_L05
M04_L12:
       call      qword ptr [7FFCF5D2D1A0]
       int       3
; Total bytes of code 626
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
       mov       rcx,7FFCF5FE9684
       call      CORINFO_HELP_COUNTPROFILE32
M09_L02:
       mov       rcx,7FFCF5FE968C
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
       mov       rcx,7FFCF5FE9680
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L02
M09_L05:
       cmp       dword ptr [r15+4],18
       je        short M09_L06
       mov       rcx,7FFCF5FE967C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L02
M09_L06:
       cmp       edi,[rsi+8]
       jbe       short M09_L07
       mov       rcx,7FFCF5FE9678
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L02
M09_L07:
       cmp       edi,[rbx+8]
       jbe       near ptr M09_L13
       mov       rcx,7FFCF5FE9674
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L02
M09_L08:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       short M09_L03
M09_L09:
       mov       rcx,7FFCF5FE9690
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       short M09_L12
       xor       r15d,r15d
M09_L10:
       mov       rcx,7FFCF5FE9694
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rbp
       mov       edx,r14d
       mov       r8,rbx
       mov       r9d,r15d
       call      qword ptr [7FFCF5F56E98]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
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
       mov       rcx,7FFCF5FE9670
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
       jmp       qword ptr [7FFCF5EBEAD8]
M09_L15:
       mov       rcx,7FFCF5FE9688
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
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       add       edx,[rbx+1C]
       cmp       edx,[rcx+0C]
       jg        short M10_L01
       cmp       dword ptr [rbx+20],0
       jl        short M10_L02
       cmp       qword ptr [rbx+10],0
       jne       short M10_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M10_L00:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M10_L01:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M10_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6148]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M10_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M10_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6538]
       jmp       short M10_L00
M10_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6550]
       mov       rsi,rax
       cmp       rsi,rbx
       je        near ptr M10_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M10_L07
       cmp       ecx,400
       jge       short M10_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M10_L06
M10_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF1E0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M10_L06:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M10_L08
M10_L07:
       mov       rdx,[rsi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M10_L08:
       mov       rdx,[rsi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsi+1C]
       mov       [rbx+1C],ecx
M10_L09:
       mov       ecx,[rsi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M10_L00
; Total bytes of code 380
```
```assembly
; System.Text.StringBuilder.set_Length(Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       test      esi,esi
       jl        short M11_L01
       cmp       esi,[rbx+20]
       jg        short M11_L02
       test      esi,esi
       jne       near ptr M11_L03
       cmp       qword ptr [rbx+10],0
       jne       short M11_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M11_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M11_L01:
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFCF5FD56F8]
       int       3
M11_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFCF5834000
       call      qword ptr [7FFCF5B17798]
       mov       rsi,rax
       call      qword ptr [7FFCF5FD6148]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFCF5B1DAD0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M11_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M11_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFCF5FD6538]
       jmp       near ptr M11_L00
M11_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFCF5FD6550]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M11_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M11_L07
       cmp       ecx,400
       jge       short M11_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M11_L06
M11_L05:
       xor       edx,edx
       call      qword ptr [7FFCF5EBF1E0]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M11_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFCF5A65050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M11_L08
M11_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M11_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M11_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M11_L00
; Total bytes of code 399
```

