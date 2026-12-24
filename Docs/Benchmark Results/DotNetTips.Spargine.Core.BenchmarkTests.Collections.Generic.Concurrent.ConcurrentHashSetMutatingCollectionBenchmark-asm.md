## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.AddRange()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C8
       lea       rbp,[rsp+100]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-98],xmm4
       xor       eax,eax
       mov       [rbp-88],rax
       mov       [rbp+10],rcx
       mov       r11,[rcx+2F0]
       mov       [rbp-90],r11
       mov       rbx,[rcx+2E8]
       cmp       [r11],r11b
       test      rbx,rbx
       je        near ptr M00_L95
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rbx],rax
       jne       near ptr M00_L100
       mov       rax,[rbx+8]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rax],rdx
       jne       near ptr M00_L96
       mov       esi,[rax+8]
       test      esi,esi
       je        near ptr M00_L99
M00_L00:
       mov       rbx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rbx],rax
       jne       near ptr M00_L98
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L94
       test      byte ptr [7FFCF6155178],1
       je        near ptr M00_L97
M00_L01:
       mov       rax,163B4002D58
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-88],rdi
M00_L03:
       mov       rax,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-88]
       cmp       [rdi],rax
       jne       near ptr M00_L88
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L75
       mov       [rdi+8],eax
       mov       eax,[rdi+8]
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L89
       mov       rax,[rdi+10]
       mov       edx,[rdi+8]
       cmp       edx,[rax+8]
       jae       near ptr M00_L91
       mov       rbx,[rax+rdx*8+10]
M00_L04:
       test      rbx,rbx
       je        short M00_L03
       mov       r11,[rbp-90]
       mov       rax,[r11+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M00_L84
       mov       rdx,[rbx+28]
       test      rdx,rdx
       je        near ptr M00_L79
       mov       rax,163B4000068
       mov       rax,[rax]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],r8
       jne       near ptr M00_L83
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,0DDE41736
       mov       r10d,0FADA685C
       cmp       edx,8
       jb        near ptr M00_L76
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rax]
       mov       esi,[rax+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       esi,r8d
       mov       r8d,r10d
       xor       r8d,esi
       rol       esi,14
       add       esi,r8d
       rol       r8d,9
       xor       r8d,esi
       rol       esi,1B
       add       esi,r8d
       rol       r8d,13
       mov       r10d,esi
       add       rax,8
       dec       r9d
       mov       ecx,r8d
       mov       r8d,r10d
       mov       r10d,ecx
       jne       short M00_L05
       test      dl,4
       jne       near ptr M00_L77
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       eax,[rax+r9-4]
       shr       eax,8
       or        eax,80000000
       not       edx
       shl       edx,3
       shrx      edx,eax,edx
M00_L07:
       add       edx,r8d
       mov       eax,r10d
       xor       eax,edx
       rol       edx,14
       add       edx,eax
       rol       eax,9
       xor       eax,edx
       rol       edx,1B
       add       edx,eax
       rol       eax,13
       xor       eax,edx
       mov       r8d,edx
       rol       r8d,14
       add       r8d,eax
       rol       eax,9
       xor       eax,r8d
       rol       r8d,1B
       add       r8d,eax
       rol       eax,13
       xor       eax,r8d
M00_L08:
       mov       [rbp-98],rbx
       mov       [rbp-40],eax
M00_L09:
       mov       r11,[rbp-90]
       mov       rbx,[r11+10]
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       mov       r8,[rbx+10]
       mov       r10d,[r8+8]
       mov       eax,[rbp-40]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r10d
       mov       edi,edx
       cmp       edi,[r8+8]
       jae       near ptr M00_L91
       mov       ecx,edi
       mov       rcx,[r8+rcx*8+10]
       mov       [rbp-0A0],rcx
       xor       ecx,ecx
       mov       [rbp-44],ecx
       cmp       qword ptr [rbp-0A0],0
       je        near ptr M00_L15
       mov       rcx,[rbp-0A0]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M00_L16
M00_L10:
       mov       dword ptr [rbp-44],1
       mov       r11,[rbp-90]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L86
       mov       r14d,[rbp-40]
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       r15,[rcx+rdx*8+10]
       test      r15,r15
       je        short M00_L13
M00_L11:
       cmp       r14d,[r15+18]
       je        near ptr M00_L17
M00_L12:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M00_L11
M00_L13:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r13,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r15+8]
       mov       rdx,[rbp-98]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r15+18],r14d
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M00_L18
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M00_L19
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       short M00_L18
       nop       dword ptr [rax]
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       r11,[rbp-90]
       cmp       ecx,[r11+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M00_L14:
       movzx     esi,r13b
       jmp       short M00_L20
M00_L15:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L16:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF61C41F8]
       jmp       near ptr M00_L10
       nop       dword ptr [rax+rax]
M00_L17:
       mov       rcx,[r11+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-98]
       mov       r11,7FFCF58515A0
       call      qword ptr [r11]
       test      eax,eax
       mov       r11,[rbp-90]
       je        near ptr M00_L12
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M00_L14
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L20:
       mov       rcx,[rbp-0A0]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L85
M00_L21:
       test      esi,esi
       je        near ptr M00_L74
       xor       ecx,ecx
       mov       [rbp-48],ecx
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M00_L52
       cmp       dword ptr [rsi+8],0
       jle       near ptr M00_L52
M00_L22:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L24
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L25
M00_L23:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L26
M00_L24:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L25:
       mov       rcx,r14
       call      qword ptr [7FFCF61C41F8]
       jmp       short M00_L23
M00_L26:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-48],ecx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L22
M00_L27:
       mov       r11,[rbp-90]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L71
       xor       edx,edx
       xor       r9d,r9d
       mov       rcx,[rbx+18]
       cmp       dword ptr [rcx+8],0
       je        short M00_L29
M00_L28:
       mov       rcx,[rbx+18]
       cmp       r9d,[rcx+8]
       jae       near ptr M00_L67
       movsxd    rcx,dword ptr [rcx+r9*4+10]
       add       rdx,rcx
       jo        near ptr M00_L68
       add       r9d,1
       jo        near ptr M00_L68
       mov       rcx,[rbx+18]
       mov       ecx,[rcx+8]
       movsxd    r8,r9d
       cmp       rcx,r8
       jg        short M00_L28
M00_L29:
       mov       r9,[rbx+8]
       mov       ecx,[r9+8]
       shr       rcx,2
       cmp       rcx,rdx
       jg        near ptr M00_L59
       xor       edx,edx
       mov       [rbp-58],edx
       mov       edx,[r9+8]
       lea       r9,[rbp-58]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF6127408]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M00_L62
       mov       esi,[rbp-58]
       xor       edi,edi
M00_L30:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M00_L36
       test      r13,r13
       je        near ptr M00_L46
       cmp       [r13+8],r14d
       jl        near ptr M00_L46
M00_L31:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       mov       ecx,r12d
       mov       rax,[r13+rcx*8+10]
       test      rax,rax
       je        short M00_L33
       mov       [rbp-0A8],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L34
M00_L32:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L35
M00_L33:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L34:
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFCF61C41F8]
       jmp       short M00_L32
M00_L35:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-48],ecx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L31
M00_L36:
       mov       r11,[rbp-90]
       cmp       byte ptr [r11+1C],0
       je        near ptr M00_L63
       mov       r14,[rbx+10]
       cmp       dword ptr [r14+8],400
       jge       near ptr M00_L63
       mov       edx,[r14+8]
       imul      rdx,2
       jo        near ptr M00_L68
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       mov       rcx,r14
       mov       r14d,[r14+8]
       test      rcx,rcx
       je        near ptr M00_L69
       mov       rdx,[rcx]
       cmp       rdx,[r13]
       jne       near ptr M00_L69
       cmp       dword ptr [rdx+4],18
       jne       near ptr M00_L69
       cmp       r14d,[rcx+8]
       ja        near ptr M00_L69
       cmp       r14d,[r13+8]
       ja        near ptr M00_L69
       mov       r8d,r14d
       movzx     eax,word ptr [rdx]
       imul      r8,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[r13+10]
       test      dword ptr [rdx],1000000
       je        near ptr M00_L66
       cmp       r8,4000
       ja        near ptr M00_L65
       mov       rdx,rax
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       near ptr M00_L64
M00_L37:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r12d,[r13+8]
       cmp       r12,r14
       jle       short M00_L39
M00_L38:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r14,r12
       jae       near ptr M00_L67
       lea       rcx,[r13+r14*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r14,1
       jo        near ptr M00_L68
       cmp       r12,r14
       jg        short M00_L38
M00_L39:
       mov       r14,r13
M00_L40:
       movsxd    rdx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       xor       r8d,r8d
       jmp       short M00_L42
M00_L41:
       mov       rax,[rbp-80]
       add       eax,1
       jo        near ptr M00_L68
       mov       r8,rax
M00_L42:
       mov       rax,[rbx+8]
       mov       edx,[rax+8]
       movsxd    rcx,r8d
       cmp       rdx,rcx
       jle       near ptr M00_L44
       cmp       r8d,[rax+8]
       jae       near ptr M00_L67
       mov       [rbp-80],r8
       mov       r10,[rax+r8*8+10]
       test      r10,r10
       je        short M00_L41
M00_L43:
       mov       r9,[r10+10]
       mov       [rbp-0B8],r9
       mov       [rbp-0B0],r10
       lea       rax,[r10+18]
       mov       r11d,[rsi+8]
       mov       [rbp-70],r11d
       mov       ecx,r11d
       mov       [rbp-68],r13d
       mov       eax,[rax]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       ecx,edx
       mov       [rbp-60],ecx
       mov       eax,ecx
       cdq
       idiv      dword ptr [rbp-68]
       mov       [rbp-64],edx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C0],rax
       mov       r8,[rbp-0B0]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-6C],r8d
       mov       r10d,[rbp-60]
       cmp       r10d,[rbp-70]
       jae       near ptr M00_L67
       mov       r11d,r10d
       mov       [rbp-78],r11
       mov       rcx,[rsi+r11*8+10]
       mov       [rbp-0C8],rcx
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0C0]
       mov       ecx,[rbp-6C]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-60]
       cmp       ecx,[rbp-70]
       jae       near ptr M00_L67
       mov       rcx,[rbp-78]
       lea       rcx,[rsi+rcx*8+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       eax,[rbp-64]
       cmp       eax,[r12+8]
       jae       near ptr M00_L67
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rax],edx
       mov       r8,[rbp-0B8]
       mov       rax,r8
       test      rax,rax
       mov       r10,rax
       jne       near ptr M00_L43
       jmp       near ptr M00_L41
M00_L44:
       mov       r9d,[rsi+8]
       mov       ebx,r9d
       mov       eax,ebx
       test      edi,edi
       jne       near ptr M00_L70
       cdq
       idiv      r13d
       cmp       eax,1
       jle       near ptr M00_L58
M00_L45:
       mov       r11,[rbp-90]
       mov       [r11+18],eax
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Tables
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r11,[rbp-90]
       lea       rcx,[r11+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L71
M00_L46:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       cmp       r12d,[r13+8]
       jae       short M00_L49
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rax,rcx
       test      rax,rax
       je        short M00_L48
       mov       [rbp-0A8],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L50
M00_L47:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L51
M00_L48:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L49:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L50:
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFCF61C41F8]
       jmp       short M00_L47
M00_L51:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-48],edx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L46
       jmp       near ptr M00_L36
M00_L52:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       cmp       edi,[rsi+8]
       jae       short M00_L55
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L54
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L56
M00_L53:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L57
M00_L54:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L56:
       mov       rcx,r14
       call      qword ptr [7FFCF61C41F8]
       jmp       short M00_L53
M00_L57:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-48],edx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L52
       jmp       near ptr M00_L27
M00_L58:
       mov       eax,1
       jmp       near ptr M00_L45
M00_L59:
       mov       r11,[rbp-90]
       movsxd    rcx,dword ptr [r11+18]
       imul      rcx,2
       jo        short M00_L68
       cmp       rcx,7FFFFFFF
       jle       short M00_L60
       mov       eax,7FFFFFFF
       jmp       short M00_L61
M00_L60:
       mov       rax,rcx
M00_L61:
       movsxd    rcx,eax
       cmp       rax,rcx
       jne       short M00_L68
       mov       [r11+18],eax
       jmp       short M00_L71
M00_L62:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M00_L30
M00_L63:
       mov       r14,[rbx+10]
       jmp       near ptr M00_L40
M00_L64:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L37
M00_L65:
       mov       rdx,rax
       call      qword ptr [7FFCF5EDF3F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L66:
       mov       rdx,rax
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L67:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L68:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L69:
       mov       [rsp+20],r14d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,r13
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5F77738]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L37
M00_L70:
       mov       eax,7FFFFFFF
       jmp       near ptr M00_L45
M00_L71:
       xor       ebx,ebx
       cmp       dword ptr [rbp-48],0
       jle       short M00_L74
M00_L72:
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M00_L91
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        near ptr M00_L90
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L87
M00_L73:
       add       ebx,1
       jo        near ptr M00_L92
       cmp       ebx,[rbp-48]
       jl        short M00_L72
M00_L74:
       test      r15d,r15d
       je        near ptr M00_L03
       mov       eax,[rbp-3C]
       add       eax,1
       jo        near ptr M00_L92
       mov       [rbp-3C],eax
       jmp       near ptr M00_L03
M00_L75:
       mov       eax,[rdi+0C]
       mov       [rdi+8],eax
       jmp       near ptr M00_L93
M00_L76:
       cmp       edx,4
       jb        short M00_L80
M00_L77:
       add       r8d,[rax]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L78:
       mov       rcx,rdi
       mov       r11,7FFCF5851578
       call      qword ptr [r11]
       mov       rbx,rax
       jmp       near ptr M00_L04
M00_L79:
       xor       eax,eax
       jmp       near ptr M00_L08
M00_L80:
       mov       r9d,80
       test      dl,1
       je        short M00_L81
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rax+r9]
       or        r9d,8000
M00_L81:
       test      dl,2
       je        short M00_L82
       shl       r9d,10
       movzx     edx,word ptr [rax]
       or        r9d,edx
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L82:
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L83:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L08
M00_L84:
       mov       rcx,rax
       mov       rdx,rbx
       mov       r11,7FFCF5851598
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L85:
       mov       ecx,eax
       mov       rdx,[rbp-0A0]
       call      qword ptr [7FFCF612EF58]
       jmp       near ptr M00_L21
M00_L86:
       call      M00_L102
       jmp       near ptr M00_L09
M00_L87:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612EF58]
       jmp       near ptr M00_L73
M00_L88:
       mov       rcx,rdi
       mov       r11,7FFCF5851570
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L78
       jmp       near ptr M00_L101
M00_L89:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFCF61C74C8]
       int       3
M00_L90:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L91:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L92:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L93:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       ecx,[rbp-3C]
       mov       [rax+38],ecx
       add       rsp,0C8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L94:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L95:
       call      qword ptr [7FFCF5B2E328]
       mov       ecx,28FE
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B277C8]
       mov       rdi,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B277C8]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFCF5907888]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B277C8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFCF5907888]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFCF612E6A0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF612E6B8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L96:
       mov       rcx,rax
       mov       r11,7FFCF5851588
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       je        short M00_L99
       jmp       near ptr M00_L00
M00_L97:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L98:
       mov       rcx,rbx
       mov       r11,7FFCF5851590
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L99:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,163B4002D58
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L100:
       mov       rcx,rbx
       mov       r11,7FFCF5851568
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L101:
       mov       rcx,rdi
       mov       r11,7FFCF5851580
       call      qword ptr [r11]
       jmp       near ptr M00_L93
M00_L102:
       sub       rsp,38
       cmp       dword ptr [rbp-44],0
       je        short M00_L103
       cmp       qword ptr [rbp-0A0],0
       je        short M00_L104
       mov       rcx,[rbp-0A0]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L103
       mov       ecx,eax
       mov       rdx,[rbp-0A0]
       call      qword ptr [7FFCF612EF58]
M00_L103:
       nop
       add       rsp,38
       ret
M00_L104:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L105
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L106
       mov       [rbp-48],ecx
M00_L105:
       add       rsp,38
       ret
M00_L106:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L107
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L108
       mov       [rbp-48],ecx
M00_L107:
       add       rsp,38
       ret
M00_L108:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L109
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L110
       mov       [rbp-48],ecx
M00_L109:
       add       rsp,38
       ret
M00_L110:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L111
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L112
       mov       [rbp-48],ecx
M00_L111:
       add       rsp,38
       ret
M00_L112:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       xor       ebx,ebx
       cmp       ebx,[rbp-48]
       jge       short M00_L118
M00_L113:
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M00_L116
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        short M00_L115
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L114
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612EF58]
M00_L114:
       add       ebx,1
       jo        short M00_L117
       cmp       ebx,[rbp-48]
       jl        short M00_L113
       jmp       short M00_L118
M00_L115:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE50]
       int       3
M00_L116:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L117:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L118:
       add       rsp,38
       ret
       sub       rsp,38
       cmp       qword ptr [rbp-88],0
       je        short M00_L119
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-88]
       cmp       [rdi],rcx
       je        short M00_L119
       mov       rcx,rdi
       mov       r11,7FFCF5851580
       call      qword ptr [r11]
M00_L119:
       nop
       add       rsp,38
       ret
; Total bytes of code 3818
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M01_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M01_L01
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFCF612CE28]
       int       3
M01_L01:
       call      qword ptr [7FFCF61C4FA8]
       int       3
; Total bytes of code 45
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
; 				newLength = FindNextValidLength((currentLength * 2) + 1);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return newLength <= maxLength;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (OverflowException)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^
; 			newLength = maxLength;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+20],r8d
       mov       [rbp+28],r9
       imul      ecx,edx,2
       jo        near ptr M02_L02
       add       ecx,1
       jo        short M02_L02
       nop       dword ptr [rax]
       jmp       short M02_L01
       nop       word ptr [rax+rax]
M02_L00:
       add       ecx,2
       jo        short M02_L02
M02_L01:
       mov       edx,55555556
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       add       eax,edx
       lea       eax,[rax+rax*2]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,66666667
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       eax,edx
       lea       eax,[rax+rax*4]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,92492493
       mov       eax,edx
       imul      ecx
       add       edx,ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       edx,[rax*8]
       sub       edx,eax
       mov       eax,ecx
       sub       eax,edx
       je        short M02_L00
       mov       [r9],ecx
       cmp       [r9],r8d
       setle     al
       movzx     eax,al
       mov       [rbp-4],eax
       jmp       short M02_L03
M02_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L03:
       mov       eax,[rbp-4]
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       r9,[rbp+28]
       mov       r8d,[rbp+20]
       mov       [r9],r8d
       xor       eax,eax
       mov       [rbp-4],eax
       lea       rax,[M02_L03]
       add       rsp,28
       ret
; Total bytes of code 205
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       rsi,rbx
       je        short M03_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M03_L06
M03_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       add       rbx,4000
       add       rsi,4000
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L04
M03_L01:
       cmp       rdi,4000
       ja        short M03_L00
M03_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L05
M03_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L04:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L01
M03_L05:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L03
M03_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M03_L07
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
M03_L07:
       cmp       rdi,4000
       ja        short M03_L06
       jmp       short M03_L02
; Total bytes of code 199
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L03
       test      r8b,18
       jne       short M04_L00
       test      r8b,4
       je        short M04_L02
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M04_L01
M04_L00:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
M04_L01:
       vzeroupper
       ret
M04_L02:
       test      r8,r8
       je        short M04_L01
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L01
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L01
M04_L03:
       cmp       r8,40
       ja        short M04_L07
M04_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M04_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M04_L06
M04_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M04_L01
M04_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L05
M04_L07:
       cmp       r8,800
       ja        short M04_L11
       cmp       r8,100
       jb        short M04_L08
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
M04_L08:
       mov       r9,r8
       shr       r9,6
M04_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M04_L04
       jmp       near ptr M04_L05
M04_L10:
       cmp       rcx,rdx
       jne       short M04_L11
       cmp       [rdx],dl
       jmp       near ptr M04_L01
M04_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF59066E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M05_L09
       test      rsi,rsi
       je        near ptr M05_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M05_L10
M05_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M05_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M05_L07
       sub       edi,eax
       js        near ptr M05_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M05_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M05_L06
       sub       ebp,eax
       js        near ptr M05_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M05_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFD433DA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M05_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M05_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M05_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M05_L15
M05_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M05_L04:
       cmp       r8,4000
       jbe       short M05_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M05_L02
       jmp       near ptr M05_L14
M05_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L10:
       call      qword ptr [7FFD433D3788]
       mov       rbx,rax
       call      qword ptr [7FFD433DED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFD433F1910]
       int       3
M05_L12:
       call      qword ptr [7FFD433D3550]
       mov       rdi,rax
       call      qword ptr [7FFD433DDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L13:
       call      qword ptr [7FFD433D3550]
       mov       rbp,rax
       call      qword ptr [7FFD433DDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L14:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L02
M05_L15:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L03
M05_L16:
       call      qword ptr [7FFD433D3578]
       mov       rbx,rax
       call      qword ptr [7FFD433DE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DC240]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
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
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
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
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,1A4490D0008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFCF61C4C60]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFCF5905C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.AddRange()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-90],xmm4
       xor       eax,eax
       mov       [rbp-80],rax
       mov       [rbp+10],rcx
       mov       r11,[rcx+2F0]
       mov       [rbp-88],r11
       mov       rbx,[rcx+2E8]
       cmp       [r11],r11b
       test      rbx,rbx
       je        near ptr M00_L95
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rbx],rax
       jne       near ptr M00_L100
       mov       rax,[rbx+8]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rax],rdx
       jne       near ptr M00_L96
       mov       esi,[rax+8]
       test      esi,esi
       je        near ptr M00_L99
M00_L00:
       mov       rbx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rbx],rax
       jne       near ptr M00_L98
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L94
       test      byte ptr [7FFCF6155E58],1
       je        near ptr M00_L97
M00_L01:
       mov       rax,1E2A2402D58
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-80],rdi
M00_L03:
       mov       rax,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-80]
       cmp       [rdi],rax
       jne       near ptr M00_L88
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L75
       mov       [rdi+8],eax
       mov       eax,[rdi+8]
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L89
       mov       rax,[rdi+10]
       mov       edx,[rdi+8]
       cmp       edx,[rax+8]
       jae       near ptr M00_L91
       mov       rbx,[rax+rdx*8+10]
M00_L04:
       test      rbx,rbx
       je        short M00_L03
       mov       r11,[rbp-88]
       mov       rax,[r11+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M00_L84
       mov       rdx,[rbx+28]
       test      rdx,rdx
       je        near ptr M00_L79
       mov       rax,1E2A2400068
       mov       rax,[rax]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],r8
       jne       near ptr M00_L83
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,0D17422D6
       mov       r10d,7D2011C2
       cmp       edx,8
       jb        near ptr M00_L76
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rax]
       mov       esi,[rax+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       esi,r8d
       mov       r8d,r10d
       xor       r8d,esi
       rol       esi,14
       add       esi,r8d
       rol       r8d,9
       xor       r8d,esi
       rol       esi,1B
       add       esi,r8d
       rol       r8d,13
       mov       r10d,esi
       add       rax,8
       dec       r9d
       mov       ecx,r8d
       mov       r8d,r10d
       mov       r10d,ecx
       jne       short M00_L05
       test      dl,4
       jne       near ptr M00_L77
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       eax,[rax+r9-4]
       shr       eax,8
       or        eax,80000000
       not       edx
       shl       edx,3
       shrx      edx,eax,edx
M00_L07:
       add       edx,r8d
       mov       eax,r10d
       xor       eax,edx
       rol       edx,14
       add       edx,eax
       rol       eax,9
       xor       eax,edx
       rol       edx,1B
       add       edx,eax
       rol       eax,13
       xor       eax,edx
       mov       r8d,edx
       rol       r8d,14
       add       r8d,eax
       rol       eax,9
       xor       eax,r8d
       rol       r8d,1B
       add       r8d,eax
       rol       eax,13
       xor       eax,r8d
M00_L08:
       mov       [rbp-90],rbx
       mov       [rbp-40],eax
M00_L09:
       mov       r11,[rbp-88]
       mov       rbx,[r11+10]
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       mov       r8,[rbx+10]
       mov       r10d,[r8+8]
       mov       eax,[rbp-40]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r10d
       mov       edi,edx
       cmp       edi,[r8+8]
       jae       near ptr M00_L91
       mov       ecx,edi
       mov       rcx,[r8+rcx*8+10]
       mov       [rbp-98],rcx
       xor       ecx,ecx
       mov       [rbp-44],ecx
       cmp       qword ptr [rbp-98],0
       je        near ptr M00_L15
       mov       rcx,[rbp-98]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M00_L16
M00_L10:
       mov       dword ptr [rbp-44],1
       mov       r11,[rbp-88]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L86
       mov       r14d,[rbp-40]
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       r15,[rcx+rdx*8+10]
       test      r15,r15
       je        short M00_L13
M00_L11:
       cmp       r14d,[r15+18]
       je        near ptr M00_L17
M00_L12:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M00_L11
M00_L13:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r13,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r15+8]
       mov       rdx,[rbp-90]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r15+18],r14d
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M00_L18
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M00_L19
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       short M00_L18
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       r11,[rbp-88]
       cmp       ecx,[r11+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M00_L14:
       movzx     esi,r13b
       jmp       short M00_L20
M00_L15:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L16:
       mov       rcx,[rbp-98]
       call      qword ptr [7FFCF61C4150]
       jmp       near ptr M00_L10
M00_L17:
       mov       rcx,[r11+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-90]
       mov       r11,7FFCF58513E0
       call      qword ptr [r11]
       test      eax,eax
       mov       r11,[rbp-88]
       je        near ptr M00_L12
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M00_L14
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L20:
       mov       rcx,[rbp-98]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L85
M00_L21:
       test      esi,esi
       je        near ptr M00_L74
       xor       ecx,ecx
       mov       [rbp-48],ecx
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M00_L47
       cmp       dword ptr [rsi+8],0
       jle       near ptr M00_L47
M00_L22:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L24
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L25
M00_L23:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L26
M00_L24:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L25:
       mov       rcx,r14
       call      qword ptr [7FFCF61C4150]
       jmp       short M00_L23
M00_L26:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-48],ecx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L22
M00_L27:
       mov       r11,[rbp-88]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L71
       xor       edx,edx
       xor       r9d,r9d
       mov       rcx,[rbx+18]
       cmp       dword ptr [rcx+8],0
       je        short M00_L29
M00_L28:
       mov       rcx,[rbx+18]
       cmp       r9d,[rcx+8]
       jae       near ptr M00_L67
       movsxd    rcx,dword ptr [rcx+r9*4+10]
       add       rdx,rcx
       jo        near ptr M00_L68
       add       r9d,1
       jo        near ptr M00_L68
       mov       rcx,[rbx+18]
       mov       ecx,[rcx+8]
       movsxd    r8,r9d
       cmp       rcx,r8
       jg        short M00_L28
M00_L29:
       mov       r9,[rbx+8]
       mov       ecx,[r9+8]
       shr       rcx,2
       cmp       rcx,rdx
       jg        near ptr M00_L60
       xor       edx,edx
       mov       [rbp-58],edx
       mov       edx,[r9+8]
       lea       r9,[rbp-58]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF6127408]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M00_L63
       mov       esi,[rbp-58]
       xor       edi,edi
M00_L30:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M00_L36
       test      r13,r13
       je        near ptr M00_L53
       cmp       [r13+8],r14d
       jl        near ptr M00_L53
M00_L31:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       mov       ecx,r12d
       mov       rax,[r13+rcx*8+10]
       test      rax,rax
       je        short M00_L33
       mov       [rbp-0A0],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L34
M00_L32:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L35
M00_L33:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L34:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF61C4150]
       jmp       short M00_L32
M00_L35:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-48],ecx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L31
M00_L36:
       mov       r11,[rbp-88]
       cmp       byte ptr [r11+1C],0
       je        near ptr M00_L44
       mov       r14,[rbx+10]
       cmp       dword ptr [r14+8],400
       jge       near ptr M00_L44
       mov       edx,[r14+8]
       imul      rdx,2
       jo        near ptr M00_L68
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       mov       rcx,r14
       mov       r14d,[r14+8]
       test      rcx,rcx
       je        near ptr M00_L69
       mov       rdx,[rcx]
       cmp       rdx,[r13]
       jne       near ptr M00_L69
       cmp       dword ptr [rdx+4],18
       jne       near ptr M00_L69
       cmp       r14d,[rcx+8]
       ja        near ptr M00_L69
       cmp       r14d,[r13+8]
       ja        near ptr M00_L69
       mov       r8d,r14d
       movzx     eax,word ptr [rdx]
       imul      r8,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[r13+10]
       test      dword ptr [rdx],1000000
       je        near ptr M00_L66
       cmp       r8,4000
       ja        near ptr M00_L65
       mov       rdx,rax
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       near ptr M00_L64
M00_L37:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r12d,[r13+8]
       cmp       r12,r14
       jle       short M00_L39
M00_L38:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r14,r12
       jae       near ptr M00_L67
       lea       rcx,[r13+r14*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r14,1
       jo        near ptr M00_L68
       cmp       r12,r14
       jg        short M00_L38
M00_L39:
       mov       r14,r13
M00_L40:
       movsxd    rdx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       xor       r8d,r8d
       jmp       short M00_L42
M00_L41:
       mov       rax,[rbp-78]
       add       eax,1
       jo        near ptr M00_L68
       mov       r8,rax
M00_L42:
       mov       rax,[rbx+8]
       mov       edx,[rax+8]
       movsxd    rcx,r8d
       cmp       rdx,rcx
       jle       near ptr M00_L45
       cmp       r8d,[rax+8]
       jae       near ptr M00_L67
       mov       [rbp-78],r8
       mov       r10,[rax+r8*8+10]
       test      r10,r10
       je        short M00_L41
M00_L43:
       mov       r9,[r10+10]
       mov       [rbp-0B0],r9
       mov       [rbp-0A8],r10
       lea       rax,[r10+18]
       mov       r11d,[rsi+8]
       mov       [rbp-70],r11d
       mov       ecx,r11d
       mov       [rbp-68],r13d
       mov       eax,[rax]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       ecx,edx
       mov       [rbp-60],ecx
       mov       eax,ecx
       cdq
       idiv      dword ptr [rbp-68]
       mov       [rbp-64],edx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B8],rax
       mov       r8,[rbp-0A8]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-6C],r8d
       mov       r10d,[rbp-60]
       cmp       r10d,[rbp-70]
       jae       near ptr M00_L67
       mov       ecx,r10d
       mov       r11,[rsi+rcx*8+10]
       mov       [rbp-0C0],r11
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B8]
       mov       ecx,[rbp-6C]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-60]
       cmp       ecx,[rbp-70]
       jae       near ptr M00_L67
       lea       rcx,[rsi+rcx*8+10]
       mov       rdx,[rbp-0B8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       eax,[rbp-64]
       cmp       eax,[r12+8]
       jae       near ptr M00_L67
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rax],edx
       mov       r8,[rbp-0B0]
       mov       rax,r8
       test      rax,rax
       mov       r10,rax
       jne       near ptr M00_L43
       jmp       near ptr M00_L41
M00_L44:
       mov       r14,[rbx+10]
       jmp       near ptr M00_L40
M00_L45:
       mov       r9d,[rsi+8]
       mov       ebx,r9d
       mov       eax,ebx
       test      edi,edi
       jne       near ptr M00_L70
       cdq
       idiv      r13d
       cmp       eax,1
       jle       near ptr M00_L59
M00_L46:
       mov       r11,[rbp-88]
       mov       [r11+18],eax
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Tables
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r11,[rbp-88]
       lea       rcx,[r11+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L71
M00_L47:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       cmp       edi,[rsi+8]
       jae       short M00_L50
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L49
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L51
M00_L48:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L52
M00_L49:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L50:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L51:
       mov       rcx,r14
       call      qword ptr [7FFCF61C4150]
       jmp       short M00_L48
M00_L52:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-48],edx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L47
       jmp       near ptr M00_L27
M00_L53:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       cmp       r12d,[r13+8]
       jae       short M00_L56
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rax,rcx
       test      rax,rax
       je        short M00_L55
       mov       [rbp-0A0],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L57
M00_L54:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L58
M00_L55:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L56:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L57:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF61C4150]
       jmp       short M00_L54
M00_L58:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-48],edx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L53
       jmp       near ptr M00_L36
M00_L59:
       mov       eax,1
       jmp       near ptr M00_L46
M00_L60:
       mov       r11,[rbp-88]
       movsxd    rcx,dword ptr [r11+18]
       imul      rcx,2
       jo        short M00_L68
       cmp       rcx,7FFFFFFF
       jle       short M00_L61
       mov       eax,7FFFFFFF
       jmp       short M00_L62
M00_L61:
       mov       rax,rcx
M00_L62:
       movsxd    rcx,eax
       cmp       rax,rcx
       jne       short M00_L68
       mov       [r11+18],eax
       jmp       short M00_L71
M00_L63:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M00_L30
M00_L64:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L37
M00_L65:
       mov       rdx,rax
       call      qword ptr [7FFCF5EDF888]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L66:
       mov       rdx,rax
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L67:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L68:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L69:
       mov       [rsp+20],r14d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,r13
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5F77720]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L37
M00_L70:
       mov       eax,7FFFFFFF
       jmp       near ptr M00_L46
M00_L71:
       xor       ebx,ebx
       cmp       dword ptr [rbp-48],0
       jle       short M00_L74
M00_L72:
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M00_L91
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        near ptr M00_L90
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L87
M00_L73:
       add       ebx,1
       jo        near ptr M00_L92
       cmp       ebx,[rbp-48]
       jl        short M00_L72
M00_L74:
       test      r15d,r15d
       je        near ptr M00_L03
       mov       eax,[rbp-3C]
       add       eax,1
       jo        near ptr M00_L92
       mov       [rbp-3C],eax
       jmp       near ptr M00_L03
M00_L75:
       mov       eax,[rdi+0C]
       mov       [rdi+8],eax
       jmp       near ptr M00_L93
M00_L76:
       cmp       edx,4
       jb        short M00_L80
M00_L77:
       add       r8d,[rax]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L78:
       mov       rcx,rdi
       mov       r11,7FFCF58513B8
       call      qword ptr [r11]
       mov       rbx,rax
       jmp       near ptr M00_L04
M00_L79:
       xor       eax,eax
       jmp       near ptr M00_L08
M00_L80:
       mov       r9d,80
       test      dl,1
       je        short M00_L81
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rax+r9]
       or        r9d,8000
M00_L81:
       test      dl,2
       je        short M00_L82
       shl       r9d,10
       movzx     edx,word ptr [rax]
       or        r9d,edx
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L82:
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L83:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L08
M00_L84:
       mov       rcx,rax
       mov       rdx,rbx
       mov       r11,7FFCF58513D8
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L85:
       mov       ecx,eax
       mov       rdx,[rbp-98]
       call      qword ptr [7FFCF612F0A8]
       jmp       near ptr M00_L21
M00_L86:
       call      M00_L102
       jmp       near ptr M00_L09
M00_L87:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612F0A8]
       jmp       near ptr M00_L73
M00_L88:
       mov       rcx,rdi
       mov       r11,7FFCF58513B0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L78
       jmp       near ptr M00_L101
M00_L89:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFCF61C7780]
       int       3
M00_L90:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L91:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L92:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L93:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       ecx,[rbp-3C]
       mov       [rax+38],ecx
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L94:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L95:
       call      qword ptr [7FFCF5B2E328]
       mov       ecx,28FE
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdi,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BE4F20
       call      qword ptr [7FFCF5B27798]
       mov       rdx,rax
       mov       rcx,rdi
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
       call      qword ptr [7FFCF612E868]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF612E880]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L96:
       mov       rcx,rax
       mov       r11,7FFCF58513C8
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       je        short M00_L99
       jmp       near ptr M00_L00
M00_L97:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L98:
       mov       rcx,rbx
       mov       r11,7FFCF58513D0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L99:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1E2A2402D58
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L100:
       mov       rcx,rbx
       mov       r11,7FFCF58513A8
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L101:
       mov       rcx,rdi
       mov       r11,7FFCF58513C0
       call      qword ptr [r11]
       jmp       near ptr M00_L93
M00_L102:
       sub       rsp,38
       cmp       dword ptr [rbp-44],0
       je        short M00_L103
       cmp       qword ptr [rbp-98],0
       je        short M00_L104
       mov       rcx,[rbp-98]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L103
       mov       ecx,eax
       mov       rdx,[rbp-98]
       call      qword ptr [7FFCF612F0A8]
M00_L103:
       nop
       add       rsp,38
       ret
M00_L104:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L105
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L106
       mov       [rbp-48],ecx
M00_L105:
       add       rsp,38
       ret
M00_L106:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L107
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L108
       mov       [rbp-48],ecx
M00_L107:
       add       rsp,38
       ret
M00_L108:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L109
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L110
       mov       [rbp-48],ecx
M00_L109:
       add       rsp,38
       ret
M00_L110:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L111
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L112
       mov       [rbp-48],ecx
M00_L111:
       add       rsp,38
       ret
M00_L112:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       xor       ebx,ebx
       cmp       ebx,[rbp-48]
       jge       short M00_L118
M00_L113:
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M00_L116
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        short M00_L115
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L114
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612F0A8]
M00_L114:
       add       ebx,1
       jo        short M00_L117
       cmp       ebx,[rbp-48]
       jl        short M00_L113
       jmp       short M00_L118
M00_L115:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EFA0]
       int       3
M00_L116:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L117:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L118:
       add       rsp,38
       ret
       sub       rsp,38
       cmp       qword ptr [rbp-80],0
       je        short M00_L119
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-80]
       cmp       [rdi],rcx
       je        short M00_L119
       mov       rcx,rdi
       mov       r11,7FFCF58513C0
       call      qword ptr [r11]
M00_L119:
       nop
       add       rsp,38
       ret
; Total bytes of code 3786
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M01_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M01_L01
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFCF612DAB8]
       int       3
M01_L01:
       call      qword ptr [7FFCF61C4FA8]
       int       3
; Total bytes of code 45
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
; 				newLength = FindNextValidLength((currentLength * 2) + 1);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return newLength <= maxLength;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (OverflowException)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^
; 			newLength = maxLength;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+20],r8d
       mov       [rbp+28],r9
       imul      ecx,edx,2
       jo        near ptr M02_L02
       add       ecx,1
       jo        short M02_L02
       nop       dword ptr [rax]
       jmp       short M02_L01
       nop       word ptr [rax+rax]
M02_L00:
       add       ecx,2
       jo        short M02_L02
M02_L01:
       mov       edx,55555556
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       add       eax,edx
       lea       eax,[rax+rax*2]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,66666667
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       eax,edx
       lea       eax,[rax+rax*4]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,92492493
       mov       eax,edx
       imul      ecx
       add       edx,ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       edx,[rax*8]
       sub       edx,eax
       mov       eax,ecx
       sub       eax,edx
       je        short M02_L00
       mov       [r9],ecx
       cmp       [r9],r8d
       setle     al
       movzx     eax,al
       mov       [rbp-4],eax
       jmp       short M02_L03
M02_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L03:
       mov       eax,[rbp-4]
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       r9,[rbp+28]
       mov       r8d,[rbp+20]
       mov       [r9],r8d
       xor       eax,eax
       mov       [rbp-4],eax
       lea       rax,[M02_L03]
       add       rsp,28
       ret
; Total bytes of code 205
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       rsi,rbx
       je        short M03_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M03_L06
M03_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       add       rbx,4000
       add       rsi,4000
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L04
M03_L01:
       cmp       rdi,4000
       ja        short M03_L00
M03_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L05
M03_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L04:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L01
M03_L05:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L03
M03_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M03_L07
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
M03_L07:
       cmp       rdi,4000
       ja        short M03_L06
       jmp       short M03_L02
; Total bytes of code 199
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L03
       test      r8b,18
       jne       short M04_L00
       test      r8b,4
       je        short M04_L02
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M04_L01
M04_L00:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
M04_L01:
       vzeroupper
       ret
M04_L02:
       test      r8,r8
       je        short M04_L01
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L01
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L01
M04_L03:
       cmp       r8,40
       ja        short M04_L07
M04_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M04_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M04_L06
M04_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M04_L01
M04_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L05
M04_L07:
       cmp       r8,800
       ja        short M04_L11
       cmp       r8,100
       jb        short M04_L08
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
M04_L08:
       mov       r9,r8
       shr       r9,6
M04_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M04_L04
       jmp       near ptr M04_L05
M04_L10:
       cmp       rcx,rdx
       jne       short M04_L11
       cmp       [rdx],dl
       jmp       near ptr M04_L01
M04_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF59066E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M05_L09
       test      rsi,rsi
       je        near ptr M05_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M05_L10
M05_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M05_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M05_L07
       sub       edi,eax
       js        near ptr M05_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M05_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M05_L06
       sub       ebp,eax
       js        near ptr M05_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M05_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFD433DA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M05_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M05_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M05_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M05_L15
M05_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M05_L04:
       cmp       r8,4000
       jbe       short M05_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M05_L02
       jmp       near ptr M05_L14
M05_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L10:
       call      qword ptr [7FFD433D3788]
       mov       rbx,rax
       call      qword ptr [7FFD433DED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFD433F1910]
       int       3
M05_L12:
       call      qword ptr [7FFD433D3550]
       mov       rdi,rax
       call      qword ptr [7FFD433DDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L13:
       call      qword ptr [7FFD433D3550]
       mov       rbp,rax
       call      qword ptr [7FFD433DDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L14:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L02
M05_L15:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L03
M05_L16:
       call      qword ptr [7FFD433D3578]
       mov       rbx,rax
       call      qword ptr [7FFD433DE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DC240]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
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
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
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
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,22337250008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFCF61C4C60]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFCF5905C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.AddRange()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C8
       lea       rbp,[rsp+100]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-98],xmm4
       xor       eax,eax
       mov       [rbp-88],rax
       mov       [rbp+10],rcx
       mov       r11,[rcx+2F0]
       mov       [rbp-90],r11
       mov       rbx,[rcx+2E8]
       cmp       [r11],r11b
       test      rbx,rbx
       je        near ptr M00_L95
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rbx],rax
       jne       near ptr M00_L100
       mov       rax,[rbx+8]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rax],rdx
       jne       near ptr M00_L96
       mov       esi,[rax+8]
       test      esi,esi
       je        near ptr M00_L99
M00_L00:
       mov       rbx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rbx],rax
       jne       near ptr M00_L98
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L94
       test      byte ptr [7FFCF6165E48],1
       je        near ptr M00_L97
M00_L01:
       mov       rax,17943400D98
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-88],rdi
M00_L03:
       mov       rax,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-88]
       cmp       [rdi],rax
       jne       near ptr M00_L88
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L75
       mov       [rdi+8],eax
       mov       eax,[rdi+8]
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L89
       mov       rax,[rdi+10]
       mov       edx,[rdi+8]
       cmp       edx,[rax+8]
       jae       near ptr M00_L91
       mov       rbx,[rax+rdx*8+10]
M00_L04:
       test      rbx,rbx
       je        short M00_L03
       mov       r11,[rbp-90]
       mov       rax,[r11+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M00_L84
       mov       rdx,[rbx+28]
       test      rdx,rdx
       je        near ptr M00_L79
       mov       rax,1792D400068
       mov       rax,[rax]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],r8
       jne       near ptr M00_L83
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,0C8218696
       mov       r10d,852F47F7
       cmp       edx,8
       jb        near ptr M00_L76
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rax]
       mov       esi,[rax+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       esi,r8d
       mov       r8d,r10d
       xor       r8d,esi
       rol       esi,14
       add       esi,r8d
       rol       r8d,9
       xor       r8d,esi
       rol       esi,1B
       add       esi,r8d
       rol       r8d,13
       mov       r10d,esi
       add       rax,8
       dec       r9d
       mov       ecx,r8d
       mov       r8d,r10d
       mov       r10d,ecx
       jne       short M00_L05
       test      dl,4
       jne       near ptr M00_L77
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       eax,[rax+r9-4]
       shr       eax,8
       or        eax,80000000
       not       edx
       shl       edx,3
       shrx      edx,eax,edx
M00_L07:
       add       edx,r8d
       mov       eax,r10d
       xor       eax,edx
       rol       edx,14
       add       edx,eax
       rol       eax,9
       xor       eax,edx
       rol       edx,1B
       add       edx,eax
       rol       eax,13
       xor       eax,edx
       mov       r8d,edx
       rol       r8d,14
       add       r8d,eax
       rol       eax,9
       xor       eax,r8d
       rol       r8d,1B
       add       r8d,eax
       rol       eax,13
       xor       eax,r8d
M00_L08:
       mov       [rbp-98],rbx
       mov       [rbp-40],eax
M00_L09:
       mov       r11,[rbp-90]
       mov       rbx,[r11+10]
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       mov       r8,[rbx+10]
       mov       r10d,[r8+8]
       mov       eax,[rbp-40]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r10d
       mov       edi,edx
       cmp       edi,[r8+8]
       jae       near ptr M00_L91
       mov       ecx,edi
       mov       rcx,[r8+rcx*8+10]
       mov       [rbp-0A0],rcx
       xor       ecx,ecx
       mov       [rbp-44],ecx
       cmp       qword ptr [rbp-0A0],0
       je        near ptr M00_L15
       mov       rcx,[rbp-0A0]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M00_L16
M00_L10:
       mov       dword ptr [rbp-44],1
       mov       r11,[rbp-90]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L86
       mov       r14d,[rbp-40]
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       r15,[rcx+rdx*8+10]
       test      r15,r15
       je        short M00_L13
M00_L11:
       cmp       r14d,[r15+18]
       je        near ptr M00_L17
M00_L12:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M00_L11
M00_L13:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r13,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r15+8]
       mov       rdx,[rbp-98]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r15+18],r14d
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M00_L18
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M00_L19
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       short M00_L18
       nop       dword ptr [rax]
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       r11,[rbp-90]
       cmp       ecx,[r11+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M00_L14:
       movzx     esi,r13b
       jmp       short M00_L20
M00_L15:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L16:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF610FFD8]
       jmp       near ptr M00_L10
       nop       dword ptr [rax+rax]
M00_L17:
       mov       rcx,[r11+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-98]
       mov       r11,7FFCF58214F8
       call      qword ptr [r11]
       test      eax,eax
       mov       r11,[rbp-90]
       je        near ptr M00_L12
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M00_L14
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L20:
       mov       rcx,[rbp-0A0]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L85
M00_L21:
       test      esi,esi
       je        near ptr M00_L74
       xor       ecx,ecx
       mov       [rbp-48],ecx
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M00_L47
       cmp       dword ptr [rsi+8],0
       jle       near ptr M00_L47
M00_L22:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L24
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L25
M00_L23:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L26
M00_L24:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L25:
       mov       rcx,r14
       call      qword ptr [7FFCF610FFD8]
       jmp       short M00_L23
M00_L26:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-48],ecx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L22
M00_L27:
       mov       r11,[rbp-90]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L71
       xor       edx,edx
       xor       r9d,r9d
       mov       rcx,[rbx+18]
       cmp       dword ptr [rcx+8],0
       je        short M00_L29
M00_L28:
       mov       rcx,[rbx+18]
       cmp       r9d,[rcx+8]
       jae       near ptr M00_L67
       movsxd    rcx,dword ptr [rcx+r9*4+10]
       add       rdx,rcx
       jo        near ptr M00_L68
       add       r9d,1
       jo        near ptr M00_L68
       mov       rcx,[rbx+18]
       mov       ecx,[rcx+8]
       movsxd    r8,r9d
       cmp       rcx,r8
       jg        short M00_L28
M00_L29:
       mov       r9,[rbx+8]
       mov       ecx,[r9+8]
       shr       rcx,2
       cmp       rcx,rdx
       jg        near ptr M00_L60
       xor       edx,edx
       mov       [rbp-58],edx
       mov       edx,[r9+8]
       lea       r9,[rbp-58]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF610DD88]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M00_L63
       mov       esi,[rbp-58]
       xor       edi,edi
M00_L30:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M00_L36
       test      r13,r13
       je        near ptr M00_L53
       cmp       [r13+8],r14d
       jl        near ptr M00_L53
M00_L31:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       mov       ecx,r12d
       mov       rax,[r13+rcx*8+10]
       test      rax,rax
       je        short M00_L33
       mov       [rbp-0A8],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L34
M00_L32:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L35
M00_L33:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L34:
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFCF610FFD8]
       jmp       short M00_L32
M00_L35:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-48],ecx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L31
M00_L36:
       mov       r11,[rbp-90]
       cmp       byte ptr [r11+1C],0
       je        near ptr M00_L44
       mov       r14,[rbx+10]
       cmp       dword ptr [r14+8],400
       jge       near ptr M00_L44
       mov       edx,[r14+8]
       imul      rdx,2
       jo        near ptr M00_L68
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       mov       rcx,r14
       mov       r14d,[r14+8]
       test      rcx,rcx
       je        near ptr M00_L69
       mov       rdx,[rcx]
       cmp       rdx,[r13]
       jne       near ptr M00_L69
       cmp       dword ptr [rdx+4],18
       jne       near ptr M00_L69
       cmp       r14d,[rcx+8]
       ja        near ptr M00_L69
       cmp       r14d,[r13+8]
       ja        near ptr M00_L69
       mov       r8d,r14d
       movzx     eax,word ptr [rdx]
       imul      r8,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[r13+10]
       test      dword ptr [rdx],1000000
       je        near ptr M00_L66
       cmp       r8,4000
       ja        near ptr M00_L65
       mov       rdx,rax
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       near ptr M00_L64
M00_L37:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r12d,[r13+8]
       cmp       r12,r14
       jle       short M00_L39
M00_L38:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r14,r12
       jae       near ptr M00_L67
       lea       rcx,[r13+r14*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r14,1
       jo        near ptr M00_L68
       cmp       r12,r14
       jg        short M00_L38
M00_L39:
       mov       r14,r13
M00_L40:
       movsxd    rdx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       xor       r8d,r8d
       jmp       short M00_L42
M00_L41:
       mov       rax,[rbp-80]
       add       eax,1
       jo        near ptr M00_L68
       mov       r8,rax
M00_L42:
       mov       rax,[rbx+8]
       mov       edx,[rax+8]
       movsxd    rcx,r8d
       cmp       rdx,rcx
       jle       near ptr M00_L45
       cmp       r8d,[rax+8]
       jae       near ptr M00_L67
       mov       [rbp-80],r8
       mov       r10,[rax+r8*8+10]
       test      r10,r10
       je        short M00_L41
M00_L43:
       mov       r9,[r10+10]
       mov       [rbp-0B8],r9
       mov       [rbp-0B0],r10
       lea       rax,[r10+18]
       mov       r11d,[rsi+8]
       mov       [rbp-70],r11d
       mov       ecx,r11d
       mov       [rbp-68],r13d
       mov       eax,[rax]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       ecx,edx
       mov       [rbp-60],ecx
       mov       eax,ecx
       cdq
       idiv      dword ptr [rbp-68]
       mov       [rbp-64],edx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C0],rax
       mov       r8,[rbp-0B0]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-6C],r8d
       mov       r10d,[rbp-60]
       cmp       r10d,[rbp-70]
       jae       near ptr M00_L67
       mov       r11d,r10d
       mov       [rbp-78],r11
       mov       rcx,[rsi+r11*8+10]
       mov       [rbp-0C8],rcx
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0C0]
       mov       ecx,[rbp-6C]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-60]
       cmp       ecx,[rbp-70]
       jae       near ptr M00_L67
       mov       rcx,[rbp-78]
       lea       rcx,[rsi+rcx*8+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       eax,[rbp-64]
       cmp       eax,[r12+8]
       jae       near ptr M00_L67
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rax],edx
       mov       r8,[rbp-0B8]
       mov       rax,r8
       test      rax,rax
       mov       r10,rax
       jne       near ptr M00_L43
       jmp       near ptr M00_L41
M00_L44:
       mov       r14,[rbx+10]
       jmp       near ptr M00_L40
M00_L45:
       mov       r9d,[rsi+8]
       mov       ebx,r9d
       mov       eax,ebx
       test      edi,edi
       jne       near ptr M00_L70
       cdq
       idiv      r13d
       cmp       eax,1
       jle       near ptr M00_L59
M00_L46:
       mov       r11,[rbp-90]
       mov       [r11+18],eax
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Tables
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r11,[rbp-90]
       lea       rcx,[r11+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L71
M00_L47:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       cmp       edi,[rsi+8]
       jae       short M00_L50
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L49
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L51
M00_L48:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L52
M00_L49:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L50:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L51:
       mov       rcx,r14
       call      qword ptr [7FFCF610FFD8]
       jmp       short M00_L48
M00_L52:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-48],edx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L47
       jmp       near ptr M00_L27
M00_L53:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       cmp       r12d,[r13+8]
       jae       short M00_L56
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rax,rcx
       test      rax,rax
       je        short M00_L55
       mov       [rbp-0A8],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L57
M00_L54:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L58
M00_L55:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L56:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L57:
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFCF610FFD8]
       jmp       short M00_L54
M00_L58:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-48],edx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L53
       jmp       near ptr M00_L36
M00_L59:
       mov       eax,1
       jmp       near ptr M00_L46
M00_L60:
       mov       r11,[rbp-90]
       movsxd    rcx,dword ptr [r11+18]
       imul      rcx,2
       jo        short M00_L68
       cmp       rcx,7FFFFFFF
       jle       short M00_L61
       mov       eax,7FFFFFFF
       jmp       short M00_L62
M00_L61:
       mov       rax,rcx
M00_L62:
       movsxd    rcx,eax
       cmp       rax,rcx
       jne       short M00_L68
       mov       [r11+18],eax
       jmp       short M00_L71
M00_L63:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M00_L30
M00_L64:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L37
M00_L65:
       mov       rdx,rax
       call      qword ptr [7FFCF5EAF3F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L66:
       mov       rdx,rax
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L67:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L68:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L69:
       mov       [rsp+20],r14d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,r13
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5F47798]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L37
M00_L70:
       mov       eax,7FFFFFFF
       jmp       near ptr M00_L46
M00_L71:
       xor       ebx,ebx
       cmp       dword ptr [rbp-48],0
       jle       short M00_L74
M00_L72:
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M00_L91
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        near ptr M00_L90
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L87
M00_L73:
       add       ebx,1
       jo        near ptr M00_L92
       cmp       ebx,[rbp-48]
       jl        short M00_L72
M00_L74:
       test      r15d,r15d
       je        near ptr M00_L03
       mov       eax,[rbp-3C]
       add       eax,1
       jo        near ptr M00_L92
       mov       [rbp-3C],eax
       jmp       near ptr M00_L03
M00_L75:
       mov       eax,[rdi+0C]
       mov       [rdi+8],eax
       jmp       near ptr M00_L93
M00_L76:
       cmp       edx,4
       jb        short M00_L80
M00_L77:
       add       r8d,[rax]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L78:
       mov       rcx,rdi
       mov       r11,7FFCF58214D0
       call      qword ptr [r11]
       mov       rbx,rax
       jmp       near ptr M00_L04
M00_L79:
       xor       eax,eax
       jmp       near ptr M00_L08
M00_L80:
       mov       r9d,80
       test      dl,1
       je        short M00_L81
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rax+r9]
       or        r9d,8000
M00_L81:
       test      dl,2
       je        short M00_L82
       shl       r9d,10
       movzx     edx,word ptr [rax]
       or        r9d,edx
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L82:
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L83:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L08
M00_L84:
       mov       rcx,rax
       mov       rdx,rbx
       mov       r11,7FFCF58214F0
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L85:
       mov       ecx,eax
       mov       rdx,[rbp-0A0]
       call      qword ptr [7FFCF600F6C0]
       jmp       near ptr M00_L21
M00_L86:
       call      M00_L102
       jmp       near ptr M00_L09
M00_L87:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF600F6C0]
       jmp       near ptr M00_L73
M00_L88:
       mov       rcx,rdi
       mov       r11,7FFCF58214C8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L78
       jmp       near ptr M00_L101
M00_L89:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFCF6197F78]
       int       3
M00_L90:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L91:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L92:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L93:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       ecx,[rbp-3C]
       mov       [rax+38],ecx
       add       rsp,0C8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L94:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L95:
       call      qword ptr [7FFCF5AFE328]
       mov       ecx,28FE
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rdi,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BB4F20
       call      qword ptr [7FFCF5AF7798]
       mov       rdx,rax
       mov       rcx,rdi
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
       call      qword ptr [7FFCF600EDC0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF600EDD8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L96:
       mov       rcx,rax
       mov       r11,7FFCF58214E0
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       je        short M00_L99
       jmp       near ptr M00_L00
M00_L97:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L98:
       mov       rcx,rbx
       mov       r11,7FFCF58214E8
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L99:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,17943400D98
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L100:
       mov       rcx,rbx
       mov       r11,7FFCF58214C0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L101:
       mov       rcx,rdi
       mov       r11,7FFCF58214D8
       call      qword ptr [r11]
       jmp       near ptr M00_L93
M00_L102:
       sub       rsp,38
       cmp       dword ptr [rbp-44],0
       je        short M00_L103
       cmp       qword ptr [rbp-0A0],0
       je        short M00_L104
       mov       rcx,[rbp-0A0]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L103
       mov       ecx,eax
       mov       rdx,[rbp-0A0]
       call      qword ptr [7FFCF600F6C0]
M00_L103:
       nop
       add       rsp,38
       ret
M00_L104:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L105
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L106
       mov       [rbp-48],ecx
M00_L105:
       add       rsp,38
       ret
M00_L106:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L107
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L108
       mov       [rbp-48],ecx
M00_L107:
       add       rsp,38
       ret
M00_L108:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L109
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L110
       mov       [rbp-48],ecx
M00_L109:
       add       rsp,38
       ret
M00_L110:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L111
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L112
       mov       [rbp-48],ecx
M00_L111:
       add       rsp,38
       ret
M00_L112:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       xor       ebx,ebx
       cmp       ebx,[rbp-48]
       jge       short M00_L118
M00_L113:
       mov       r11,[rbp-90]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M00_L116
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        short M00_L115
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L114
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF600F6C0]
M00_L114:
       add       ebx,1
       jo        short M00_L117
       cmp       ebx,[rbp-48]
       jl        short M00_L113
       jmp       short M00_L118
M00_L115:
       xor       ecx,ecx
       call      qword ptr [7FFCF600F5B8]
       int       3
M00_L116:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L117:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L118:
       add       rsp,38
       ret
       sub       rsp,38
       cmp       qword ptr [rbp-88],0
       je        short M00_L119
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-88]
       cmp       [rdi],rcx
       je        short M00_L119
       mov       rcx,rdi
       mov       r11,7FFCF58214D8
       call      qword ptr [r11]
M00_L119:
       nop
       add       rsp,38
       ret
; Total bytes of code 3818
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M01_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M01_L01
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFCF6005B00]
       int       3
M01_L01:
       call      qword ptr [7FFCF6194F48]
       int       3
; Total bytes of code 45
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
; 				newLength = FindNextValidLength((currentLength * 2) + 1);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return newLength <= maxLength;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (OverflowException)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^
; 			newLength = maxLength;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+20],r8d
       mov       [rbp+28],r9
       imul      ecx,edx,2
       jo        near ptr M02_L02
       add       ecx,1
       jo        short M02_L02
       nop       dword ptr [rax]
       jmp       short M02_L01
       nop       word ptr [rax+rax]
M02_L00:
       add       ecx,2
       jo        short M02_L02
M02_L01:
       mov       edx,55555556
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       add       eax,edx
       lea       eax,[rax+rax*2]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,66666667
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       eax,edx
       lea       eax,[rax+rax*4]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,92492493
       mov       eax,edx
       imul      ecx
       add       edx,ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       edx,[rax*8]
       sub       edx,eax
       mov       eax,ecx
       sub       eax,edx
       je        short M02_L00
       mov       [r9],ecx
       cmp       [r9],r8d
       setle     al
       movzx     eax,al
       mov       [rbp-4],eax
       jmp       short M02_L03
M02_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L03:
       mov       eax,[rbp-4]
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       r9,[rbp+28]
       mov       r8d,[rbp+20]
       mov       [r9],r8d
       xor       eax,eax
       mov       [rbp-4],eax
       lea       rax,[M02_L03]
       add       rsp,28
       ret
; Total bytes of code 205
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       rsi,rbx
       je        short M03_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M03_L06
M03_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFD555006F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFD55843B10],0
       jne       short M03_L04
M03_L01:
       cmp       rdi,4000
       ja        short M03_L00
M03_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       short M03_L05
M03_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M03_L01
M03_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M03_L03
M03_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M03_L07
       call      CORINFO_HELP_POLL_GC
M03_L07:
       cmp       rdi,4000
       ja        short M03_L06
       jmp       short M03_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L03
       test      r8b,18
       jne       short M04_L00
       test      r8b,4
       je        short M04_L02
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M04_L01
M04_L00:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
M04_L01:
       vzeroupper
       ret
M04_L02:
       test      r8,r8
       je        short M04_L01
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L01
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L01
M04_L03:
       cmp       r8,40
       ja        short M04_L07
M04_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M04_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M04_L06
M04_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M04_L01
M04_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L05
M04_L07:
       cmp       r8,800
       ja        short M04_L11
       cmp       r8,100
       jb        short M04_L08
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
M04_L08:
       mov       r9,r8
       shr       r9,6
M04_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M04_L04
       jmp       near ptr M04_L05
M04_L10:
       cmp       rcx,rdx
       jne       short M04_L11
       cmp       [rdx],dl
       jmp       near ptr M04_L01
M04_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF58D66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M05_L09
       test      rsi,rsi
       je        near ptr M05_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M05_L10
M05_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M05_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M05_L07
       sub       edi,eax
       js        near ptr M05_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M05_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M05_L06
       sub       ebp,eax
       js        near ptr M05_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M05_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFD433DA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M05_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M05_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M05_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M05_L15
M05_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M05_L04:
       cmp       r8,4000
       jbe       short M05_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M05_L02
       jmp       near ptr M05_L14
M05_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L10:
       call      qword ptr [7FFD433D3788]
       mov       rbx,rax
       call      qword ptr [7FFD433DED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFD433F1910]
       int       3
M05_L12:
       call      qword ptr [7FFD433D3550]
       mov       rdi,rax
       call      qword ptr [7FFD433DDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L13:
       call      qword ptr [7FFD433D3550]
       mov       rbp,rax
       call      qword ptr [7FFD433DDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L14:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L02
M05_L15:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L03
M05_L16:
       call      qword ptr [7FFD433D3578]
       mov       rbx,rax
       call      qword ptr [7FFD433DE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DC240]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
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
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,1B9C22F0008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFCF6195368]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFCF58D5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.AddRange()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-90],xmm4
       xor       eax,eax
       mov       [rbp-80],rax
       mov       [rbp+10],rcx
       mov       r11,[rcx+2F0]
       mov       [rbp-88],r11
       mov       rbx,[rcx+2E8]
       cmp       [r11],r11b
       test      rbx,rbx
       je        near ptr M00_L96
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rbx],rax
       jne       near ptr M00_L101
       mov       rax,[rbx+8]
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rax],rdx
       jne       near ptr M00_L97
       mov       esi,[rax+8]
       test      esi,esi
       je        near ptr M00_L100
M00_L00:
       mov       rbx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rbx],rax
       jne       near ptr M00_L99
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L95
       test      byte ptr [7FFCF61C4270],1
       je        near ptr M00_L98
M00_L01:
       mov       rax,17A71002D70
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-80],rdi
M00_L03:
       mov       rax,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-80]
       cmp       [rdi],rax
       jne       near ptr M00_L89
       mov       eax,[rdi+8]
       inc       eax
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L76
       mov       [rdi+8],eax
       mov       eax,[rdi+8]
       cmp       eax,[rdi+0C]
       jae       near ptr M00_L90
       mov       rax,[rdi+10]
       mov       edx,[rdi+8]
       cmp       edx,[rax+8]
       jae       near ptr M00_L92
       mov       rbx,[rax+rdx*8+10]
M00_L04:
       test      rbx,rbx
       je        short M00_L03
       mov       r11,[rbp-88]
       mov       rax,[r11+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M00_L85
       mov       rdx,[rbx+28]
       test      rdx,rdx
       je        near ptr M00_L80
       mov       rax,17A71000068
       mov       rax,[rax]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],r8
       jne       near ptr M00_L84
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,24B5F50F
       mov       r10d,6D1E4B10
       cmp       edx,8
       jb        near ptr M00_L77
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rax]
       mov       esi,[rax+4]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       add       esi,r8d
       mov       r8d,r10d
       xor       r8d,esi
       rol       esi,14
       add       esi,r8d
       rol       r8d,9
       xor       r8d,esi
       rol       esi,1B
       add       esi,r8d
       rol       r8d,13
       mov       r10d,esi
       add       rax,8
       dec       r9d
       mov       ecx,r8d
       mov       r8d,r10d
       mov       r10d,ecx
       jne       short M00_L05
       test      dl,4
       jne       near ptr M00_L78
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       eax,[rax+r9-4]
       shr       eax,8
       or        eax,80000000
       not       edx
       shl       edx,3
       shrx      edx,eax,edx
M00_L07:
       add       edx,r8d
       mov       eax,r10d
       xor       eax,edx
       rol       edx,14
       add       edx,eax
       rol       eax,9
       xor       eax,edx
       rol       edx,1B
       add       edx,eax
       rol       eax,13
       xor       eax,edx
       mov       r8d,edx
       rol       r8d,14
       add       r8d,eax
       rol       eax,9
       xor       eax,r8d
       rol       r8d,1B
       add       r8d,eax
       rol       eax,13
       xor       eax,r8d
M00_L08:
       mov       [rbp-90],rbx
       mov       [rbp-40],eax
M00_L09:
       mov       r11,[rbp-88]
       mov       rbx,[r11+10]
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       mov       r8,[rbx+10]
       mov       r10d,[r8+8]
       mov       eax,[rbp-40]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r10d
       mov       edi,edx
       cmp       edi,[r8+8]
       jae       near ptr M00_L92
       mov       ecx,edi
       mov       rcx,[r8+rcx*8+10]
       mov       [rbp-98],rcx
       xor       ecx,ecx
       mov       [rbp-44],ecx
       cmp       qword ptr [rbp-98],0
       je        near ptr M00_L15
       mov       rcx,[rbp-98]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M00_L16
M00_L10:
       mov       dword ptr [rbp-44],1
       mov       r11,[rbp-88]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L87
       mov       r14d,[rbp-40]
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       r15,[rcx+rdx*8+10]
       test      r15,r15
       je        short M00_L13
M00_L11:
       cmp       r14d,[r15+18]
       je        near ptr M00_L17
M00_L12:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M00_L11
M00_L13:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r13,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r15+8]
       mov       rdx,[rbp-90]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r15+18],r14d
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M00_L18
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M00_L19
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       short M00_L18
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       r11,[rbp-88]
       cmp       ecx,[r11+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M00_L14:
       movzx     esi,r13b
       jmp       short M00_L20
M00_L15:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L16:
       mov       rcx,[rbp-98]
       call      qword ptr [7FFCF5FF6B38]
       jmp       near ptr M00_L10
M00_L17:
       mov       rcx,[r11+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-90]
       mov       r11,7FFCF58416B0
       call      qword ptr [r11]
       test      eax,eax
       mov       r11,[rbp-88]
       je        near ptr M00_L12
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M00_L14
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L20:
       mov       rcx,[rbp-98]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L86
M00_L21:
       test      esi,esi
       je        near ptr M00_L75
       xor       ecx,ecx
       mov       [rbp-48],ecx
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M00_L58
       cmp       dword ptr [rsi+8],0
       jle       near ptr M00_L58
M00_L22:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L24
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L25
M00_L23:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L26
M00_L24:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L25:
       mov       rcx,r14
       call      qword ptr [7FFCF5FF6B38]
       jmp       short M00_L23
M00_L26:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L69
       mov       [rbp-48],ecx
       add       edi,1
       jo        near ptr M00_L69
       test      edi,edi
       jle       short M00_L22
M00_L27:
       mov       r11,[rbp-88]
       cmp       rbx,[r11+10]
       jne       near ptr M00_L72
       xor       edx,edx
       xor       r9d,r9d
       mov       rcx,[rbx+18]
       cmp       dword ptr [rcx+8],0
       je        short M00_L29
M00_L28:
       mov       rcx,[rbx+18]
       cmp       r9d,[rcx+8]
       jae       near ptr M00_L68
       movsxd    rcx,dword ptr [rcx+r9*4+10]
       add       rdx,rcx
       jo        near ptr M00_L69
       add       r9d,1
       jo        near ptr M00_L69
       mov       rcx,[rbx+18]
       mov       ecx,[rcx+8]
       movsxd    r8,r9d
       cmp       rcx,r8
       jg        short M00_L28
M00_L29:
       mov       r9,[rbx+8]
       mov       r9d,[r9+8]
       shr       r9,2
       cmp       r9,rdx
       jg        near ptr M00_L56
       xor       edx,edx
       mov       [rbp-58],edx
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       lea       r9,[rbp-58]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF612F708]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        short M00_L30
       mov       esi,[rbp-58]
       xor       edi,edi
       jmp       short M00_L31
M00_L30:
       mov       esi,7FEFFFFF
       mov       edi,1
M00_L31:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M00_L37
       test      r13,r13
       je        near ptr M00_L43
       cmp       [r13+8],r14d
       jl        near ptr M00_L43
M00_L32:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       mov       ecx,r12d
       mov       rax,[r13+rcx*8+10]
       test      rax,rax
       je        short M00_L34
       mov       [rbp-0A0],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L35
M00_L33:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L36
M00_L34:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L35:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF5FF6B38]
       jmp       short M00_L33
M00_L36:
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        near ptr M00_L69
       mov       [rbp-48],ecx
       add       r12d,1
       jo        near ptr M00_L69
       cmp       r12d,r14d
       jl        short M00_L32
M00_L37:
       mov       r11,[rbp-88]
       cmp       byte ptr [r11+1C],0
       je        short M00_L38
       mov       rdx,[rbx+10]
       cmp       dword ptr [rdx+8],400
       jl        near ptr M00_L49
M00_L38:
       mov       r14,[rbx+10]
M00_L39:
       movsxd    rdx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       xor       r8d,r8d
       jmp       short M00_L41
M00_L40:
       mov       rax,[rbp-78]
       add       eax,1
       jo        near ptr M00_L69
       mov       r8,rax
M00_L41:
       mov       rax,[rbx+8]
       mov       edx,[rax+8]
       movsxd    rcx,r8d
       cmp       rdx,rcx
       jle       near ptr M00_L53
       cmp       r8d,[rax+8]
       jae       near ptr M00_L68
       mov       [rbp-78],r8
       mov       r10,[rax+r8*8+10]
       test      r10,r10
       je        short M00_L40
M00_L42:
       mov       r9,[r10+10]
       mov       [rbp-0B0],r9
       mov       [rbp-0A8],r10
       lea       rax,[r10+18]
       mov       r11d,[rsi+8]
       mov       [rbp-70],r11d
       mov       ecx,r11d
       mov       [rbp-68],r13d
       mov       eax,[rax]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       ecx,edx
       mov       [rbp-60],ecx
       mov       eax,ecx
       cdq
       idiv      dword ptr [rbp-68]
       mov       [rbp-64],edx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B8],rax
       mov       r8,[rbp-0A8]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-6C],r8d
       mov       r10d,[rbp-60]
       cmp       r10d,[rbp-70]
       jae       near ptr M00_L68
       mov       ecx,r10d
       mov       r11,[rsi+rcx*8+10]
       mov       [rbp-0C0],r11
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B8]
       mov       ecx,[rbp-6C]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-60]
       cmp       ecx,[rbp-70]
       jae       near ptr M00_L68
       lea       rcx,[rsi+rcx*8+10]
       mov       rdx,[rbp-0B8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       eax,[rbp-64]
       cmp       eax,[r12+8]
       jae       near ptr M00_L68
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M00_L69
       mov       [rax],edx
       mov       r8,[rbp-0B0]
       mov       rax,r8
       test      rax,rax
       mov       r10,rax
       jne       near ptr M00_L42
       jmp       near ptr M00_L40
M00_L43:
       xor       ecx,ecx
       mov       [rbp-5C],ecx
       cmp       r12d,[r13+8]
       jae       short M00_L46
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rax,rcx
       test      rax,rax
       je        short M00_L45
       mov       [rbp-0A0],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L47
M00_L44:
       mov       dword ptr [rbp-5C],1
       jmp       short M00_L48
M00_L45:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L46:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L47:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF5FF6B38]
       jmp       short M00_L44
M00_L48:
       mov       edx,[rbp-48]
       add       edx,1
       jo        near ptr M00_L69
       mov       [rbp-48],edx
       add       r12d,1
       jo        near ptr M00_L69
       cmp       r12d,r14d
       jl        short M00_L43
       jmp       near ptr M00_L37
M00_L49:
       mov       rdx,[rbx+10]
       mov       edx,[rdx+8]
       imul      rdx,2
       jo        near ptr M00_L69
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       mov       rcx,[rbx+10]
       mov       rdx,[rbx+10]
       mov       r13d,[rdx+8]
       test      rcx,rcx
       je        near ptr M00_L70
       mov       rdx,[rcx]
       cmp       rdx,[r14]
       jne       near ptr M00_L70
       cmp       dword ptr [rdx+4],18
       jne       near ptr M00_L70
       cmp       r13d,[rcx+8]
       ja        near ptr M00_L70
       cmp       r13d,[r14+8]
       ja        near ptr M00_L70
       mov       r8d,r13d
       movzx     eax,word ptr [rdx]
       imul      r8,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[r14+10]
       test      dword ptr [rdx],1000000
       je        near ptr M00_L65
       cmp       r8,4000
       ja        near ptr M00_L67
       mov       rdx,rax
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       near ptr M00_L66
M00_L50:
       mov       rcx,[rbx+10]
       mov       r13d,[rcx+8]
       mov       r12d,[r14+8]
       cmp       r12,r13
       jle       short M00_L52
M00_L51:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r13,r12
       jae       near ptr M00_L68
       lea       rcx,[r14+r13*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r13,1
       jo        near ptr M00_L69
       cmp       r12,r13
       jg        short M00_L51
M00_L52:
       jmp       near ptr M00_L39
M00_L53:
       mov       r9d,[rsi+8]
       mov       ebx,r9d
       mov       eax,ebx
       test      edi,edi
       je        short M00_L54
       mov       ecx,7FFFFFFF
       jmp       short M00_L55
M00_L54:
       cdq
       idiv      r13d
       cmp       eax,1
       jle       near ptr M00_L71
       mov       ecx,eax
M00_L55:
       mov       r11,[rbp-88]
       mov       [r11+18],ecx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Tables
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r11,[rbp-88]
       lea       rcx,[r11+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L72
M00_L56:
       mov       r11,[rbp-88]
       movsxd    rcx,dword ptr [r11+18]
       imul      rcx,2
       jo        near ptr M00_L69
       cmp       rcx,7FFFFFFF
       jle       short M00_L64
       mov       eax,7FFFFFFF
M00_L57:
       movsxd    rcx,eax
       cmp       rax,rcx
       jne       near ptr M00_L69
       mov       [r11+18],eax
       jmp       near ptr M00_L72
M00_L58:
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       cmp       edi,[rsi+8]
       jae       short M00_L61
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L60
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L62
M00_L59:
       mov       dword ptr [rbp-4C],1
       jmp       short M00_L63
M00_L60:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L61:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L62:
       mov       rcx,r14
       call      qword ptr [7FFCF5FF6B38]
       jmp       short M00_L59
M00_L63:
       mov       edx,[rbp-48]
       add       edx,1
       jo        short M00_L69
       mov       [rbp-48],edx
       add       edi,1
       jo        short M00_L69
       test      edi,edi
       jle       short M00_L58
       jmp       near ptr M00_L27
M00_L64:
       mov       rax,rcx
       jmp       short M00_L57
M00_L65:
       mov       rdx,rax
       call      qword ptr [7FFCF58F5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L50
M00_L66:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L50
M00_L67:
       mov       rdx,rax
       call      qword ptr [7FFCF5F542B8]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L50
M00_L68:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L69:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L70:
       mov       [rsp+20],r13d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,r14
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5ECF8B8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L50
M00_L71:
       mov       ecx,1
       jmp       near ptr M00_L55
M00_L72:
       xor       ebx,ebx
       cmp       dword ptr [rbp-48],0
       jle       short M00_L75
M00_L73:
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M00_L92
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        near ptr M00_L91
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L88
M00_L74:
       add       ebx,1
       jo        near ptr M00_L93
       cmp       ebx,[rbp-48]
       jl        short M00_L73
M00_L75:
       test      r15d,r15d
       je        near ptr M00_L03
       mov       eax,[rbp-3C]
       add       eax,1
       jo        near ptr M00_L93
       mov       [rbp-3C],eax
       jmp       near ptr M00_L03
M00_L76:
       mov       eax,[rdi+0C]
       mov       [rdi+8],eax
       jmp       near ptr M00_L94
M00_L77:
       cmp       edx,4
       jb        short M00_L81
M00_L78:
       add       r8d,[rax]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L79:
       mov       rcx,rdi
       mov       r11,7FFCF5841688
       call      qword ptr [r11]
       mov       rbx,rax
       jmp       near ptr M00_L04
M00_L80:
       xor       eax,eax
       jmp       near ptr M00_L08
M00_L81:
       mov       r9d,80
       test      dl,1
       je        short M00_L82
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rax+r9]
       or        r9d,8000
M00_L82:
       test      dl,2
       je        short M00_L83
       shl       r9d,10
       movzx     edx,word ptr [rax]
       or        r9d,edx
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L83:
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L84:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L08
M00_L85:
       mov       rcx,rax
       mov       rdx,rbx
       mov       r11,7FFCF58416A8
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L86:
       mov       ecx,eax
       mov       rdx,[rbp-98]
       call      qword ptr [7FFCF5FF6B50]
       jmp       near ptr M00_L21
M00_L87:
       call      M00_L103
       jmp       near ptr M00_L09
M00_L88:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF5FF6B50]
       jmp       near ptr M00_L74
M00_L89:
       mov       rcx,rdi
       mov       r11,7FFCF5841680
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L79
       jmp       near ptr M00_L102
M00_L90:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFCF61D7930]
       int       3
M00_L91:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L92:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L93:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L94:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       ecx,[rbp-3C]
       mov       [rax+38],ecx
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L95:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L96:
       call      qword ptr [7FFCF5B1E328]
       mov       ecx,28FE
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdi,rax
       mov       ecx,1AD3
       mov       rdx,7FFCF5BD4F20
       call      qword ptr [7FFCF5B17798]
       mov       rdx,rax
       mov       rcx,rdi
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
       call      qword ptr [7FFCF5FFFC60]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF5FFFC78]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L97:
       mov       rcx,rax
       mov       r11,7FFCF5841698
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       je        short M00_L100
       jmp       near ptr M00_L00
M00_L98:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L99:
       mov       rcx,rbx
       mov       r11,7FFCF58416A0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L100:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,17A71002D70
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L101:
       mov       rcx,rbx
       mov       r11,7FFCF5841678
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L102:
       mov       rcx,rdi
       mov       r11,7FFCF5841690
       call      qword ptr [r11]
       jmp       near ptr M00_L94
M00_L103:
       sub       rsp,38
       cmp       dword ptr [rbp-44],0
       je        short M00_L104
       cmp       qword ptr [rbp-98],0
       je        short M00_L105
       mov       rcx,[rbp-98]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L104
       mov       ecx,eax
       mov       rdx,[rbp-98]
       call      qword ptr [7FFCF5FF6B50]
M00_L104:
       nop
       add       rsp,38
       ret
M00_L105:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L106
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L107
       mov       [rbp-48],ecx
M00_L106:
       add       rsp,38
       ret
M00_L107:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L108
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L109
       mov       [rbp-48],ecx
M00_L108:
       add       rsp,38
       ret
M00_L109:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-4C],0
       je        short M00_L110
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L111
       mov       [rbp-48],ecx
M00_L110:
       add       rsp,38
       ret
M00_L111:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-5C],0
       je        short M00_L112
       mov       ecx,[rbp-48]
       add       ecx,1
       jo        short M00_L113
       mov       [rbp-48],ecx
M00_L112:
       add       rsp,38
       ret
M00_L113:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       xor       ebx,ebx
       cmp       ebx,[rbp-48]
       jge       short M00_L119
M00_L114:
       mov       r11,[rbp-88]
       mov       rcx,[r11+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M00_L117
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        short M00_L116
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L115
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF5FF6B50]
M00_L115:
       add       ebx,1
       jo        short M00_L118
       cmp       ebx,[rbp-48]
       jl        short M00_L114
       jmp       short M00_L119
M00_L116:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF77F8]
       int       3
M00_L117:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L118:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L119:
       add       rsp,38
       ret
       sub       rsp,38
       cmp       qword ptr [rbp-80],0
       je        short M00_L120
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-80]
       cmp       [rdi],rcx
       je        short M00_L120
       mov       rcx,rdi
       mov       r11,7FFCF5841690
       call      qword ptr [r11]
M00_L120:
       nop
       add       rsp,38
       ret
; Total bytes of code 3779
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M01_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M01_L01
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFCF5FF53C8]
       int       3
M01_L01:
       call      qword ptr [7FFCF61D5740]
       int       3
; Total bytes of code 45
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
; 				newLength = FindNextValidLength((currentLength * 2) + 1);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return newLength <= maxLength;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (OverflowException)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^
; 			newLength = maxLength;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+20],r8d
       mov       [rbp+28],r9
       imul      ecx,edx,2
       jo        near ptr M02_L02
       add       ecx,1
       jo        short M02_L02
       nop       dword ptr [rax]
       jmp       short M02_L01
       nop       word ptr [rax+rax]
M02_L00:
       add       ecx,2
       jo        short M02_L02
M02_L01:
       mov       edx,55555556
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       add       eax,edx
       lea       eax,[rax+rax*2]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,66666667
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       eax,edx
       lea       eax,[rax+rax*4]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,92492493
       mov       eax,edx
       imul      ecx
       add       edx,ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       edx,[rax*8]
       sub       edx,eax
       mov       eax,ecx
       sub       eax,edx
       je        short M02_L00
       mov       [r9],ecx
       cmp       [r9],r8d
       setle     al
       movzx     eax,al
       mov       [rbp-4],eax
       jmp       short M02_L03
M02_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L03:
       mov       eax,[rbp-4]
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       r9,[rbp+28]
       mov       r8d,[rbp+20]
       mov       [r9],r8d
       xor       eax,eax
       mov       [rbp-4],eax
       lea       rax,[M02_L03]
       add       rsp,28
       ret
; Total bytes of code 205
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M03_L03
       test      r8b,18
       jne       short M03_L02
       test      r8b,4
       je        short M03_L01
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
M03_L00:
       vzeroupper
       ret
M03_L01:
       test      r8,r8
       je        short M03_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L00
M03_L02:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L00
M03_L03:
       cmp       r8,40
       ja        short M03_L07
M03_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M03_L06
M03_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M03_L00
M03_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M03_L05
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M03_L05
M03_L07:
       cmp       r8,800
       ja        short M03_L11
       cmp       r8,100
       jb        short M03_L08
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
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L04
       jmp       near ptr M03_L05
M03_L10:
       cmp       rcx,rdx
       jne       short M03_L11
       cmp       [rdx],dl
       jmp       near ptr M03_L00
M03_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF58F66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       rsi,rbx
       je        short M04_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M04_L06
M04_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFD555006F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFD55843B10],0
       jne       short M04_L04
M04_L01:
       cmp       rdi,4000
       ja        short M04_L00
M04_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       short M04_L05
M04_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L01
M04_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L03
M04_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       je        short M04_L07
       call      CORINFO_HELP_POLL_GC
M04_L07:
       cmp       rdi,4000
       ja        short M04_L06
       jmp       short M04_L02
; Total bytes of code 184
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M05_L09
       test      rsi,rsi
       je        near ptr M05_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M05_L10
M05_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M05_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M05_L07
       sub       edi,eax
       js        near ptr M05_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M05_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M05_L06
       sub       ebp,eax
       js        near ptr M05_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M05_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFD433DA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M05_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M05_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M05_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M05_L15
M05_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M05_L04:
       cmp       r8,4000
       jbe       short M05_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M05_L02
       jmp       near ptr M05_L14
M05_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L10:
       call      qword ptr [7FFD433D3788]
       mov       rbx,rax
       call      qword ptr [7FFD433DED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFD433F1910]
       int       3
M05_L12:
       call      qword ptr [7FFD433D3550]
       mov       rdi,rax
       call      qword ptr [7FFD433DDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L13:
       call      qword ptr [7FFD433D3550]
       mov       rbp,rax
       call      qword ptr [7FFD433DDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L14:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L02
M05_L15:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L03
M05_L16:
       call      qword ptr [7FFD433D3578]
       mov       rbx,rax
       call      qword ptr [7FFD433DE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DC240]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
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
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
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
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,1BB06030008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFCF61D4EB8]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFCF58F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D04B98]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
       mov       rax,[rbp+10]
       mov       r8,[rax+2F0]
       mov       rcx,[rbp+10]
       mov       rdx,7FFCF61249C0
       call      qword ptr [7FFCF60F7198]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 71
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
; 		var locksAcquired = 0;
; 		^^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-8],eax
; 			this.AcquireAllLocks(ref locksAcquired);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rdx,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F71E0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].AcquireAllLocks(Int32 ByRef)
; 			var tables = this._tables;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+10]
       mov       [rbp-10],rax
; 			var locks = tables._locks;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       eax,[rax+8]
       mov       [rbp-14],eax
; 			Array.Clear(tables._countPerLock, 0, tables._countPerLock.Length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-10]
       mov       rax,[rax+18]
       mov       r8d,[rax+8]
       mov       rax,[rbp-10]
       mov       rcx,[rax+18]
       xor       edx,edx
       call      qword ptr [7FFCF60F71F8]; System.Array.Clear(System.Array, Int32, Int32)
; 			var buckets = tables._buckets;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-10]
       mov       rax,[rax+8]
       mov       [rbp-20],rax
; 			Array.Clear(buckets, 0, buckets.Length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-20]
       mov       r8d,[rax+8]
       mov       rcx,[rbp-20]
       xor       edx,edx
       call      qword ptr [7FFCF60F71F8]; System.Array.Clear(System.Array, Int32, Int32)
; 			this._budget = Math.Max(1, buckets.Length / lockCount);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-20]
       mov       eax,[rax+8]
       cdq
       idiv      dword ptr [rbp-14]
       mov       edx,eax
       mov       ecx,1
       call      qword ptr [7FFCF5AFDDD0]; System.Math.Max(Int32, Int32)
       mov       rcx,[rbp+10]
       mov       [rcx+18],eax
       call      M01_L00
       nop
       add       rsp,50
       pop       rbp
       ret
M01_L00:
       sub       rsp,28
; 			this.ReleaseLocks(0, locksAcquired);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-28],eax
       lea       rdx,[rbp-28]
       lea       r8,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F7210]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].ReleaseLocks(Int32 ByRef, Int32 ByRef)
; 		}
; 		^
       nop
       add       rsp,28
       ret
; Total bytes of code 210
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFCF610CAF0
       call      qword ptr [7FFCF5AF7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F7288]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF60F7240]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D34B98]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
       mov       rax,[rbp+10]
       mov       r8,[rax+2F0]
       mov       rcx,[rbp+10]
       mov       rdx,7FFCF6154840
       call      qword ptr [7FFCF61270A8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 71
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
; 		var locksAcquired = 0;
; 		^^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-8],eax
; 			this.AcquireAllLocks(ref locksAcquired);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       lea       rdx,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF61270F0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].AcquireAllLocks(Int32 ByRef)
; 			var tables = this._tables;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax+10]
       mov       [rbp-10],rax
; 			var locks = tables._locks;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       eax,[rax+8]
       mov       [rbp-14],eax
; 			Array.Clear(tables._countPerLock, 0, tables._countPerLock.Length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-10]
       mov       rax,[rax+18]
       mov       r8d,[rax+8]
       mov       rax,[rbp-10]
       mov       rcx,[rax+18]
       xor       edx,edx
       call      qword ptr [7FFCF6127108]; System.Array.Clear(System.Array, Int32, Int32)
; 			var buckets = tables._buckets;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-10]
       mov       rax,[rax+8]
       mov       [rbp-20],rax
; 			Array.Clear(buckets, 0, buckets.Length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-20]
       mov       r8d,[rax+8]
       mov       rcx,[rbp-20]
       xor       edx,edx
       call      qword ptr [7FFCF6127108]; System.Array.Clear(System.Array, Int32, Int32)
; 			this._budget = Math.Max(1, buckets.Length / lockCount);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-20]
       mov       eax,[rax+8]
       cdq
       idiv      dword ptr [rbp-14]
       mov       edx,eax
       mov       ecx,1
       call      qword ptr [7FFCF5B2DDD0]; System.Math.Max(Int32, Int32)
       mov       rcx,[rbp+10]
       mov       [rcx+18],eax
       call      M01_L00
       nop
       add       rsp,50
       pop       rbp
       ret
M01_L00:
       sub       rsp,28
; 			this.ReleaseLocks(0, locksAcquired);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-28],eax
       lea       rdx,[rbp-28]
       lea       r8,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6127120]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].ReleaseLocks(Int32 ByRef, Int32 ByRef)
; 		}
; 		^
       nop
       add       rsp,28
       ret
; Total bytes of code 210
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFCF613CA08
       call      qword ptr [7FFCF5B27B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6127198]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127150]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D14B98]; Precode of DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
       mov       rax,[rbp+10]
       mov       r8,[rax+2F0]
       mov       rcx,[rbp+10]
       mov       rdx,7FFCF6134840
       call      qword ptr [7FFCF6107090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 71
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M01_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFCF611CA08
       call      qword ptr [7FFCF5B07B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M01_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6107180]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107138]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D04B98]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
       mov       rax,[rbp+10]
       mov       r8,[rax+2F0]
       mov       rcx,[rbp+10]
       mov       rdx,7FFCF6124840
       call      qword ptr [7FFCF60F70D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 71
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Clear()
; 		var locksAcquired = 0;
; 		^^^^^^^^^^^^^^^^^^^^^^
; 			this.AcquireAllLocks(ref locksAcquired);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var tables = this._tables;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var locks = tables._locks;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			Array.Clear(tables._countPerLock, 0, tables._countPerLock.Length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var buckets = tables._buckets;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			Array.Clear(buckets, 0, buckets.Length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			this._budget = Math.Max(1, buckets.Length / lockCount);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			this.ReleaseLocks(0, locksAcquired);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       xor       eax,eax
       mov       [rbp-8],eax
       lea       rdx,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F7120]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].AcquireAllLocks(Int32 ByRef)
       mov       rax,[rbp+10]
       mov       rax,[rax+10]
       mov       [rbp-10],rax
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       eax,[rax+8]
       mov       [rbp-14],eax
       mov       rax,[rbp-10]
       mov       rax,[rax+18]
       mov       r8d,[rax+8]
       mov       rax,[rbp-10]
       mov       rcx,[rax+18]
       xor       edx,edx
       call      qword ptr [7FFCF60F7138]; System.Array.Clear(System.Array, Int32, Int32)
       mov       rax,[rbp-10]
       mov       rax,[rax+8]
       mov       [rbp-20],rax
       mov       rax,[rbp-20]
       mov       r8d,[rax+8]
       mov       rcx,[rbp-20]
       xor       edx,edx
       call      qword ptr [7FFCF60F7138]; System.Array.Clear(System.Array, Int32, Int32)
       mov       rax,[rbp-20]
       mov       eax,[rax+8]
       cdq
       idiv      dword ptr [rbp-14]
       mov       edx,eax
       mov       ecx,1
       call      qword ptr [7FFCF5AFDDD0]; System.Math.Max(Int32, Int32)
       mov       rcx,[rbp+10]
       mov       [rcx+18],eax
       call      M01_L00
       nop
       mov       rcx,7FFCF6232544
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,50
       pop       rbp
       ret
M01_L00:
       sub       rsp,28
       mov       rcx,7FFCF6232540
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       mov       [rbp-28],eax
       lea       rdx,[rbp-28]
       lea       r8,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F7150]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].ReleaseLocks(Int32 ByRef, Int32 ByRef)
       nop
       add       rsp,28
       ret
; Total bytes of code 241
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-20],rax
       cmp       qword ptr [rbp-20],0
       je        short M02_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFCF610CA08
       call      qword ptr [7FFCF5AF7B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M02_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F71C8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF60F7180]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       [rbp-50],rsi
       cmp       [rsi],sil
       xor       ecx,ecx
       mov       [rbp-34],ecx
       mov       rcx,[rsi+10]
       mov       rdi,[rcx+10]
       xor       r14d,r14d
       test      rdi,rdi
       je        near ptr M00_L18
       cmp       dword ptr [rdi+8],0
       jle       near ptr M00_L18
M00_L00:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L02
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L03
M00_L01:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L04
M00_L02:
       xor       ecx,ecx
       call      qword ptr [7FFCF611C318]
       int       3
M00_L03:
       mov       rcx,r15
       call      qword ptr [7FFCF611C360]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L01
M00_L04:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L00
M00_L05:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       mov       edi,[rcx+8]
       mov       rcx,[rsi+10]
       mov       r14,[rcx+10]
       mov       r15d,1
       cmp       edi,1
       jle       short M00_L12
       test      r14,r14
       je        short M00_L06
       cmp       [r14+8],edi
       jge       near ptr M00_L29
M00_L06:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       cmp       r15d,[r14+8]
       jae       short M00_L09
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L08
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L10
M00_L07:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L11
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF611C318]
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L10:
       mov       rcx,r13
       call      qword ptr [7FFCF611C360]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L07
M00_L11:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        near ptr M00_L35
       cmp       r15d,edi
       jl        short M00_L06
M00_L12:
       mov       rdi,[rsi+10]
       mov       rcx,[rdi+10]
       mov       r14d,[rcx+8]
       mov       rcx,[rdi+18]
       mov       rdx,[rdi+18]
       mov       edx,[rdx+8]
       test      rcx,rcx
       je        near ptr M00_L32
       lea       rax,[rcx+10]
       xor       r8d,r8d
       mov       r10,[rcx]
       cmp       dword ptr [r10+4],18
       jne       near ptr M00_L31
M00_L13:
       mov       r9d,r8d
       neg       r9d
       test      r8d,r8d
       jg        near ptr M00_L34
       test      r9d,r9d
       jl        near ptr M00_L34
       lea       r8d,[r9+rdx]
       cmp       r8d,[rcx+8]
       ja        near ptr M00_L34
       movzx     ecx,word ptr [r10]
       mov       r8d,r9d
       imul      r8,rcx
       add       r8,rax
       mov       edx,edx
       imul      rdx,rcx
       test      dword ptr [r10],1000000
       jne       near ptr M00_L30
       mov       rcx,r8
       call      qword ptr [7FFCF59057E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
M00_L14:
       mov       rdi,[rdi+8]
       mov       ecx,[rdi+8]
       lea       rdx,[rdi+10]
       xor       eax,eax
       mov       r8,[rdi]
       cmp       dword ptr [r8+4],18
       jne       near ptr M00_L33
M00_L15:
       mov       r10d,eax
       neg       r10d
       test      eax,eax
       jg        near ptr M00_L34
       test      r10d,r10d
       jl        near ptr M00_L34
       lea       eax,[r10+rcx]
       cmp       eax,[rdi+8]
       ja        near ptr M00_L34
       movzx     eax,word ptr [r8]
       imul      r10,rax
       add       r10,rdx
       mov       edx,ecx
       imul      rdx,rax
       test      dword ptr [r8],1000000
       jne       short M00_L16
       mov       rcx,r10
       call      qword ptr [7FFCF59057E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       jmp       short M00_L17
M00_L16:
       shr       rdx,3
       mov       rcx,r10
       call      qword ptr [7FFCF5F6CB28]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
M00_L17:
       mov       eax,[rdi+8]
       xor       edx,edx
       div       r14d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
       mov       [rsi+18],ecx
       jmp       near ptr M00_L36
M00_L18:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       cmp       r14d,[rdi+8]
       jae       short M00_L21
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L20
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L22
M00_L19:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L23
M00_L20:
       xor       ecx,ecx
       call      qword ptr [7FFCF611C318]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rcx,r15
       call      qword ptr [7FFCF611C360]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L19
M00_L23:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L18
       jmp       near ptr M00_L05
M00_L24:
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L26
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L27
M00_L25:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L28
M00_L26:
       xor       ecx,ecx
       call      qword ptr [7FFCF611C318]
       int       3
M00_L27:
       mov       rcx,r13
       call      qword ptr [7FFCF611C360]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L25
M00_L28:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        short M00_L35
       cmp       r15d,edi
       jge       near ptr M00_L12
M00_L29:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       jmp       short M00_L24
M00_L30:
       shr       rdx,3
       mov       rcx,r8
       call      qword ptr [7FFCF5F6CB28]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M00_L14
M00_L31:
       mov       r9d,[r10+4]
       add       r9d,0FFFFFFE8
       shr       r9d,3
       movsxd    r8,r9d
       mov       r8d,[rax+r8*4]
       shl       r9d,3
       movsxd    r9,r9d
       add       rax,r9
       jmp       near ptr M00_L13
M00_L32:
       mov       ecx,2
       call      qword ptr [7FFCF5B2C258]
       int       3
M00_L33:
       mov       r10d,[r8+4]
       add       r10d,0FFFFFFE8
       shr       r10d,3
       movsxd    rax,r10d
       mov       eax,[rdx+rax*4]
       shl       r10d,3
       movsxd    r10,r10d
       add       rdx,r10
       jmp       near ptr M00_L15
M00_L34:
       call      qword ptr [7FFCF61B6B08]
       int       3
M00_L35:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L36:
       xor       edi,edi
       cmp       dword ptr [rbp-34],0
       jle       short M00_L39
M00_L37:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L42
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L41
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       jne       short M00_L40
M00_L38:
       add       edi,1
       jo        short M00_L43
       cmp       edi,[rbp-34]
       jl        short M00_L37
M00_L39:
       mov       rcx,[rbx+2F0]
       mov       [rbp-48],rcx
       mov       rdi,[rbx+90]
       mov       rdx,[rbp-48]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rdi+8],rax
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L40:
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF611C330]
       jmp       short M00_L38
M00_L41:
       xor       ecx,ecx
       call      qword ptr [7FFCF611C318]
       int       3
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L43:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L44
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L45
       mov       [rbp-34],ecx
M00_L44:
       add       rsp,28
       ret
M00_L45:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L46
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L47
       mov       [rbp-34],ecx
M00_L46:
       add       rsp,28
       ret
M00_L47:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L48
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L49
       mov       [rbp-34],ecx
M00_L48:
       add       rsp,28
       ret
M00_L49:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L50
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L51
       mov       [rbp-34],ecx
M00_L50:
       add       rsp,28
       ret
M00_L51:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       edi,edi
       cmp       edi,[rbp-34]
       jge       short M00_L57
M00_L52:
       mov       rsi,[rbp-50]
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L55
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L54
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L53
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF611C330]
M00_L53:
       add       edi,1
       jo        short M00_L56
       cmp       edi,[rbp-34]
       jl        short M00_L52
       jmp       short M00_L57
M00_L54:
       xor       ecx,ecx
       call      qword ptr [7FFCF611C318]
       int       3
M00_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L56:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L57:
       add       rsp,28
       ret
; Total bytes of code 1262
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbx
       test      rdx,rdx
       je        short M02_L03
       lea       rbx,[rcx+rdx]
       cmp       rdx,10
       jbe       short M02_L05
       cmp       rdx,40
       jbe       short M02_L04
       cmp       rdx,400
       ja        near ptr M02_L09
       cmp       rdx,100
       jae       near ptr M02_L08
M02_L00:
       mov       rax,rdx
       shr       rax,6
M02_L01:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       dec       rax
       jne       short M02_L01
       and       rdx,3F
       cmp       rdx,10
       ja        short M02_L04
M02_L02:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx-10],xmm0
M02_L03:
       pop       rbx
       ret
M02_L04:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx],xmm0
       cmp       rdx,20
       jbe       short M02_L02
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+10],xmm0
       cmp       rdx,30
       jbe       short M02_L02
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+20],xmm0
       jmp       short M02_L02
M02_L05:
       test      dl,18
       je        short M02_L06
       xor       eax,eax
       mov       [rcx],rax
       mov       [rbx-8],rax
       jmp       short M02_L03
M02_L06:
       test      dl,4
       je        short M02_L07
       xor       edx,edx
       mov       [rcx],edx
       mov       [rbx-4],edx
       jmp       short M02_L03
M02_L07:
       mov       byte ptr [rcx],0
       test      dl,2
       je        short M02_L03
       mov       word ptr [rbx-2],0
       jmp       short M02_L03
M02_L08:
       mov       rax,rcx
       and       rax,3F
       neg       rax
       add       rax,40
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,rax
       sub       rdx,rax
       jmp       near ptr M02_L00
M02_L09:
       cmp       [rcx],cl
       pop       rbx
       jmp       qword ptr [7FFCF5F6D4D0]; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
; Total bytes of code 231
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       cmp       rdx,8
       jb        short M03_L01
M03_L00:
       xor       eax,eax
       mov       [rcx+rdx*8-8],rax
       mov       [rcx+rdx*8-10],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-20],rax
       mov       [rcx+rdx*8-28],rax
       mov       [rcx+rdx*8-30],rax
       mov       [rcx+rdx*8-38],rax
       mov       [rcx+rdx*8-40],rax
       add       rdx,0FFFFFFFFFFFFFFF8
       cmp       rdx,8
       jae       short M03_L00
M03_L01:
       cmp       rdx,4
       jae       short M03_L03
       cmp       rdx,2
       jae       short M03_L04
       test      rdx,rdx
       jne       short M03_L05
M03_L02:
       ret
M03_L03:
       xor       eax,eax
       mov       [rcx+10],rax
       mov       [rcx+18],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-10],rax
M03_L04:
       xor       eax,eax
       mov       [rcx+8],rax
       mov       [rcx+rdx*8-8],rax
M03_L05:
       xor       eax,eax
       mov       [rcx],rax
       jmp       short M03_L02
; Total bytes of code 114
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       [rbp-50],rsi
       cmp       [rsi],sil
       xor       ecx,ecx
       mov       [rbp-34],ecx
       mov       rcx,[rsi+10]
       mov       rdi,[rcx+10]
       xor       r14d,r14d
       test      rdi,rdi
       je        near ptr M00_L18
       cmp       dword ptr [rdi+8],0
       jle       near ptr M00_L18
M00_L00:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L02
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L03
M00_L01:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L04
M00_L02:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEE38]
       int       3
M00_L03:
       mov       rcx,r15
       call      qword ptr [7FFCF61A4000]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L01
M00_L04:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L00
M00_L05:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       mov       edi,[rcx+8]
       mov       rcx,[rsi+10]
       mov       r14,[rcx+10]
       mov       r15d,1
       cmp       edi,1
       jle       short M00_L12
       test      r14,r14
       je        short M00_L06
       cmp       [r14+8],edi
       jge       near ptr M00_L29
M00_L06:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       cmp       r15d,[r14+8]
       jae       short M00_L09
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L08
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L10
M00_L07:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L11
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEE38]
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L10:
       mov       rcx,r13
       call      qword ptr [7FFCF61A4000]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L07
M00_L11:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        near ptr M00_L35
       cmp       r15d,edi
       jl        short M00_L06
M00_L12:
       mov       rdi,[rsi+10]
       mov       rcx,[rdi+10]
       mov       r14d,[rcx+8]
       mov       rcx,[rdi+18]
       mov       rdx,[rdi+18]
       mov       edx,[rdx+8]
       test      rcx,rcx
       je        near ptr M00_L32
       lea       rax,[rcx+10]
       xor       r8d,r8d
       mov       r10,[rcx]
       cmp       dword ptr [r10+4],18
       jne       near ptr M00_L31
M00_L13:
       mov       r9d,r8d
       neg       r9d
       test      r8d,r8d
       jg        near ptr M00_L34
       test      r9d,r9d
       jl        near ptr M00_L34
       lea       r8d,[r9+rdx]
       cmp       r8d,[rcx+8]
       ja        near ptr M00_L34
       movzx     ecx,word ptr [r10]
       mov       r8d,r9d
       imul      r8,rcx
       add       r8,rax
       mov       edx,edx
       imul      rdx,rcx
       test      dword ptr [r10],1000000
       jne       near ptr M00_L30
       mov       rcx,r8
       call      qword ptr [7FFCF58D57E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
M00_L14:
       mov       rdi,[rdi+8]
       mov       ecx,[rdi+8]
       lea       rdx,[rdi+10]
       xor       eax,eax
       mov       r8,[rdi]
       cmp       dword ptr [r8+4],18
       jne       near ptr M00_L33
M00_L15:
       mov       r10d,eax
       neg       r10d
       test      eax,eax
       jg        near ptr M00_L34
       test      r10d,r10d
       jl        near ptr M00_L34
       lea       eax,[r10+rcx]
       cmp       eax,[rdi+8]
       ja        near ptr M00_L34
       movzx     eax,word ptr [r8]
       imul      r10,rax
       add       r10,rdx
       mov       edx,ecx
       imul      rdx,rax
       test      dword ptr [r8],1000000
       jne       short M00_L16
       mov       rcx,r10
       call      qword ptr [7FFCF58D57E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       jmp       short M00_L17
M00_L16:
       shr       rdx,3
       mov       rcx,r10
       call      qword ptr [7FFCF60048E8]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
M00_L17:
       mov       eax,[rdi+8]
       xor       edx,edx
       div       r14d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
       mov       [rsi+18],ecx
       jmp       near ptr M00_L36
M00_L18:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       cmp       r14d,[rdi+8]
       jae       short M00_L21
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L20
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L22
M00_L19:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L23
M00_L20:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEE38]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rcx,r15
       call      qword ptr [7FFCF61A4000]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L19
M00_L23:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L18
       jmp       near ptr M00_L05
M00_L24:
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L26
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L27
M00_L25:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L28
M00_L26:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEE38]
       int       3
M00_L27:
       mov       rcx,r13
       call      qword ptr [7FFCF61A4000]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L25
M00_L28:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        short M00_L35
       cmp       r15d,edi
       jge       near ptr M00_L12
M00_L29:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       jmp       short M00_L24
M00_L30:
       shr       rdx,3
       mov       rcx,r8
       call      qword ptr [7FFCF60048E8]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M00_L14
M00_L31:
       mov       r9d,[r10+4]
       add       r9d,0FFFFFFE8
       shr       r9d,3
       movsxd    r8,r9d
       mov       r8d,[rax+r8*4]
       shl       r9d,3
       movsxd    r9,r9d
       add       rax,r9
       jmp       near ptr M00_L13
M00_L32:
       mov       ecx,2
       call      qword ptr [7FFCF5AFC228]
       int       3
M00_L33:
       mov       r10d,[r8+4]
       add       r10d,0FFFFFFE8
       shr       r10d,3
       movsxd    rax,r10d
       mov       eax,[rdx+rax*4]
       shl       r10d,3
       movsxd    r10,r10d
       add       rdx,r10
       jmp       near ptr M00_L15
M00_L34:
       call      qword ptr [7FFCF61A7E70]
       int       3
M00_L35:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L36:
       xor       edi,edi
       cmp       dword ptr [rbp-34],0
       jle       short M00_L39
M00_L37:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L42
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L41
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       jne       short M00_L40
M00_L38:
       add       edi,1
       jo        short M00_L43
       cmp       edi,[rbp-34]
       jl        short M00_L37
M00_L39:
       mov       rcx,[rbx+2F0]
       mov       [rbp-48],rcx
       mov       rdi,[rbx+90]
       mov       rdx,[rbp-48]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rdi+8],rax
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L40:
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF60FEF40]
       jmp       short M00_L38
M00_L41:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEE38]
       int       3
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L43:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L44
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L45
       mov       [rbp-34],ecx
M00_L44:
       add       rsp,28
       ret
M00_L45:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L46
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L47
       mov       [rbp-34],ecx
M00_L46:
       add       rsp,28
       ret
M00_L47:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L48
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L49
       mov       [rbp-34],ecx
M00_L48:
       add       rsp,28
       ret
M00_L49:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L50
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L51
       mov       [rbp-34],ecx
M00_L50:
       add       rsp,28
       ret
M00_L51:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       edi,edi
       cmp       edi,[rbp-34]
       jge       short M00_L57
M00_L52:
       mov       rsi,[rbp-50]
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L55
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L54
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L53
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF60FEF40]
M00_L53:
       add       edi,1
       jo        short M00_L56
       cmp       edi,[rbp-34]
       jl        short M00_L52
       jmp       short M00_L57
M00_L54:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEE38]
       int       3
M00_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L56:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L57:
       add       rsp,28
       ret
; Total bytes of code 1262
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbx
       test      rdx,rdx
       je        short M02_L03
       lea       rbx,[rcx+rdx]
       cmp       rdx,10
       jbe       near ptr M02_L05
       cmp       rdx,40
       jbe       short M02_L04
       cmp       rdx,400
       ja        near ptr M02_L09
       cmp       rdx,100
       jae       near ptr M02_L08
M02_L00:
       mov       rax,rdx
       shr       rax,6
       nop       dword ptr [rax+rax]
M02_L01:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       dec       rax
       jne       short M02_L01
       and       rdx,3F
       cmp       rdx,10
       ja        short M02_L04
M02_L02:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx-10],xmm0
M02_L03:
       pop       rbx
       ret
M02_L04:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx],xmm0
       cmp       rdx,20
       jbe       short M02_L02
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+10],xmm0
       cmp       rdx,30
       jbe       short M02_L02
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+20],xmm0
       jmp       short M02_L02
M02_L05:
       test      dl,18
       je        short M02_L06
       xor       eax,eax
       mov       [rcx],rax
       mov       [rbx-8],rax
       jmp       short M02_L03
M02_L06:
       test      dl,4
       je        short M02_L07
       xor       edx,edx
       mov       [rcx],edx
       mov       [rbx-4],edx
       jmp       short M02_L03
M02_L07:
       mov       byte ptr [rcx],0
       test      dl,2
       je        short M02_L03
       mov       word ptr [rbx-2],0
       jmp       short M02_L03
M02_L08:
       mov       rax,rcx
       and       rax,3F
       neg       rax
       add       rax,40
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,rax
       sub       rdx,rax
       jmp       near ptr M02_L00
M02_L09:
       cmp       [rcx],cl
       pop       rbx
       jmp       qword ptr [7FFCF6005278]; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
; Total bytes of code 240
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       cmp       rdx,8
       jb        short M03_L01
M03_L00:
       xor       eax,eax
       mov       [rcx+rdx*8-8],rax
       mov       [rcx+rdx*8-10],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-20],rax
       mov       [rcx+rdx*8-28],rax
       mov       [rcx+rdx*8-30],rax
       mov       [rcx+rdx*8-38],rax
       mov       [rcx+rdx*8-40],rax
       add       rdx,0FFFFFFFFFFFFFFF8
       cmp       rdx,8
       jae       short M03_L00
M03_L01:
       cmp       rdx,4
       jae       short M03_L03
       cmp       rdx,2
       jae       short M03_L04
       test      rdx,rdx
       jne       short M03_L05
M03_L02:
       ret
M03_L03:
       xor       eax,eax
       mov       [rcx+10],rax
       mov       [rcx+18],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-10],rax
M03_L04:
       xor       eax,eax
       mov       [rcx+8],rax
       mov       [rcx+rdx*8-8],rax
M03_L05:
       xor       eax,eax
       mov       [rcx],rax
       jmp       short M03_L02
; Total bytes of code 114
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       [rbp-50],rsi
       cmp       [rsi],sil
       xor       ecx,ecx
       mov       [rbp-34],ecx
       mov       rcx,[rsi+10]
       mov       rdi,[rcx+10]
       xor       r14d,r14d
       test      rdi,rdi
       je        near ptr M00_L18
       cmp       dword ptr [rdi+8],0
       jle       near ptr M00_L18
M00_L00:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L02
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L03
M00_L01:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L04
M00_L02:
       xor       ecx,ecx
       call      qword ptr [7FFCF604F558]
       int       3
M00_L03:
       mov       rcx,r15
       call      qword ptr [7FFCF6145380]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L01
M00_L04:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L00
M00_L05:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       mov       edi,[rcx+8]
       mov       rcx,[rsi+10]
       mov       r14,[rcx+10]
       mov       r15d,1
       cmp       edi,1
       jle       short M00_L12
       test      r14,r14
       je        short M00_L06
       cmp       [r14+8],edi
       jge       near ptr M00_L29
M00_L06:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       cmp       r15d,[r14+8]
       jae       short M00_L09
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L08
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L10
M00_L07:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L11
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF604F558]
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L10:
       mov       rcx,r13
       call      qword ptr [7FFCF6145380]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L07
M00_L11:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        near ptr M00_L35
       cmp       r15d,edi
       jl        short M00_L06
M00_L12:
       mov       rdi,[rsi+10]
       mov       rcx,[rdi+10]
       mov       r14d,[rcx+8]
       mov       rcx,[rdi+18]
       mov       rdx,[rdi+18]
       mov       edx,[rdx+8]
       test      rcx,rcx
       je        near ptr M00_L32
       lea       rax,[rcx+10]
       xor       r8d,r8d
       mov       r10,[rcx]
       cmp       dword ptr [r10+4],18
       jne       near ptr M00_L31
M00_L13:
       mov       r9d,r8d
       neg       r9d
       test      r8d,r8d
       jg        near ptr M00_L34
       test      r9d,r9d
       jl        near ptr M00_L34
       lea       r8d,[r9+rdx]
       cmp       r8d,[rcx+8]
       ja        near ptr M00_L34
       movzx     ecx,word ptr [r10]
       mov       r8d,r9d
       imul      r8,rcx
       add       r8,rax
       mov       edx,edx
       imul      rdx,rcx
       test      dword ptr [r10],1000000
       jne       near ptr M00_L30
       mov       rcx,r8
       call      qword ptr [7FFCF59157E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
M00_L14:
       mov       rdi,[rdi+8]
       mov       ecx,[rdi+8]
       lea       rdx,[rdi+10]
       xor       eax,eax
       mov       r8,[rdi]
       cmp       dword ptr [r8+4],18
       jne       near ptr M00_L33
M00_L15:
       mov       r10d,eax
       neg       r10d
       test      eax,eax
       jg        near ptr M00_L34
       test      r10d,r10d
       jl        near ptr M00_L34
       lea       eax,[r10+rcx]
       cmp       eax,[rdi+8]
       ja        near ptr M00_L34
       movzx     eax,word ptr [r8]
       imul      r10,rax
       add       r10,rdx
       mov       edx,ecx
       imul      rdx,rax
       test      dword ptr [r8],1000000
       jne       short M00_L16
       mov       rcx,r10
       call      qword ptr [7FFCF59157E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       jmp       short M00_L17
M00_L16:
       shr       rdx,3
       mov       rcx,r10
       call      qword ptr [7FFCF6044948]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
M00_L17:
       mov       eax,[rdi+8]
       xor       edx,edx
       div       r14d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
       mov       [rsi+18],ecx
       jmp       near ptr M00_L36
M00_L18:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       cmp       r14d,[rdi+8]
       jae       short M00_L21
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L20
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L22
M00_L19:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L23
M00_L20:
       xor       ecx,ecx
       call      qword ptr [7FFCF604F558]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rcx,r15
       call      qword ptr [7FFCF6145380]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L19
M00_L23:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L18
       jmp       near ptr M00_L05
M00_L24:
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L26
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L27
M00_L25:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L28
M00_L26:
       xor       ecx,ecx
       call      qword ptr [7FFCF604F558]
       int       3
M00_L27:
       mov       rcx,r13
       call      qword ptr [7FFCF6145380]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L25
M00_L28:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        short M00_L35
       cmp       r15d,edi
       jge       near ptr M00_L12
M00_L29:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       jmp       short M00_L24
M00_L30:
       shr       rdx,3
       mov       rcx,r8
       call      qword ptr [7FFCF6044948]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M00_L14
M00_L31:
       mov       r9d,[r10+4]
       add       r9d,0FFFFFFE8
       shr       r9d,3
       movsxd    r8,r9d
       mov       r8d,[rax+r8*4]
       shl       r9d,3
       movsxd    r9,r9d
       add       rax,r9
       jmp       near ptr M00_L13
M00_L32:
       mov       ecx,2
       call      qword ptr [7FFCF5B3C228]
       int       3
M00_L33:
       mov       r10d,[r8+4]
       add       r10d,0FFFFFFE8
       shr       r10d,3
       movsxd    rax,r10d
       mov       eax,[rdx+rax*4]
       shl       r10d,3
       movsxd    r10,r10d
       add       rdx,r10
       jmp       near ptr M00_L15
M00_L34:
       call      qword ptr [7FFCF61DC738]
       int       3
M00_L35:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L36:
       xor       edi,edi
       cmp       dword ptr [rbp-34],0
       jle       short M00_L39
M00_L37:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L42
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L41
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       jne       short M00_L40
M00_L38:
       add       edi,1
       jo        short M00_L43
       cmp       edi,[rbp-34]
       jl        short M00_L37
M00_L39:
       mov       rcx,[rbx+2F0]
       mov       [rbp-48],rcx
       mov       rdi,[rbx+90]
       mov       rdx,[rbp-48]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rdi+8],rax
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L40:
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF604F660]
       jmp       short M00_L38
M00_L41:
       xor       ecx,ecx
       call      qword ptr [7FFCF604F558]
       int       3
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L43:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L44
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L45
       mov       [rbp-34],ecx
M00_L44:
       add       rsp,28
       ret
M00_L45:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L46
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L47
       mov       [rbp-34],ecx
M00_L46:
       add       rsp,28
       ret
M00_L47:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L48
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L49
       mov       [rbp-34],ecx
M00_L48:
       add       rsp,28
       ret
M00_L49:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L50
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L51
       mov       [rbp-34],ecx
M00_L50:
       add       rsp,28
       ret
M00_L51:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       edi,edi
       cmp       edi,[rbp-34]
       jge       short M00_L57
M00_L52:
       mov       rsi,[rbp-50]
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L55
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L54
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L53
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF604F660]
M00_L53:
       add       edi,1
       jo        short M00_L56
       cmp       edi,[rbp-34]
       jl        short M00_L52
       jmp       short M00_L57
M00_L54:
       xor       ecx,ecx
       call      qword ptr [7FFCF604F558]
       int       3
M00_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L56:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L57:
       add       rsp,28
       ret
; Total bytes of code 1262
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbx
       test      rdx,rdx
       je        short M02_L00
       lea       rbx,[rcx+rdx]
       cmp       rdx,10
       ja        short M02_L01
       test      dl,18
       jne       short M02_L05
       test      dl,4
       je        short M02_L06
       xor       edx,edx
       mov       [rcx],edx
       mov       [rbx-4],edx
M02_L00:
       pop       rbx
       ret
M02_L01:
       cmp       rdx,40
       jbe       short M02_L02
       cmp       rdx,400
       jbe       short M02_L07
       cmp       [rcx],cl
       pop       rbx
       jmp       qword ptr [7FFCF6046EC8]; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
M02_L02:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx],xmm0
       cmp       rdx,20
       jbe       short M02_L03
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+10],xmm0
       cmp       rdx,30
       ja        short M02_L04
M02_L03:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx-10],xmm0
       jmp       short M02_L00
M02_L04:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+20],xmm0
       jmp       short M02_L03
M02_L05:
       xor       edx,edx
       mov       [rcx],rdx
       mov       [rbx-8],rdx
       jmp       short M02_L00
M02_L06:
       mov       byte ptr [rcx],0
       test      dl,2
       je        short M02_L00
       mov       word ptr [rbx-2],0
       jmp       short M02_L00
M02_L07:
       cmp       rdx,100
       jb        short M02_L08
       mov       rax,rcx
       and       rax,3F
       neg       rax
       add       rax,40
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,rax
       sub       rdx,rax
M02_L08:
       mov       rax,rdx
       shr       rax,6
M02_L09:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       dec       rax
       jne       short M02_L09
       and       rdx,3F
       cmp       rdx,10
       ja        near ptr M02_L02
       jmp       near ptr M02_L03
; Total bytes of code 227
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       cmp       rdx,8
       jb        short M03_L01
M03_L00:
       xor       eax,eax
       mov       [rcx+rdx*8-8],rax
       mov       [rcx+rdx*8-10],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-20],rax
       mov       [rcx+rdx*8-28],rax
       mov       [rcx+rdx*8-30],rax
       mov       [rcx+rdx*8-38],rax
       mov       [rcx+rdx*8-40],rax
       add       rdx,0FFFFFFFFFFFFFFF8
       cmp       rdx,8
       jae       short M03_L00
M03_L01:
       cmp       rdx,4
       jae       short M03_L03
       cmp       rdx,2
       jae       short M03_L04
       test      rdx,rdx
       jne       short M03_L05
M03_L02:
       ret
M03_L03:
       xor       eax,eax
       mov       [rcx+10],rax
       mov       [rcx+18],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-10],rax
M03_L04:
       xor       eax,eax
       mov       [rcx+8],rax
       mov       [rcx+rdx*8-8],rax
M03_L05:
       xor       eax,eax
       mov       [rcx],rax
       jmp       short M03_L02
; Total bytes of code 114
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Clear()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       [rbp-50],rsi
       cmp       [rsi],sil
       xor       ecx,ecx
       mov       [rbp-34],ecx
       mov       rcx,[rsi+10]
       mov       rdi,[rcx+10]
       xor       r14d,r14d
       test      rdi,rdi
       je        near ptr M00_L18
       cmp       dword ptr [rdi+8],0
       jle       near ptr M00_L18
M00_L00:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L02
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L03
M00_L01:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L04
M00_L02:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF6598]
       int       3
M00_L03:
       mov       rcx,r15
       call      qword ptr [7FFCF5FFC078]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L01
M00_L04:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L00
M00_L05:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       mov       edi,[rcx+8]
       mov       rcx,[rsi+10]
       mov       r14,[rcx+10]
       mov       r15d,1
       cmp       edi,1
       jle       short M00_L12
       test      r14,r14
       je        short M00_L06
       cmp       [r14+8],edi
       jge       near ptr M00_L29
M00_L06:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       cmp       r15d,[r14+8]
       jae       short M00_L09
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L08
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L10
M00_L07:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L11
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF6598]
       int       3
M00_L09:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L10:
       mov       rcx,r13
       call      qword ptr [7FFCF5FFC078]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L07
M00_L11:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        near ptr M00_L35
       cmp       r15d,edi
       jl        short M00_L06
M00_L12:
       mov       rdi,[rsi+10]
       mov       rcx,[rdi+10]
       mov       r14d,[rcx+8]
       mov       rcx,[rdi+18]
       mov       rdx,[rdi+18]
       mov       edx,[rdx+8]
       test      rcx,rcx
       je        near ptr M00_L32
       lea       rax,[rcx+10]
       xor       r8d,r8d
       mov       r10,[rcx]
       cmp       dword ptr [r10+4],18
       jne       near ptr M00_L31
M00_L13:
       mov       r9d,r8d
       neg       r9d
       test      r8d,r8d
       jg        near ptr M00_L34
       test      r9d,r9d
       jl        near ptr M00_L34
       lea       r8d,[r9+rdx]
       cmp       r8d,[rcx+8]
       ja        near ptr M00_L34
       movzx     ecx,word ptr [r10]
       mov       r8d,r9d
       imul      r8,rcx
       add       r8,rax
       mov       edx,edx
       imul      rdx,rcx
       test      dword ptr [r10],1000000
       jne       near ptr M00_L30
       mov       rcx,r8
       call      qword ptr [7FFCF58E57E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
M00_L14:
       mov       rdi,[rdi+8]
       mov       ecx,[rdi+8]
       lea       rdx,[rdi+10]
       xor       eax,eax
       mov       r8,[rdi]
       cmp       dword ptr [r8+4],18
       jne       near ptr M00_L33
M00_L15:
       mov       r10d,eax
       neg       r10d
       test      eax,eax
       jg        near ptr M00_L34
       test      r10d,r10d
       jl        near ptr M00_L34
       lea       eax,[r10+rcx]
       cmp       eax,[rdi+8]
       ja        near ptr M00_L34
       movzx     eax,word ptr [r8]
       imul      r10,rax
       add       r10,rdx
       mov       edx,ecx
       imul      rdx,rax
       test      dword ptr [r8],1000000
       jne       short M00_L16
       mov       rcx,r10
       call      qword ptr [7FFCF58E57E8]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       jmp       short M00_L17
M00_L16:
       shr       rdx,3
       mov       rcx,r10
       call      qword ptr [7FFCF5F2FFC0]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
M00_L17:
       mov       eax,[rdi+8]
       xor       edx,edx
       div       r14d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
       mov       [rsi+18],ecx
       jmp       near ptr M00_L36
M00_L18:
       xor       ecx,ecx
       mov       [rbp-38],ecx
       cmp       r14d,[rdi+8]
       jae       short M00_L21
       mov       ecx,r14d
       mov       r15,[rdi+rcx*8+10]
       test      r15,r15
       je        short M00_L20
       mov       rcx,r15
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L22
M00_L19:
       mov       dword ptr [rbp-38],1
       jmp       short M00_L23
M00_L20:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF6598]
       int       3
M00_L21:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L22:
       mov       rcx,r15
       call      qword ptr [7FFCF5FFC078]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L19
M00_L23:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r14d,1
       jo        near ptr M00_L35
       test      r14d,r14d
       jle       short M00_L18
       jmp       near ptr M00_L05
M00_L24:
       mov       ecx,r15d
       mov       r13,[r14+rcx*8+10]
       test      r13,r13
       je        short M00_L26
       mov       rcx,r13
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L27
M00_L25:
       mov       dword ptr [rbp-3C],1
       jmp       short M00_L28
M00_L26:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF6598]
       int       3
M00_L27:
       mov       rcx,r13
       call      qword ptr [7FFCF5FFC078]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L25
M00_L28:
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        near ptr M00_L35
       mov       [rbp-34],ecx
       add       r15d,1
       jo        short M00_L35
       cmp       r15d,edi
       jge       near ptr M00_L12
M00_L29:
       xor       ecx,ecx
       mov       [rbp-3C],ecx
       jmp       short M00_L24
M00_L30:
       shr       rdx,3
       mov       rcx,r8
       call      qword ptr [7FFCF5F2FFC0]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M00_L14
M00_L31:
       mov       r9d,[r10+4]
       add       r9d,0FFFFFFE8
       shr       r9d,3
       movsxd    r8,r9d
       mov       r8d,[rax+r8*4]
       shl       r9d,3
       movsxd    r9,r9d
       add       rax,r9
       jmp       near ptr M00_L13
M00_L32:
       mov       ecx,2
       call      qword ptr [7FFCF5B0C228]
       int       3
M00_L33:
       mov       r10d,[r8+4]
       add       r10d,0FFFFFFE8
       shr       r10d,3
       movsxd    rax,r10d
       mov       eax,[rdx+rax*4]
       shl       r10d,3
       movsxd    r10,r10d
       add       rdx,r10
       jmp       near ptr M00_L15
M00_L34:
       call      qword ptr [7FFCF624C768]
       int       3
M00_L35:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L36:
       xor       edi,edi
       cmp       dword ptr [rbp-34],0
       jle       short M00_L39
M00_L37:
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L42
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L41
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       jne       short M00_L40
M00_L38:
       add       edi,1
       jo        short M00_L43
       cmp       edi,[rbp-34]
       jl        short M00_L37
M00_L39:
       mov       rcx,[rbx+2F0]
       mov       [rbp-48],rcx
       mov       rdi,[rbx+90]
       mov       rdx,[rbp-48]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rdi+8],rax
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L40:
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF5FF6760]
       jmp       short M00_L38
M00_L41:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF6598]
       int       3
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L43:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L44
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L45
       mov       [rbp-34],ecx
M00_L44:
       add       rsp,28
       ret
M00_L45:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L46
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L47
       mov       [rbp-34],ecx
M00_L46:
       add       rsp,28
       ret
M00_L47:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-38],0
       je        short M00_L48
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L49
       mov       [rbp-34],ecx
M00_L48:
       add       rsp,28
       ret
M00_L49:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L50
       mov       ecx,[rbp-34]
       add       ecx,1
       jo        short M00_L51
       mov       [rbp-34],ecx
M00_L50:
       add       rsp,28
       ret
M00_L51:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       edi,edi
       cmp       edi,[rbp-34]
       jge       short M00_L57
M00_L52:
       mov       rsi,[rbp-50]
       mov       rcx,[rsi+10]
       mov       rcx,[rcx+10]
       cmp       edi,[rcx+8]
       jae       short M00_L55
       mov       eax,edi
       mov       r14,[rcx+rax*8+10]
       test      r14,r14
       je        short M00_L54
       mov       rcx,r14
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L53
       mov       ecx,eax
       mov       rdx,r14
       call      qword ptr [7FFCF5FF6760]
M00_L53:
       add       edi,1
       jo        short M00_L56
       cmp       edi,[rbp-34]
       jl        short M00_L52
       jmp       short M00_L57
M00_L54:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FF6598]
       int       3
M00_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L56:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L57:
       add       rsp,28
       ret
; Total bytes of code 1262
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbx
       test      rdx,rdx
       je        short M02_L03
       lea       rbx,[rcx+rdx]
       cmp       rdx,10
       jbe       near ptr M02_L05
       cmp       rdx,40
       jbe       short M02_L04
       cmp       rdx,400
       ja        near ptr M02_L09
       cmp       rdx,100
       jae       near ptr M02_L08
M02_L00:
       mov       rax,rdx
       shr       rax,6
       nop       dword ptr [rax+rax]
M02_L01:
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       dec       rax
       jne       short M02_L01
       and       rdx,3F
       cmp       rdx,10
       ja        short M02_L04
M02_L02:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx-10],xmm0
M02_L03:
       pop       rbx
       ret
M02_L04:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx],xmm0
       cmp       rdx,20
       jbe       short M02_L02
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+10],xmm0
       cmp       rdx,30
       jbe       short M02_L02
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rcx+20],xmm0
       jmp       short M02_L02
M02_L05:
       test      dl,18
       je        short M02_L06
       xor       eax,eax
       mov       [rcx],rax
       mov       [rbx-8],rax
       jmp       short M02_L03
M02_L06:
       test      dl,4
       je        short M02_L07
       xor       eax,eax
       mov       [rcx],eax
       mov       [rbx-4],eax
       jmp       short M02_L03
M02_L07:
       mov       byte ptr [rcx],0
       test      dl,2
       je        short M02_L03
       mov       word ptr [rbx-2],0
       jmp       short M02_L03
M02_L08:
       mov       rax,rcx
       and       rax,3F
       neg       rax
       add       rax,40
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,rax
       sub       rdx,rax
       jmp       near ptr M02_L00
M02_L09:
       cmp       [rcx],cl
       pop       rbx
       jmp       qword ptr [7FFCF5FF7420]; System.Buffer.ZeroMemoryInternal(Byte ByRef, UIntPtr)
; Total bytes of code 240
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       cmp       rdx,8
       jb        short M03_L01
M03_L00:
       xor       eax,eax
       mov       [rcx+rdx*8-8],rax
       mov       [rcx+rdx*8-10],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-20],rax
       mov       [rcx+rdx*8-28],rax
       mov       [rcx+rdx*8-30],rax
       mov       [rcx+rdx*8-38],rax
       mov       [rcx+rdx*8-40],rax
       add       rdx,0FFFFFFFFFFFFFFF8
       cmp       rdx,8
       jae       short M03_L00
M03_L01:
       cmp       rdx,4
       jae       short M03_L03
       cmp       rdx,2
       jae       short M03_L04
       test      rdx,rdx
       jne       short M03_L05
M03_L02:
       ret
M03_L03:
       xor       eax,eax
       mov       [rcx+10],rax
       mov       [rcx+18],rax
       mov       [rcx+rdx*8-18],rax
       mov       [rcx+rdx*8-10],rax
M03_L04:
       xor       eax,eax
       mov       [rcx+8],rax
       mov       [rcx+rdx*8-8],rax
M03_L05:
       xor       eax,eax
       mov       [rcx],rax
       jmp       short M03_L02
; Total bytes of code 114
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF61071E0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D14BB0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Remove(System.__Canon)
       mov       [rbp-14],eax
       mov       edx,[rbp-14]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF61071C8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 92
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Remove(System.__Canon)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		return item is null ? false : this.TryRemove(item);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       qword ptr [rbp+18],0
       je        short M02_L00
       mov       rcx,[rbp+10]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFCF6107210]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryRemove(System.__Canon)
       nop
       add       rsp,20
       pop       rbp
       ret
M02_L00:
       xor       eax,eax
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 54
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6107258]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107228]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF5FCF390]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D04BB0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Remove(System.__Canon)
       mov       [rbp-14],eax
       mov       edx,[rbp-14]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF5FCF378]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 92
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Remove(System.__Canon)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		return item is null ? false : this.TryRemove(item);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       cmp       qword ptr [rbp+18],0
       je        short M02_L00
       mov       rcx,[rbp+10]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFCF5FCF3C0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryRemove(System.__Canon)
       nop
       add       rsp,20
       pop       rbp
       ret
M02_L00:
       xor       eax,eax
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 54
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF5FCF408]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5FCF3D8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF61070F0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D14BB0]; Precode of DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Remove(System.__Canon)
       mov       [rbp-14],eax
       mov       edx,[rbp-14]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF61070D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 92
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6107168]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107138]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       sub       rsp,40
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+2F0]
       mov       [rbp-8],rax
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF5FCF408]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       mov       [rbp-10],rax
       mov       rdx,[rbp-10]
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D04BB0]; Precode of DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].Remove(System.__Canon)
       mov       [rbp-14],eax
       mov       edx,[rbp-14]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF5FCF3F0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 92
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
       push      rbp
       mov       rbp,rsp
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+50]
       pop       rbp
       ret
; Total bytes of code 18
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF5FCF480]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5FCF450]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       test      rdx,rdx
       je        near ptr M00_L27
       xor       eax,eax
       mov       [rbp-2C],eax
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,1C334C00068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,0A3891204
       mov       ebx,61E401FA
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L28
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF610EC10]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF610FF78]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5831528
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       ebx,ebx
M00_L15:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jb        short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5831520
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF610ED18]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L29
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L29
       nop
       mov       ebx,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       xor       ebx,ebx
       jmp       near ptr M00_L15
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L29:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L30
       cmp       qword ptr [rbp-50],0
       je        short M00_L31
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L30
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF610ED18]
M00_L30:
       nop
       add       rsp,28
       ret
M00_L31:
       xor       ecx,ecx
       call      qword ptr [7FFCF610EC10]
       int       3
; Total bytes of code 987
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       test      rdx,rdx
       je        near ptr M00_L27
       xor       eax,eax
       mov       [rbp-2C],eax
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,1AFE0400068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,3F1DE78F
       mov       ebx,634B4C1D
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L28
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF611EDD8]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF611FD80]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5841358
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       ebx,ebx
M00_L15:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jb        short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5841350
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF611EEE0]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L29
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L29
       nop
       mov       ebx,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       xor       ebx,ebx
       jmp       near ptr M00_L15
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L29:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L30
       cmp       qword ptr [rbp-50],0
       je        short M00_L31
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L30
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF611EEE0]
M00_L30:
       nop
       add       rsp,28
       ret
M00_L31:
       xor       ecx,ecx
       call      qword ptr [7FFCF611EDD8]
       int       3
; Total bytes of code 987
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       test      rdx,rdx
       je        near ptr M00_L27
       xor       eax,eax
       mov       [rbp-2C],eax
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,1AE1B000068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,0B072E283
       mov       ebx,7D8FB4E8
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L28
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF60270F0]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF6124570]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5841640
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       ebx,ebx
M00_L15:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jb        short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5841638
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF60271F8]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L29
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L29
       nop
       mov       ebx,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       xor       ebx,ebx
       jmp       near ptr M00_L15
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L29:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L30
       cmp       qword ptr [rbp-50],0
       je        short M00_L31
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L30
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF60271F8]
M00_L30:
       nop
       add       rsp,28
       ret
M00_L31:
       xor       ecx,ecx
       call      qword ptr [7FFCF60270F0]
       int       3
; Total bytes of code 987
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.Remove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       test      rdx,rdx
       je        near ptr M00_L27
       xor       eax,eax
       mov       [rbp-2C],eax
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,20924000068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,617FDA37
       mov       ebx,2F862206
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L28
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF60270D8]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF602C5E8]
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5841650
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       ebx,ebx
M00_L15:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],bl
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jae       short M00_L18
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       jmp       short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5841648
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF60271E0]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L29
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L29
       nop
       mov       ebx,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       xor       ebx,ebx
       jmp       near ptr M00_L15
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L29:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L30
       cmp       qword ptr [rbp-50],0
       je        short M00_L31
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L30
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF60271E0]
M00_L30:
       nop
       add       rsp,28
       ret
M00_L31:
       xor       ecx,ecx
       call      qword ptr [7FFCF60270D8]
       int       3
; Total bytes of code 989
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       sub       rsp,0B0
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-68],3E8
       mov       rax,[rbp+10]
       mov       rcx,[rax+2E8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D37230]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       [rbp-40],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFCF6154830
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF6154838
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,7FFCF5850A60
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       mov       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6127090]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       mov       [rbp-74],eax
       mov       edx,[rbp-74]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6127078]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
M00_L01:
       mov       eax,[rbp-68]
       dec       eax
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0
       jg        short M00_L02
       lea       rcx,[rbp-68]
       mov       edx,27
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-40]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       rdx,7FFCF6154940
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       r11,7FFCF5850A58
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFCF6154B5C
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0B0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L04
       mov       rcx,7FFCF6154A48
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       mov       rdx,7FFCF6154A50
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-60]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       r11,7FFCF5850A68
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFCF6154B58
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 413
```
```assembly
; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,[rbx]
       mov       rcx,rsi
       call      qword ptr [7FFD433CDB38]
       mov       rcx,[rbx+8]
       mov       r11,rax
       call      qword ptr [rax]
       test      eax,eax
       je        short M01_L00
       mov       rcx,rsi
       call      qword ptr [7FFD433CDB60]
       mov       rcx,[rbx+8]
       mov       r11,rax
       cmp       [rcx],ecx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M01_L00:
       mov       rcx,rsi
       call      qword ptr [7FFD433CBC88]
       mov       rcx,rax
       call      qword ptr [7FFD433C90A0]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rax]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 94
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       push      rbp
       sub       rsp,70
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		item = item.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-10],rax
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-30],rax
       mov       rax,[rbp-30]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+30]
       mov       [rbp-38],rax
       cmp       qword ptr [rbp-38],0
       je        short M02_L00
       mov       rax,[rbp-38]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp-30]
       mov       rdx,7FFCF61056E0
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rax,2385E75BC58
       mov       [rsp+20],rax
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+18]
       mov       r8,[rbp-10]
       mov       r9,2385E750008
       call      qword ptr [7FFCF5B2E2C8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 		return this.AddInternal(item, this._comparer.GetHashCode(item), acquireLock: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-40],rax
       mov       rax,[rbp-40]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+38]
       mov       [rbp-48],rax
       cmp       qword ptr [rbp-48],0
       je        short M02_L02
       mov       rax,[rbp-48]
       mov       [rbp-20],rax
       jmp       short M02_L03
M02_L02:
       mov       rcx,[rbp-40]
       mov       rdx,7FFCF6105700
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-20],rax
M02_L03:
       mov       rax,[rbp+10]
       mov       rcx,[rax+8]
       mov       r11,[rbp-20]
       mov       rdx,[rbp+18]
       mov       rax,[rbp-20]
       call      qword ptr [rax]
       mov       [rbp-24],eax
       mov       r8d,[rbp-24]
       mov       rdx,[rbp+18]
       mov       rcx,[rbp+10]
       mov       r9d,1
       call      qword ptr [7FFCF603F708]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].AddInternal(System.__Canon, Int32, Boolean)
       nop
       add       rsp,70
       pop       rbp
       ret
; Total bytes of code 279
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6127318]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61272E8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       sub       rsp,0B0
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-68],3E8
       mov       rax,[rbp+10]
       mov       rcx,[rax+2E8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D07230]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       [rbp-40],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFCF61249B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF61249B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,7FFCF5820A60
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       mov       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF60F71B0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       mov       [rbp-74],eax
       mov       edx,[rbp-74]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F7198]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
M00_L01:
       mov       eax,[rbp-68]
       dec       eax
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0
       jg        short M00_L02
       lea       rcx,[rbp-68]
       mov       edx,27
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-40]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       rdx,7FFCF6124AC0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       r11,7FFCF5820A58
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFCF6124CDC
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0B0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L04
       mov       rcx,7FFCF6124BC8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       mov       rdx,7FFCF6124BD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-60]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       r11,7FFCF5820A68
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFCF6124CD8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 413
```
```assembly
; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,[rbx]
       mov       rcx,rsi
       call      qword ptr [7FFD433CDB38]
       mov       rcx,[rbx+8]
       mov       r11,rax
       call      qword ptr [rax]
       test      eax,eax
       je        short M01_L00
       mov       rcx,rsi
       call      qword ptr [7FFD433CDB60]
       mov       rcx,[rbx+8]
       mov       r11,rax
       cmp       [rcx],ecx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M01_L00:
       mov       rcx,rsi
       call      qword ptr [7FFD433CBC88]
       mov       rcx,rax
       call      qword ptr [7FFD433C90A0]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rax]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 94
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       push      rbp
       sub       rsp,70
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
; 		item = item.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-10],rax
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-30],rax
       mov       rax,[rbp-30]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+30]
       mov       [rbp-38],rax
       cmp       qword ptr [rbp-38],0
       je        short M02_L00
       mov       rax,[rbp-38]
       mov       [rbp-18],rax
       jmp       short M02_L01
M02_L00:
       mov       rcx,[rbp-30]
       mov       rdx,7FFCF60D56E0
       call      qword ptr [7FFCF58DC5E8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-18],rax
M02_L01:
       mov       rax,225BF0DBC58
       mov       [rsp+20],rax
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+18]
       mov       r8,[rbp-10]
       mov       r9,225BF0D0008
       call      qword ptr [7FFCF5AFE2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
; 		return this.AddInternal(item, this._comparer.GetHashCode(item), acquireLock: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-40],rax
       mov       rax,[rbp-40]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+38]
       mov       [rbp-48],rax
       cmp       qword ptr [rbp-48],0
       je        short M02_L02
       mov       rax,[rbp-48]
       mov       [rbp-20],rax
       jmp       short M02_L03
M02_L02:
       mov       rcx,[rbp-40]
       mov       rdx,7FFCF60D5700
       call      qword ptr [7FFCF58DC5E8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-20],rax
M02_L03:
       mov       rax,[rbp+10]
       mov       rcx,[rax+8]
       mov       r11,[rbp-20]
       mov       rdx,[rbp+18]
       mov       rax,[rbp-20]
       call      qword ptr [rax]
       mov       [rbp-24],eax
       mov       r8d,[rbp-24]
       mov       rdx,[rbp+18]
       mov       rcx,[rbp+10]
       mov       r9d,1
       call      qword ptr [7FFCF600F738]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].AddInternal(System.__Canon, Int32, Boolean)
       nop
       add       rsp,70
       pop       rbp
       ret
; Total bytes of code 279
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF60F7438]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF60F7408]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       sub       rsp,0B0
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-68],3E8
       mov       rax,[rbp+10]
       mov       rcx,[rax+2E8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D17230]; Precode of System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       [rbp-40],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFCF61349B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF61349B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,7FFCF5830F98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       mov       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61071B0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       mov       [rbp-74],eax
       mov       edx,[rbp-74]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6107198]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
M00_L01:
       mov       eax,[rbp-68]
       dec       eax
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0
       jg        short M00_L02
       lea       rcx,[rbp-68]
       mov       edx,27
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-40]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       rdx,7FFCF6134AC0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       r11,7FFCF5830F90
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFCF6134CDC
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0B0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L04
       mov       rcx,7FFCF6134BC8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       mov       rdx,7FFCF6134BD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-60]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       r11,7FFCF5830FA0
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFCF6134CD8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 413
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
; 		item = item.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return this.AddInternal(item, this._comparer.GetHashCode(item), acquireLock: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,80
       lea       rbp,[rsp+80]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       xor       eax,eax
       mov       [rbp-10],rax
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-40],rax
       mov       rax,[rbp-40]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+30]
       mov       [rbp-48],rax
       cmp       qword ptr [rbp-48],0
       je        short M01_L00
       mov       rax,[rbp-48]
       mov       [rbp-18],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,[rbp-40]
       mov       rdx,7FFCF60E56E0
       call      qword ptr [7FFCF58EC5E8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-18],rax
M01_L01:
       mov       rax,234E56EBC58
       mov       [rsp+20],rax
       mov       rcx,[rbp-18]
       mov       rdx,[rbp+18]
       mov       r8,[rbp-10]
       mov       r9,234E56E0008
       call      qword ptr [7FFCF5B0E2F8]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+38]
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       je        short M01_L02
       mov       rax,[rbp-58]
       mov       [rbp-20],rax
       jmp       short M01_L03
M01_L02:
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF60E5700
       call      qword ptr [7FFCF58EC5E8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-20],rax
M01_L03:
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       mov       [rbp-28],rax
       mov       rcx,[rbp-28]
       mov       rdx,7FFCF6240820
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-28]
       mov       [rbp-30],rax
       mov       rcx,[rbp-30]
       mov       r11,[rbp-20]
       mov       rdx,[rbp+18]
       mov       rax,[rbp-20]
       call      qword ptr [rax]
       mov       [rbp-34],eax
       mov       r8d,[rbp-34]
       mov       rdx,[rbp+18]
       mov       rcx,[rbp+10]
       mov       r9d,1
       call      qword ptr [7FFCF601F738]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].AddInternal(System.__Canon, Int32, Boolean)
       nop
       add       rsp,80
       pop       rbp
       ret
; Total bytes of code 332
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF6107438]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF6107408]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       sub       rsp,0B0
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-68],3E8
       mov       rax,[rbp+10]
       mov       rcx,[rax+2E8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D37230]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       [rbp-40],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFCF61549B0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF61549B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,7FFCF5850F98
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       mov       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF61271E0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       mov       [rbp-74],eax
       mov       edx,[rbp-74]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF61271C8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
M00_L01:
       mov       eax,[rbp-68]
       dec       eax
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0
       jg        short M00_L02
       lea       rcx,[rbp-68]
       mov       edx,27
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-40]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       rdx,7FFCF6154AC0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       r11,7FFCF5850F90
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFCF6154CDC
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0B0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L04
       mov       rcx,7FFCF6154BC8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       mov       rdx,7FFCF6154BD0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-60]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       r11,7FFCF5850FA0
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFCF6154CD8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 413
```
```assembly
; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,[rbx]
       mov       rcx,rsi
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdi,[rdx+40]
       test      rdi,rdi
       je        short M01_L02
M01_L00:
       mov       rbp,[rbx+8]
       mov       rcx,rbp
       mov       rdx,7FFCF62622D0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,rbp
       mov       r11,rdi
       call      qword ptr [rdi]
       test      eax,eax
       je        short M01_L04
       mov       rcx,7FFCF62623D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rdi,[rcx+50]
       test      rdi,rdi
       je        short M01_L03
M01_L01:
       mov       rsi,[rbx+8]
       mov       rcx,rsi
       mov       rdx,7FFCF62623E0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,rsi
       mov       r11,rdi
       cmp       [rcx],ecx
       mov       rax,rdi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M01_L02:
       mov       rdx,7FFCF6271F08
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdi,rax
       jmp       near ptr M01_L00
M01_L03:
       mov       rcx,rsi
       mov       rdx,7FFCF6272040
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdi,rax
       jmp       short M01_L01
M01_L04:
       mov       rcx,7FFCF62624E8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rsi+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+48]
       test      rcx,rcx
       je        short M01_L06
M01_L05:
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rax]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M01_L06:
       mov       rcx,rsi
       mov       rdx,7FFCF6272030
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L05
; Total bytes of code 267
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
; 		item = item.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return this.AddInternal(item, this._comparer.GetHashCode(item), acquireLock: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-88],rax
       mov       [rbp-60],rax
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       rbx,rdx
       cmp       [rcx],ecx
       test      rbx,rbx
       je        near ptr M02_L72
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r11,[rax+38]
       test      r11,r11
       je        near ptr M02_L69
M02_L00:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M02_L75
       mov       rsi,[rbx+28]
       test      rsi,rsi
       je        near ptr M02_L73
       mov       ecx,4
       call      qword ptr [7FFCF603F7B0]; System.StringComparer.FromComparison(System.StringComparison)
       mov       rdx,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],rdx
       jne       near ptr M02_L74
       mov       edx,[rsi+8]
       add       edx,edx
       lea       rcx,[rsi+0C]
       mov       r8d,0F790FF8A
       mov       r9d,543CEF4A
       call      qword ptr [7FFCF5D2E268]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
M02_L01:
       mov       [rbp-88],rbx
       mov       [rbp-44],eax
M02_L02:
       mov       rcx,[rbp+10]
       mov       rbx,[rcx+10]
       mov       rax,[rbx+8]
       mov       r8d,[rax+8]
       mov       r10,[rbx+10]
       mov       r9d,[r10+8]
       mov       eax,[rbp-44]
       and       eax,7FFFFFFF
       cdq
       idiv      r8d
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r9d
       mov       edi,edx
       cmp       edi,[r10+8]
       jae       near ptr M02_L79
       mov       eax,edi
       mov       rax,[r10+rax*8+10]
       mov       [rbp-90],rax
       xor       eax,eax
       mov       [rbp-48],eax
       cmp       qword ptr [rbp-90],0
       je        near ptr M02_L10
       mov       rcx,[rbp-90]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M02_L11
M02_L03:
       mov       dword ptr [rbp-48],1
       mov       rcx,[rbp+10]
       cmp       rbx,[rcx+10]
       jne       near ptr M02_L77
       mov       r14d,[rbp-44]
       mov       rdx,[rbx+8]
       cmp       esi,[rdx+8]
       jae       near ptr M02_L15
       mov       eax,esi
       mov       r15,[rdx+rax*8+10]
       test      r15,r15
       je        short M02_L06
M02_L04:
       cmp       r14d,[r15+18]
       je        near ptr M02_L12
M02_L05:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M02_L04
M02_L06:
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r12,[rax+40]
       test      r12,r12
       je        near ptr M02_L09
M02_L07:
       mov       r15,r12
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,r15
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r15,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M02_L15
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r13+8]
       mov       rdx,[rbp-88]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r13+18],r14d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r15
       mov       rdx,r13
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M02_L15
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M02_L16
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M02_L15
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       rax,[rbp+10]
       cmp       ecx,[rax+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M02_L08:
       movzx     esi,r13b
       jmp       near ptr M02_L17
M02_L09:
       mov       rcx,rdx
       mov       rdx,7FFCF6105878
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r12,rax
       jmp       near ptr M02_L07
M02_L10:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L11:
       mov       rcx,[rbp-90]
       call      qword ptr [7FFCF612FDF8]
       jmp       near ptr M02_L03
       nop       dword ptr [rax]
M02_L12:
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r11,[rax+48]
       test      r11,r11
       je        short M02_L13
       jmp       short M02_L14
M02_L13:
       mov       rcx,rdx
       mov       rdx,7FFCF6105B30
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M02_L14:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-88]
       call      qword ptr [r11]
       test      eax,eax
       mov       rcx,[rbp+10]
       je        near ptr M02_L05
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       near ptr M02_L08
M02_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L16:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L17:
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M02_L76
M02_L18:
       test      esi,esi
       je        near ptr M02_L67
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M02_L48
       cmp       dword ptr [rsi+8],0
       jle       near ptr M02_L48
       jmp       short M02_L20
M02_L19:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M02_L64
       mov       [rbp-4C],ecx
       add       edi,1
       jo        near ptr M02_L64
       test      edi,edi
       jg        short M02_L24
M02_L20:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M02_L21
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M02_L22
       jmp       short M02_L23
M02_L21:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L22:
       mov       dword ptr [rbp-54],1
       jmp       short M02_L19
M02_L23:
       mov       rcx,r14
       call      qword ptr [7FFCF612FDF8]
       jmp       short M02_L22
M02_L24:
       mov       rax,[rbp+10]
       cmp       rbx,[rax+10]
       jne       near ptr M02_L66
       xor       edx,edx
       xor       ecx,ecx
       mov       r9,[rbx+18]
       cmp       dword ptr [r9+8],0
       je        short M02_L26
M02_L25:
       mov       r9,[rbx+18]
       cmp       ecx,[r9+8]
       jae       near ptr M02_L63
       movsxd    r9,dword ptr [r9+rcx*4+10]
       add       rdx,r9
       jo        near ptr M02_L64
       add       ecx,1
       jo        near ptr M02_L64
       mov       r9,[rbx+18]
       mov       r9d,[r9+8]
       movsxd    r8,ecx
       cmp       r9,r8
       jg        short M02_L25
M02_L26:
       mov       rcx,[rbx+8]
       mov       r9d,[rcx+8]
       shr       r9,2
       cmp       r9,rdx
       jg        near ptr M02_L60
       mov       edx,[rcx+8]
       mov       rcx,[rax]
       lea       r9,[rbp-60]
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF61273C0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M02_L61
       mov       esi,[rbp-60]
       xor       edi,edi
M02_L27:
       mov       [rbp-50],edi
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M02_L33
       test      r13,r13
       je        near ptr M02_L54
       cmp       [r13+8],r14d
       jl        near ptr M02_L54
       jmp       short M02_L29
M02_L28:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M02_L64
       mov       [rbp-4C],ecx
       add       r12d,1
       jo        near ptr M02_L64
       cmp       r12d,r14d
       jge       short M02_L33
M02_L29:
       xor       ecx,ecx
       mov       [rbp-64],ecx
       mov       ecx,r12d
       mov       rdx,[r13+rcx*8+10]
       test      rdx,rdx
       je        short M02_L30
       mov       [rbp-0A0],rdx
       mov       rcx,rdx
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M02_L31
       jmp       short M02_L32
M02_L30:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L31:
       mov       dword ptr [rbp-64],1
       jmp       short M02_L28
M02_L32:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF612FDF8]
       jmp       short M02_L31
M02_L33:
       mov       rax,[rbp+10]
       cmp       byte ptr [rax+1C],0
       je        near ptr M02_L62
       mov       r14,[rbx+10]
       cmp       dword ptr [r14+8],400
       jge       near ptr M02_L62
       mov       edx,[r14+8]
       imul      rdx,2
       jo        near ptr M02_L64
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       mov       ecx,[r14+8]
       mov       [rsp+20],ecx
       mov       rcx,r14
       mov       r8,r13
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5E5DE48]; System.Array.Copy(System.Array, Int32, System.Array, Int32, Int32)
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r12d,[r13+8]
       cmp       r12,r14
       jle       short M02_L35
M02_L34:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r14,r12
       jae       near ptr M02_L63
       lea       rcx,[r13+r14*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r14,1
       jo        near ptr M02_L64
       cmp       r12,r14
       jg        short M02_L34
M02_L35:
       mov       [rbp-98],r13
       mov       rax,[rbp+10]
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r8,[rdx+20]
       test      r8,r8
       je        near ptr M02_L43
       mov       rcx,r8
M02_L36:
       movsxd    rdx,esi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r14d,[r13+8]
       mov       edx,r14d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       mov       rax,[rbp+10]
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r8,[rdx+40]
       test      r8,r8
       je        short M02_L38
       mov       r13,[rbp-98]
M02_L37:
       xor       r10d,r10d
       jmp       short M02_L41
M02_L38:
       mov       r13,[rbp-98]
       mov       rdx,7FFCF6105878
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r8,rax
       jmp       short M02_L37
M02_L39:
       mov       [rbp-70],r8
M02_L40:
       mov       rdi,[rbp-80]
       add       edi,1
       jo        near ptr M02_L64
       mov       r10,rdi
       mov       r8,[rbp-70]
       mov       r13,[rbp-98]
M02_L41:
       mov       rdx,[rbx+8]
       mov       ecx,[rdx+8]
       movsxd    r9,r10d
       cmp       rcx,r9
       jle       near ptr M02_L44
       cmp       r10d,[rdx+8]
       jae       near ptr M02_L63
       mov       [rbp-80],r10
       mov       r9,[rdx+r10*8+10]
       test      r9,r9
       je        short M02_L39
M02_L42:
       mov       r11,[r9+10]
       mov       [rbp-0B0],r11
       mov       [rbp-0A8],r9
       lea       rdx,[r9+18]
       mov       ecx,[rsi+8]
       mov       [rbp-74],ecx
       mov       edi,ecx
       mov       r13d,r14d
       mov       edx,[rdx]
       mov       eax,edx
       and       eax,7FFFFFFF
       cdq
       idiv      edi
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r13d
       mov       r13d,edx
       mov       [rbp-70],r8
       mov       rcx,r8
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B8],rax
       mov       r8,[rbp-0A8]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-68],r8d
       cmp       edi,[rbp-74]
       jae       near ptr M02_L63
       mov       ecx,edi
       mov       r10,[rsi+rcx*8+10]
       mov       [rbp-0C0],r10
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B8]
       mov       ecx,[rbp-68]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    rdx,edi
       mov       rcx,rsi
       mov       r8,[rbp-0B8]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       cmp       r13d,[r12+8]
       jae       near ptr M02_L63
       mov       eax,r13d
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M02_L64
       mov       [rax],edx
       mov       rdi,[rbp-0B0]
       test      rdi,rdi
       mov       r9,rdi
       je        near ptr M02_L40
       mov       r8,[rbp-70]
       jmp       near ptr M02_L42
M02_L43:
       mov       rdx,7FFCF606C498
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M02_L36
M02_L44:
       mov       ecx,[rsi+8]
       mov       ebx,ecx
       cmp       dword ptr [rbp-50],0
       jne       near ptr M02_L65
       mov       eax,ebx
       cdq
       idiv      r14d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
M02_L45:
       mov       rax,[rbp+10]
       mov       [rax+18],ecx
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M02_L59
M02_L46:
       mov       rcx,rdx
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp+10]
       lea       rcx,[rax+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M02_L66
M02_L47:
       mov       edx,[rbp-4C]
       add       edx,1
       jo        near ptr M02_L64
       mov       [rbp-4C],edx
       add       edi,1
       jo        near ptr M02_L64
       test      edi,edi
       jg        near ptr M02_L24
M02_L48:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       cmp       edi,[rsi+8]
       jae       short M02_L51
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M02_L49
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M02_L50
       jmp       short M02_L52
M02_L49:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L50:
       mov       dword ptr [rbp-54],1
       jmp       short M02_L47
M02_L51:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L52:
       mov       rcx,r14
       call      qword ptr [7FFCF612FDF8]
       jmp       short M02_L50
M02_L53:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M02_L64
       mov       [rbp-4C],ecx
       add       r12d,1
       jo        near ptr M02_L64
       cmp       r12d,r14d
       jge       near ptr M02_L33
M02_L54:
       xor       ecx,ecx
       mov       [rbp-64],ecx
       cmp       r12d,[r13+8]
       jae       short M02_L57
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rdx,rcx
       test      rdx,rdx
       je        short M02_L55
       mov       [rbp-0A0],rdx
       mov       rcx,rdx
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M02_L56
       jmp       short M02_L58
M02_L55:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L56:
       mov       dword ptr [rbp-64],1
       jmp       short M02_L53
M02_L57:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L58:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF612FDF8]
       jmp       short M02_L56
M02_L59:
       mov       rdx,7FFCF606C6E0
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M02_L46
M02_L60:
       movsxd    rcx,dword ptr [rax+18]
       imul      rcx,2
       jo        short M02_L64
       mov       edx,7FFFFFFF
       cmp       rcx,7FFFFFFF
       cmovg     rcx,rdx
       movsxd    rdx,ecx
       cmp       rcx,rdx
       jne       short M02_L64
       mov       [rax+18],ecx
       jmp       short M02_L66
M02_L61:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M02_L27
M02_L62:
       mov       r14,[rbx+10]
       mov       r13,r14
       jmp       near ptr M02_L35
M02_L63:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L64:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L65:
       mov       ecx,7FFFFFFF
       jmp       near ptr M02_L45
M02_L66:
       xor       ebx,ebx
       cmp       dword ptr [rbp-4C],0
       jg        short M02_L71
M02_L67:
       mov       eax,r15d
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L68:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L69:
       mov       rcx,rdx
       mov       rdx,7FFCF6105700
       call      qword ptr [7FFCF590C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M02_L00
M02_L70:
       add       ebx,1
       jo        near ptr M02_L80
       cmp       ebx,[rbp-4C]
       jge       short M02_L67
M02_L71:
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M02_L79
       mov       edx,ebx
       mov       rsi,[rcx+rdx*8+10]
       test      rsi,rsi
       je        short M02_L68
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M02_L70
       jmp       near ptr M02_L78
M02_L72:
       call      qword ptr [7FFCF5B2E328]
       mov       ecx,2664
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
       call      qword ptr [7FFCF612E6D0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF612E6E8]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M02_L73:
       xor       eax,eax
       jmp       near ptr M02_L01
M02_L74:
       mov       rcx,rax
       mov       rdx,rsi
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M02_L01
M02_L75:
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [r11]
       jmp       near ptr M02_L01
M02_L76:
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF612EF88]
       jmp       near ptr M02_L18
M02_L77:
       call      M02_L81
       jmp       near ptr M02_L02
M02_L78:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612EF88]
       jmp       near ptr M02_L70
M02_L79:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L80:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L81:
       sub       rsp,28
       cmp       dword ptr [rbp-48],0
       je        short M02_L82
       cmp       qword ptr [rbp-90],0
       je        short M02_L83
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M02_L82
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF612EF88]
M02_L82:
       nop
       add       rsp,28
       ret
M02_L83:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-54],0
       je        short M02_L84
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M02_L85
       mov       [rbp-4C],ecx
M02_L84:
       add       rsp,28
       ret
M02_L85:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-64],0
       je        short M02_L86
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M02_L87
       mov       [rbp-4C],ecx
M02_L86:
       add       rsp,28
       ret
M02_L87:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-54],0
       je        short M02_L88
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M02_L89
       mov       [rbp-4C],ecx
M02_L88:
       add       rsp,28
       ret
M02_L89:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-64],0
       je        short M02_L90
       mov       edx,[rbp-4C]
       add       edx,1
       jo        short M02_L91
       mov       [rbp-4C],edx
M02_L90:
       add       rsp,28
       ret
M02_L91:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       ebx,ebx
       cmp       ebx,[rbp-4C]
       jge       short M02_L95
M02_L92:
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M02_L96
       mov       edx,ebx
       mov       rsi,[rcx+rdx*8+10]
       test      rsi,rsi
       je        short M02_L94
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M02_L93
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612EF88]
M02_L93:
       add       ebx,1
       jo        short M02_L97
       cmp       ebx,[rbp-4C]
       jl        short M02_L92
       jmp       short M02_L95
M02_L94:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EE80]
       int       3
M02_L95:
       add       rsp,28
       ret
M02_L96:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L97:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2946
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       mov       rax,[rcx+90]
       mov       [rax+4C],dl
       ret
; Total bytes of code 11
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       xor       eax,eax
       mov       [rbp-50],rax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       r11,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [r11],rax
       jne       near ptr M00_L96
       mov       esi,[r11+8]
       test      esi,esi
       je        near ptr M00_L99
M00_L00:
       mov       rbx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rbx],rax
       jne       near ptr M00_L98
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L95
       test      byte ptr [7FFCF6124CD8],1
       je        near ptr M00_L97
M00_L01:
       mov       rax,22FB9C00D60
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-80],rdi
M00_L03:
       mov       r11,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-80]
       cmp       [rdi],r11
       jne       near ptr M00_L88
       mov       r11d,[rdi+8]
       inc       r11d
       cmp       r11d,[rdi+0C]
       jae       near ptr M00_L75
       mov       [rdi+8],r11d
       mov       r11d,[rdi+8]
       cmp       r11d,[rdi+0C]
       jae       near ptr M00_L89
       mov       r11,[rdi+10]
       mov       eax,[rdi+8]
       cmp       eax,[r11+8]
       jae       near ptr M00_L92
       mov       rbx,[r11+rax*8+10]
M00_L04:
       mov       rcx,[rbp+10]
       mov       rdx,[rcx+2F0]
       mov       [rbp-88],rdx
       mov       rdx,[rbp-88]
       cmp       [rdx],dl
       test      rbx,rbx
       je        near ptr M00_L90
       mov       rdx,[rbp-88]
       mov       rax,[rdx+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M00_L84
       mov       rdx,[rbx+28]
       test      rdx,rdx
       je        near ptr M00_L79
       mov       rax,22FA3C00068
       mov       rax,[rax]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],r8
       jne       near ptr M00_L83
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,0CF32F8DA
       mov       r10d,363AB418
       cmp       edx,8
       jb        near ptr M00_L76
       mov       r9d,edx
       shr       r9d,3
M00_L05:
       add       r8d,[rax]
       mov       r11d,[rax+4]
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
       add       rax,8
       dec       r9d
       mov       ecx,r8d
       mov       r8d,r10d
       mov       r10d,ecx
       jne       short M00_L05
       test      dl,4
       jne       near ptr M00_L77
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       eax,[rax+r9-4]
       shr       eax,8
       or        eax,80000000
       not       edx
       shl       edx,3
       shrx      edx,eax,edx
M00_L07:
       add       edx,r8d
       mov       eax,r10d
       xor       eax,edx
       rol       edx,14
       add       edx,eax
       rol       eax,9
       xor       eax,edx
       rol       edx,1B
       add       edx,eax
       rol       eax,13
       xor       eax,edx
       mov       r8d,edx
       rol       r8d,14
       add       r8d,eax
       rol       eax,9
       xor       eax,r8d
       rol       r8d,1B
       add       r8d,eax
       rol       eax,13
       xor       eax,r8d
M00_L08:
       mov       [rbp-90],rbx
       mov       [rbp-3C],eax
M00_L09:
       mov       rax,[rbp-88]
       mov       rbx,[rax+10]
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       mov       r8,[rbx+10]
       mov       r10d,[r8+8]
       mov       eax,[rbp-3C]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r10d
       mov       edi,edx
       cmp       edi,[r8+8]
       jae       near ptr M00_L92
       mov       ecx,edi
       mov       rcx,[r8+rcx*8+10]
       mov       [rbp-98],rcx
       xor       ecx,ecx
       mov       [rbp-40],ecx
       cmp       qword ptr [rbp-98],0
       je        near ptr M00_L15
       mov       rcx,[rbp-98]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M00_L16
M00_L10:
       mov       dword ptr [rbp-40],1
       mov       rcx,[rbp-88]
       cmp       rbx,[rcx+10]
       jne       near ptr M00_L86
       mov       r14d,[rbp-3C]
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       r15,[rcx+rdx*8+10]
       test      r15,r15
       je        short M00_L13
M00_L11:
       cmp       r14d,[r15+18]
       je        near ptr M00_L17
M00_L12:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M00_L11
M00_L13:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r13,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r15+8]
       mov       rdx,[rbp-90]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r15+18],r14d
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M00_L18
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M00_L19
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       short M00_L18
       nop       dword ptr [rax]
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       rax,[rbp-88]
       cmp       ecx,[rax+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M00_L14:
       movzx     esi,r13b
       jmp       short M00_L20
M00_L15:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L16:
       mov       rcx,[rbp-98]
       call      qword ptr [7FFCF61940C0]
       jmp       near ptr M00_L10
       xchg      ax,ax
M00_L17:
       mov       rcx,[rbp-88]
       mov       rcx,[rcx+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-90]
       mov       r11,7FFCF58213D0
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M00_L12
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M00_L14
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L20:
       mov       rcx,[rbp-98]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L85
M00_L21:
       test      esi,esi
       je        near ptr M00_L74
       xor       ecx,ecx
       mov       [rbp-44],ecx
       mov       rcx,[rbp-88]
       mov       rcx,[rcx+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M00_L52
       cmp       dword ptr [rsi+8],0
       jle       near ptr M00_L52
M00_L22:
       xor       ecx,ecx
       mov       [rbp-48],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L24
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L25
M00_L23:
       mov       dword ptr [rbp-48],1
       jmp       short M00_L26
M00_L24:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L25:
       mov       rcx,r14
       call      qword ptr [7FFCF61940C0]
       jmp       short M00_L23
M00_L26:
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-44],ecx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L22
M00_L27:
       mov       rdx,[rbp-88]
       cmp       rbx,[rdx+10]
       jne       near ptr M00_L71
       xor       edx,edx
       xor       r9d,r9d
       mov       rcx,[rbx+18]
       cmp       dword ptr [rcx+8],0
       je        short M00_L29
M00_L28:
       mov       rcx,[rbx+18]
       cmp       r9d,[rcx+8]
       jae       near ptr M00_L67
       movsxd    rcx,dword ptr [rcx+r9*4+10]
       add       rdx,rcx
       jo        near ptr M00_L68
       add       r9d,1
       jo        near ptr M00_L68
       mov       rcx,[rbx+18]
       mov       ecx,[rcx+8]
       movsxd    r8,r9d
       cmp       rcx,r8
       jg        short M00_L28
M00_L29:
       mov       r9,[rbx+8]
       mov       ecx,[r9+8]
       shr       rcx,2
       cmp       rcx,rdx
       jg        near ptr M00_L59
       xor       edx,edx
       mov       [rbp-50],edx
       mov       edx,[r9+8]
       lea       r9,[rbp-50]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF60F7288]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M00_L62
       mov       esi,[rbp-50]
       xor       edi,edi
M00_L30:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       rcx,[rbp-88]
       mov       rcx,[rcx+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M00_L36
       test      r13,r13
       je        near ptr M00_L46
       cmp       [r13+8],r14d
       jl        near ptr M00_L46
M00_L31:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       mov       ecx,r12d
       mov       rax,[r13+rcx*8+10]
       test      rax,rax
       je        short M00_L33
       mov       [rbp-0A0],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L34
M00_L32:
       mov       dword ptr [rbp-54],1
       jmp       short M00_L35
M00_L33:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L34:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF61940C0]
       jmp       short M00_L32
M00_L35:
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-44],ecx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L31
M00_L36:
       mov       rdx,[rbp-88]
       cmp       byte ptr [rdx+1C],0
       je        near ptr M00_L63
       mov       r14,[rbx+10]
       cmp       dword ptr [r14+8],400
       jge       near ptr M00_L63
       mov       edx,[r14+8]
       imul      rdx,2
       jo        near ptr M00_L68
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       mov       rcx,r14
       mov       r14d,[r14+8]
       test      rcx,rcx
       je        near ptr M00_L69
       mov       rdx,[rcx]
       cmp       rdx,[r13]
       jne       near ptr M00_L69
       cmp       dword ptr [rdx+4],18
       jne       near ptr M00_L69
       cmp       r14d,[rcx+8]
       ja        near ptr M00_L69
       cmp       r14d,[r13+8]
       ja        near ptr M00_L69
       mov       r8d,r14d
       movzx     eax,word ptr [rdx]
       imul      r8,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[r13+10]
       test      dword ptr [rdx],1000000
       je        near ptr M00_L66
       cmp       r8,4000
       ja        near ptr M00_L65
       mov       rdx,rax
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       near ptr M00_L64
M00_L37:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r12d,[r13+8]
       cmp       r12,r14
       jle       short M00_L39
M00_L38:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r14,r12
       jae       near ptr M00_L67
       lea       rcx,[r13+r14*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r14,1
       jo        near ptr M00_L68
       cmp       r12,r14
       jg        short M00_L38
M00_L39:
       mov       r14,r13
M00_L40:
       movsxd    rdx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       xor       r8d,r8d
       jmp       short M00_L42
M00_L41:
       mov       rax,[rbp-78]
       add       eax,1
       jo        near ptr M00_L68
       mov       r8,rax
M00_L42:
       mov       rax,[rbx+8]
       mov       edx,[rax+8]
       movsxd    rcx,r8d
       cmp       rdx,rcx
       jle       near ptr M00_L44
       cmp       r8d,[rax+8]
       jae       near ptr M00_L67
       mov       [rbp-78],r8
       mov       r10,[rax+r8*8+10]
       test      r10,r10
       je        short M00_L41
M00_L43:
       mov       r9,[r10+10]
       mov       [rbp-0B0],r9
       mov       [rbp-0A8],r10
       lea       rax,[r10+18]
       mov       r11d,[rsi+8]
       mov       [rbp-68],r11d
       mov       ecx,r11d
       mov       [rbp-60],r13d
       mov       eax,[rax]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       ecx,edx
       mov       [rbp-58],ecx
       mov       eax,ecx
       cdq
       idiv      dword ptr [rbp-60]
       mov       [rbp-5C],edx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B8],rax
       mov       r8,[rbp-0A8]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-64],r8d
       mov       r10d,[rbp-58]
       cmp       r10d,[rbp-68]
       jae       near ptr M00_L67
       mov       r11d,r10d
       mov       [rbp-70],r11
       mov       rcx,[rsi+r11*8+10]
       mov       [rbp-0C0],rcx
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B8]
       mov       ecx,[rbp-64]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-58]
       cmp       ecx,[rbp-68]
       jae       near ptr M00_L67
       mov       rcx,[rbp-70]
       lea       rcx,[rsi+rcx*8+10]
       mov       rdx,[rbp-0B8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       eax,[rbp-5C]
       cmp       eax,[r12+8]
       jae       near ptr M00_L67
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rax],edx
       mov       r8,[rbp-0B0]
       mov       rax,r8
       test      rax,rax
       mov       r10,rax
       jne       near ptr M00_L43
       jmp       near ptr M00_L41
M00_L44:
       mov       r9d,[rsi+8]
       mov       ebx,r9d
       mov       eax,ebx
       test      edi,edi
       jne       near ptr M00_L70
       cdq
       idiv      r13d
       cmp       eax,1
       jle       near ptr M00_L58
M00_L45:
       mov       rcx,[rbp-88]
       mov       [rcx+18],eax
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Tables
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-88]
       lea       rcx,[rcx+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L71
M00_L46:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       cmp       r12d,[r13+8]
       jae       short M00_L49
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rax,rcx
       test      rax,rax
       je        short M00_L48
       mov       [rbp-0A0],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L50
M00_L47:
       mov       dword ptr [rbp-54],1
       jmp       short M00_L51
M00_L48:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L49:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L50:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF61940C0]
       jmp       short M00_L47
M00_L51:
       mov       edx,[rbp-44]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-44],edx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L46
       jmp       near ptr M00_L36
M00_L52:
       xor       ecx,ecx
       mov       [rbp-48],ecx
       cmp       edi,[rsi+8]
       jae       short M00_L55
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L54
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L56
M00_L53:
       mov       dword ptr [rbp-48],1
       jmp       short M00_L57
M00_L54:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L56:
       mov       rcx,r14
       call      qword ptr [7FFCF61940C0]
       jmp       short M00_L53
M00_L57:
       mov       edx,[rbp-44]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-44],edx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L52
       jmp       near ptr M00_L27
M00_L58:
       mov       eax,1
       jmp       near ptr M00_L45
M00_L59:
       mov       rcx,[rbp-88]
       movsxd    rcx,dword ptr [rcx+18]
       imul      rcx,2
       jo        short M00_L68
       cmp       rcx,7FFFFFFF
       jle       short M00_L60
       mov       eax,7FFFFFFF
       jmp       short M00_L61
M00_L60:
       mov       rax,rcx
M00_L61:
       movsxd    rcx,eax
       cmp       rax,rcx
       jne       short M00_L68
       mov       rcx,[rbp-88]
       mov       [rcx+18],eax
       jmp       short M00_L71
M00_L62:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M00_L30
M00_L63:
       mov       r14,[rbx+10]
       jmp       near ptr M00_L40
M00_L64:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L37
M00_L65:
       mov       rdx,rax
       call      qword ptr [7FFCF5EAF888]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L66:
       mov       rdx,rax
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L67:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L68:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L69:
       mov       [rsp+20],r14d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,r13
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5F476D8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L37
M00_L70:
       mov       eax,7FFFFFFF
       jmp       near ptr M00_L45
M00_L71:
       xor       ebx,ebx
       cmp       dword ptr [rbp-44],0
       jle       short M00_L74
M00_L72:
       mov       rcx,[rbp-88]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M00_L92
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        near ptr M00_L91
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L87
M00_L73:
       add       ebx,1
       jo        near ptr M00_L93
       cmp       ebx,[rbp-44]
       jl        short M00_L72
M00_L74:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r15b
       jmp       near ptr M00_L03
M00_L75:
       mov       ecx,[rdi+0C]
       mov       [rdi+8],ecx
       jmp       near ptr M00_L94
M00_L76:
       cmp       edx,4
       jb        short M00_L80
M00_L77:
       add       r8d,[rax]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L78:
       mov       rcx,rdi
       mov       r11,7FFCF58213A8
       call      qword ptr [r11]
       mov       rbx,rax
       jmp       near ptr M00_L04
M00_L79:
       xor       eax,eax
       jmp       near ptr M00_L08
M00_L80:
       mov       r9d,80
       test      dl,1
       je        short M00_L81
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rax+r9]
       or        r9d,8000
M00_L81:
       test      dl,2
       je        short M00_L82
       shl       r9d,10
       movzx     edx,word ptr [rax]
       or        r9d,edx
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L82:
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L83:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L08
M00_L84:
       mov       rcx,rax
       mov       rdx,rbx
       mov       r11,7FFCF58213C8
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L85:
       mov       ecx,eax
       mov       rdx,[rbp-98]
       call      qword ptr [7FFCF60FEEB0]
       jmp       near ptr M00_L21
M00_L86:
       call      M00_L101
       jmp       near ptr M00_L09
M00_L87:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF60FEEB0]
       jmp       near ptr M00_L73
M00_L88:
       mov       rcx,rdi
       mov       r11,7FFCF58213A0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L78
       jmp       near ptr M00_L100
M00_L89:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFCF6197660]
       int       3
M00_L90:
       call      qword ptr [7FFCF5AFE328]
       mov       ecx,2664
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
       call      qword ptr [7FFCF60FE868]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF60FE880]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L91:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L92:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L93:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L94:
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L95:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L96:
       mov       rcx,r11
       mov       r11,7FFCF58213B8
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       je        short M00_L99
       jmp       near ptr M00_L00
M00_L97:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L98:
       mov       rcx,rbx
       mov       r11,7FFCF58213C0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L99:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,22FB9C00D60
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L100:
       mov       rcx,rdi
       mov       r11,7FFCF58213B0
       call      qword ptr [r11]
       jmp       near ptr M00_L94
M00_L101:
       sub       rsp,38
       cmp       dword ptr [rbp-40],0
       je        short M00_L102
       cmp       qword ptr [rbp-98],0
       je        short M00_L103
       mov       rcx,[rbp-98]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L102
       mov       ecx,eax
       mov       rdx,[rbp-98]
       call      qword ptr [7FFCF60FEEB0]
M00_L102:
       nop
       add       rsp,38
       ret
M00_L103:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-48],0
       je        short M00_L104
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L105
       mov       [rbp-44],ecx
M00_L104:
       add       rsp,38
       ret
M00_L105:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-54],0
       je        short M00_L106
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L107
       mov       [rbp-44],ecx
M00_L106:
       add       rsp,38
       ret
M00_L107:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-48],0
       je        short M00_L108
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L109
       mov       [rbp-44],ecx
M00_L108:
       add       rsp,38
       ret
M00_L109:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-54],0
       je        short M00_L110
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L111
       mov       [rbp-44],ecx
M00_L110:
       add       rsp,38
       ret
M00_L111:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       xor       ebx,ebx
       cmp       ebx,[rbp-44]
       jge       short M00_L117
M00_L112:
       mov       rcx,[rbp-88]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M00_L115
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        short M00_L114
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L113
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF60FEEB0]
M00_L113:
       add       ebx,1
       jo        short M00_L116
       cmp       ebx,[rbp-44]
       jl        short M00_L112
       jmp       short M00_L117
M00_L114:
       xor       ecx,ecx
       call      qword ptr [7FFCF60FEDA8]
       int       3
M00_L115:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L116:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L117:
       add       rsp,38
       ret
       sub       rsp,38
       cmp       qword ptr [rbp-80],0
       je        short M00_L118
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-80]
       cmp       [rdi],rcx
       je        short M00_L118
       mov       rcx,rdi
       mov       r11,7FFCF58213B0
       call      qword ptr [r11]
M00_L118:
       nop
       add       rsp,38
       ret
; Total bytes of code 3750
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M01_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M01_L01
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFCF60FDC80]
       int       3
M01_L01:
       call      qword ptr [7FFCF6194F00]
       int       3
; Total bytes of code 45
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
; 				newLength = FindNextValidLength((currentLength * 2) + 1);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return newLength <= maxLength;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (OverflowException)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^
; 			newLength = maxLength;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+20],r8d
       mov       [rbp+28],r9
       imul      ecx,edx,2
       jo        near ptr M02_L02
       add       ecx,1
       jo        short M02_L02
       nop       dword ptr [rax]
       jmp       short M02_L01
       nop       word ptr [rax+rax]
M02_L00:
       add       ecx,2
       jo        short M02_L02
M02_L01:
       mov       edx,55555556
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       add       eax,edx
       lea       eax,[rax+rax*2]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,66666667
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       eax,edx
       lea       eax,[rax+rax*4]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,92492493
       mov       eax,edx
       imul      ecx
       add       edx,ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       edx,[rax*8]
       sub       edx,eax
       mov       eax,ecx
       sub       eax,edx
       je        short M02_L00
       mov       [r9],ecx
       cmp       [r9],r8d
       setle     al
       movzx     eax,al
       mov       [rbp-4],eax
       jmp       short M02_L03
M02_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L03:
       mov       eax,[rbp-4]
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       r9,[rbp+28]
       mov       r8d,[rbp+20]
       mov       [r9],r8d
       xor       eax,eax
       mov       [rbp-4],eax
       lea       rax,[M02_L03]
       add       rsp,28
       ret
; Total bytes of code 205
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       rsi,rbx
       je        short M03_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M03_L06
M03_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       add       rbx,4000
       add       rsi,4000
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L04
M03_L01:
       cmp       rdi,4000
       ja        short M03_L00
M03_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L05
M03_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L04:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L01
M03_L05:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L03
M03_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M03_L07
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
M03_L07:
       cmp       rdi,4000
       ja        short M03_L06
       jmp       short M03_L02
; Total bytes of code 199
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L03
       test      r8b,18
       jne       short M04_L00
       test      r8b,4
       je        short M04_L02
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M04_L01
M04_L00:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
M04_L01:
       vzeroupper
       ret
M04_L02:
       test      r8,r8
       je        short M04_L01
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L01
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L01
M04_L03:
       cmp       r8,40
       ja        short M04_L07
M04_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M04_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M04_L06
M04_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M04_L01
M04_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L05
M04_L07:
       cmp       r8,800
       ja        short M04_L11
       cmp       r8,100
       jb        short M04_L08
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
M04_L08:
       mov       r9,r8
       shr       r9,6
M04_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M04_L04
       jmp       near ptr M04_L05
M04_L10:
       cmp       rcx,rdx
       jne       short M04_L11
       cmp       [rdx],dl
       jmp       near ptr M04_L01
M04_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF58D66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M05_L09
       test      rsi,rsi
       je        near ptr M05_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M05_L10
M05_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M05_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M05_L07
       sub       edi,eax
       js        near ptr M05_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M05_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M05_L06
       sub       ebp,eax
       js        near ptr M05_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M05_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFD433DA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M05_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M05_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M05_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M05_L15
M05_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M05_L04:
       cmp       r8,4000
       jbe       short M05_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M05_L02
       jmp       near ptr M05_L14
M05_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L10:
       call      qword ptr [7FFD433D3788]
       mov       rbx,rax
       call      qword ptr [7FFD433DED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFD433F1910]
       int       3
M05_L12:
       call      qword ptr [7FFD433D3550]
       mov       rdi,rax
       call      qword ptr [7FFD433DDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L13:
       call      qword ptr [7FFD433D3550]
       mov       rbp,rax
       call      qword ptr [7FFD433DDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L14:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L02
M05_L15:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L03
M05_L16:
       call      qword ptr [7FFD433D3578]
       mov       rbx,rax
       call      qword ptr [7FFD433DE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DC240]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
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
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFD55584D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFCF58D5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,27038A60008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFCF6194BB8]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFCF58D5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqa   xmmword ptr [rbp-60],xmm4
       mov       [rbp-50],rax
       mov       [rbp+10],rcx
       mov       rbx,[rcx+2E8]
       mov       r11,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [r11],rax
       jne       near ptr M00_L96
       mov       esi,[r11+8]
       test      esi,esi
       je        near ptr M00_L99
M00_L00:
       mov       rbx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rbx],rax
       jne       near ptr M00_L98
       mov       esi,[rbx+8]
       test      esi,esi
       jne       near ptr M00_L95
       test      byte ptr [7FFCF6154CD8],1
       je        near ptr M00_L97
M00_L01:
       mov       rax,256A0C02D58
       mov       rdi,[rax]
M00_L02:
       mov       [rbp-78],rdi
M00_L03:
       mov       r11,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-78]
       cmp       [rdi],r11
       jne       near ptr M00_L88
       mov       r11d,[rdi+8]
       inc       r11d
       cmp       r11d,[rdi+0C]
       jae       near ptr M00_L75
       mov       [rdi+8],r11d
       mov       r11d,[rdi+8]
       cmp       r11d,[rdi+0C]
       jae       near ptr M00_L89
       mov       r11,[rdi+10]
       mov       eax,[rdi+8]
       cmp       eax,[r11+8]
       jae       near ptr M00_L92
       mov       rbx,[r11+rax*8+10]
M00_L04:
       mov       rcx,[rbp+10]
       mov       rdx,[rcx+2F0]
       mov       [rbp-80],rdx
       mov       rdx,[rbp-80]
       cmp       [rdx],dl
       test      rbx,rbx
       je        near ptr M00_L90
       mov       rdx,[rbp-80]
       mov       rax,[rdx+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M00_L84
       mov       rdx,[rbx+28]
       test      rdx,rdx
       je        near ptr M00_L79
       mov       rax,256A0C00068
       mov       rax,[rax]
       mov       r8,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],r8
       jne       near ptr M00_L83
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       add       edx,edx
       mov       r8d,5233C833
       mov       r10d,7FA16E38
       cmp       edx,8
       jb        near ptr M00_L76
       mov       r9d,edx
       shr       r9d,3
       nop
M00_L05:
       add       r8d,[rax]
       mov       r11d,[rax+4]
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
       add       rax,8
       dec       r9d
       mov       ecx,r8d
       mov       r8d,r10d
       mov       r10d,ecx
       jne       short M00_L05
       test      dl,4
       jne       near ptr M00_L77
M00_L06:
       mov       r9d,edx
       and       r9,7
       mov       eax,[rax+r9-4]
       shr       eax,8
       or        eax,80000000
       not       edx
       shl       edx,3
       shrx      edx,eax,edx
M00_L07:
       add       edx,r8d
       mov       eax,r10d
       xor       eax,edx
       rol       edx,14
       add       edx,eax
       rol       eax,9
       xor       eax,edx
       rol       edx,1B
       add       edx,eax
       rol       eax,13
       xor       eax,edx
       mov       r8d,edx
       rol       r8d,14
       add       r8d,eax
       rol       eax,9
       xor       eax,r8d
       rol       r8d,1B
       add       r8d,eax
       rol       eax,13
       xor       eax,r8d
M00_L08:
       mov       [rbp-88],rbx
       mov       [rbp-3C],eax
M00_L09:
       mov       rax,[rbp-80]
       mov       rbx,[rax+10]
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       mov       r8,[rbx+10]
       mov       r10d,[r8+8]
       mov       eax,[rbp-3C]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r10d
       mov       edi,edx
       cmp       edi,[r8+8]
       jae       near ptr M00_L92
       mov       ecx,edi
       mov       rcx,[r8+rcx*8+10]
       mov       [rbp-90],rcx
       xor       ecx,ecx
       mov       [rbp-40],ecx
       cmp       qword ptr [rbp-90],0
       je        near ptr M00_L15
       mov       rcx,[rbp-90]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M00_L16
M00_L10:
       mov       dword ptr [rbp-40],1
       mov       rcx,[rbp-80]
       cmp       rbx,[rcx+10]
       jne       near ptr M00_L86
       mov       r14d,[rbp-3C]
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       r15,[rcx+rdx*8+10]
       test      r15,r15
       je        short M00_L13
M00_L11:
       cmp       r14d,[r15+18]
       je        near ptr M00_L17
M00_L12:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M00_L11
M00_L13:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r13,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M00_L18
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r15+8]
       mov       rdx,[rbp-88]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r15+18],r14d
       lea       rcx,[r15+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M00_L18
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M00_L19
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       short M00_L18
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       rax,[rbp-80]
       cmp       ecx,[rax+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M00_L14:
       movzx     esi,r13b
       jmp       short M00_L20
M00_L15:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L16:
       mov       rcx,[rbp-90]
       call      qword ptr [7FFCF61C40C0]
       jmp       near ptr M00_L10
M00_L17:
       mov       rcx,[rbp-80]
       mov       rcx,[rcx+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-88]
       mov       r11,7FFCF58513F0
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M00_L12
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M00_L14
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L20:
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L85
M00_L21:
       test      esi,esi
       je        near ptr M00_L74
       xor       ecx,ecx
       mov       [rbp-44],ecx
       mov       rcx,[rbp-80]
       mov       rcx,[rcx+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M00_L47
       cmp       dword ptr [rsi+8],0
       jle       near ptr M00_L47
M00_L22:
       xor       ecx,ecx
       mov       [rbp-48],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L24
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L25
M00_L23:
       mov       dword ptr [rbp-48],1
       jmp       short M00_L26
M00_L24:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L25:
       mov       rcx,r14
       call      qword ptr [7FFCF61C40C0]
       jmp       short M00_L23
M00_L26:
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-44],ecx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L22
M00_L27:
       mov       rdx,[rbp-80]
       cmp       rbx,[rdx+10]
       jne       near ptr M00_L71
       xor       edx,edx
       xor       r9d,r9d
       mov       rcx,[rbx+18]
       cmp       dword ptr [rcx+8],0
       je        short M00_L29
M00_L28:
       mov       rcx,[rbx+18]
       cmp       r9d,[rcx+8]
       jae       near ptr M00_L67
       movsxd    rcx,dword ptr [rcx+r9*4+10]
       add       rdx,rcx
       jo        near ptr M00_L68
       add       r9d,1
       jo        near ptr M00_L68
       mov       rcx,[rbx+18]
       mov       ecx,[rcx+8]
       movsxd    r8,r9d
       cmp       rcx,r8
       jg        short M00_L28
M00_L29:
       mov       r9,[rbx+8]
       mov       ecx,[r9+8]
       shr       rcx,2
       cmp       rcx,rdx
       jg        near ptr M00_L60
       xor       edx,edx
       mov       [rbp-50],edx
       mov       edx,[r9+8]
       lea       r9,[rbp-50]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF61272D0]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M00_L63
       mov       esi,[rbp-50]
       xor       edi,edi
M00_L30:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       rcx,[rbp-80]
       mov       rcx,[rcx+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M00_L36
       test      r13,r13
       je        near ptr M00_L53
       cmp       [r13+8],r14d
       jl        near ptr M00_L53
M00_L31:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       mov       ecx,r12d
       mov       rax,[r13+rcx*8+10]
       test      rax,rax
       je        short M00_L33
       mov       [rbp-98],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L34
M00_L32:
       mov       dword ptr [rbp-54],1
       jmp       short M00_L35
M00_L33:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L34:
       mov       rcx,[rbp-98]
       call      qword ptr [7FFCF61C40C0]
       jmp       short M00_L32
M00_L35:
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        near ptr M00_L68
       mov       [rbp-44],ecx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L31
M00_L36:
       mov       rdx,[rbp-80]
       cmp       byte ptr [rdx+1C],0
       je        near ptr M00_L44
       mov       r14,[rbx+10]
       cmp       dword ptr [r14+8],400
       jge       near ptr M00_L44
       mov       edx,[r14+8]
       imul      rdx,2
       jo        near ptr M00_L68
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       mov       rcx,r14
       mov       r14d,[r14+8]
       test      rcx,rcx
       je        near ptr M00_L69
       mov       rdx,[rcx]
       cmp       rdx,[r13]
       jne       near ptr M00_L69
       cmp       dword ptr [rdx+4],18
       jne       near ptr M00_L69
       cmp       r14d,[rcx+8]
       ja        near ptr M00_L69
       cmp       r14d,[r13+8]
       ja        near ptr M00_L69
       mov       r8d,r14d
       movzx     eax,word ptr [rdx]
       imul      r8,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[r13+10]
       test      dword ptr [rdx],1000000
       je        near ptr M00_L66
       cmp       r8,4000
       ja        near ptr M00_L65
       mov       rdx,rax
       call      00007FFD555006F0
       cmp       dword ptr [7FFD55843B10],0
       jne       near ptr M00_L64
M00_L37:
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       r12d,[r13+8]
       cmp       r12,r14
       jle       short M00_L39
M00_L38:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r14,r12
       jae       near ptr M00_L67
       lea       rcx,[r13+r14*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r14,1
       jo        near ptr M00_L68
       cmp       r12,r14
       jg        short M00_L38
M00_L39:
       mov       r14,r13
M00_L40:
       movsxd    rdx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       xor       r8d,r8d
       jmp       short M00_L42
M00_L41:
       mov       rax,[rbp-70]
       add       eax,1
       jo        near ptr M00_L68
       mov       r8,rax
M00_L42:
       mov       rax,[rbx+8]
       mov       edx,[rax+8]
       movsxd    rcx,r8d
       cmp       rdx,rcx
       jle       near ptr M00_L45
       cmp       r8d,[rax+8]
       jae       near ptr M00_L67
       mov       [rbp-70],r8
       mov       r10,[rax+r8*8+10]
       test      r10,r10
       je        short M00_L41
M00_L43:
       mov       r9,[r10+10]
       mov       [rbp-0A8],r9
       mov       [rbp-0A0],r10
       lea       rax,[r10+18]
       mov       r11d,[rsi+8]
       mov       [rbp-68],r11d
       mov       ecx,r11d
       mov       [rbp-60],r13d
       mov       eax,[rax]
       and       eax,7FFFFFFF
       cdq
       idiv      ecx
       mov       ecx,edx
       mov       [rbp-58],ecx
       mov       eax,ecx
       cdq
       idiv      dword ptr [rbp-60]
       mov       [rbp-5C],edx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Node
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B0],rax
       mov       r8,[rbp-0A0]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-64],r8d
       mov       r10d,[rbp-58]
       cmp       r10d,[rbp-68]
       jae       near ptr M00_L67
       mov       ecx,r10d
       mov       r11,[rsi+rcx*8+10]
       mov       [rbp-0B8],r11
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B0]
       mov       ecx,[rbp-64]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0B8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbp-58]
       cmp       ecx,[rbp-68]
       jae       near ptr M00_L67
       lea       rcx,[rsi+rcx*8+10]
       mov       rdx,[rbp-0B0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       eax,[rbp-5C]
       cmp       eax,[r12+8]
       jae       near ptr M00_L67
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rax],edx
       mov       r8,[rbp-0A8]
       mov       rax,r8
       test      rax,rax
       mov       r10,rax
       jne       near ptr M00_L43
       jmp       near ptr M00_L41
M00_L44:
       mov       r14,[rbx+10]
       jmp       near ptr M00_L40
M00_L45:
       mov       r9d,[rsi+8]
       mov       ebx,r9d
       mov       eax,ebx
       test      edi,edi
       jne       near ptr M00_L70
       cdq
       idiv      r13d
       cmp       eax,1
       jle       near ptr M00_L59
M00_L46:
       mov       rcx,[rbp-80]
       mov       [rcx+18],eax
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Tables
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-80]
       lea       rcx,[rcx+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L71
M00_L47:
       xor       ecx,ecx
       mov       [rbp-48],ecx
       cmp       edi,[rsi+8]
       jae       short M00_L50
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M00_L49
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L51
M00_L48:
       mov       dword ptr [rbp-48],1
       jmp       short M00_L52
M00_L49:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L50:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L51:
       mov       rcx,r14
       call      qword ptr [7FFCF61C40C0]
       jmp       short M00_L48
M00_L52:
       mov       edx,[rbp-44]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-44],edx
       add       edi,1
       jo        near ptr M00_L68
       test      edi,edi
       jle       short M00_L47
       jmp       near ptr M00_L27
M00_L53:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       cmp       r12d,[r13+8]
       jae       short M00_L56
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rax,rcx
       test      rax,rax
       je        short M00_L55
       mov       [rbp-98],rax
       mov       rcx,rax
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L57
M00_L54:
       mov       dword ptr [rbp-54],1
       jmp       short M00_L58
M00_L55:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L56:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L57:
       mov       rcx,[rbp-98]
       call      qword ptr [7FFCF61C40C0]
       jmp       short M00_L54
M00_L58:
       mov       edx,[rbp-44]
       add       edx,1
       jo        near ptr M00_L68
       mov       [rbp-44],edx
       add       r12d,1
       jo        near ptr M00_L68
       cmp       r12d,r14d
       jl        short M00_L53
       jmp       near ptr M00_L36
M00_L59:
       mov       eax,1
       jmp       near ptr M00_L46
M00_L60:
       mov       rcx,[rbp-80]
       movsxd    rcx,dword ptr [rcx+18]
       imul      rcx,2
       jo        short M00_L68
       cmp       rcx,7FFFFFFF
       jle       short M00_L61
       mov       eax,7FFFFFFF
       jmp       short M00_L62
M00_L61:
       mov       rax,rcx
M00_L62:
       movsxd    rcx,eax
       cmp       rax,rcx
       jne       short M00_L68
       mov       rcx,[rbp-80]
       mov       [rcx+18],eax
       jmp       short M00_L71
M00_L63:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M00_L30
M00_L64:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L37
M00_L65:
       mov       rdx,rax
       call      qword ptr [7FFCF5EDF3F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L66:
       mov       rdx,rax
       call      qword ptr [7FFCF5905818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L37
M00_L67:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L68:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L69:
       mov       [rsp+20],r14d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,r13
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5F77720]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L37
M00_L70:
       mov       eax,7FFFFFFF
       jmp       near ptr M00_L46
M00_L71:
       xor       ebx,ebx
       cmp       dword ptr [rbp-44],0
       jle       short M00_L74
M00_L72:
       mov       rcx,[rbp-80]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M00_L92
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        near ptr M00_L91
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L87
M00_L73:
       add       ebx,1
       jo        near ptr M00_L93
       cmp       ebx,[rbp-44]
       jl        short M00_L72
M00_L74:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+90]
       mov       [rax+4C],r15b
       jmp       near ptr M00_L03
M00_L75:
       mov       ecx,[rdi+0C]
       mov       [rdi+8],ecx
       jmp       near ptr M00_L94
M00_L76:
       cmp       edx,4
       jb        short M00_L80
M00_L77:
       add       r8d,[rax]
       xor       r10d,r8d
       rol       r8d,14
       add       r8d,r10d
       rol       r10d,9
       xor       r10d,r8d
       rol       r8d,1B
       add       r8d,r10d
       rol       r10d,13
       jmp       near ptr M00_L06
M00_L78:
       mov       rcx,rdi
       mov       r11,7FFCF58513C8
       call      qword ptr [r11]
       mov       rbx,rax
       jmp       near ptr M00_L04
M00_L79:
       xor       eax,eax
       jmp       near ptr M00_L08
M00_L80:
       mov       r9d,80
       test      dl,1
       je        short M00_L81
       mov       r9d,edx
       and       r9,2
       movzx     r9d,byte ptr [rax+r9]
       or        r9d,8000
M00_L81:
       test      dl,2
       je        short M00_L82
       shl       r9d,10
       movzx     edx,word ptr [rax]
       or        r9d,edx
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L82:
       mov       edx,r9d
       jmp       near ptr M00_L07
M00_L83:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L08
M00_L84:
       mov       rcx,rax
       mov       rdx,rbx
       mov       r11,7FFCF58513E8
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L85:
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF612F018]
       jmp       near ptr M00_L21
M00_L86:
       call      M00_L101
       jmp       near ptr M00_L09
M00_L87:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612F018]
       jmp       near ptr M00_L73
M00_L88:
       mov       rcx,rdi
       mov       r11,7FFCF58513C0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L78
       jmp       near ptr M00_L100
M00_L89:
       mov       ecx,[rdi+8]
       call      qword ptr [7FFCF61C7708]
       int       3
M00_L90:
       call      qword ptr [7FFCF5B2E328]
       mov       ecx,2664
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
       call      qword ptr [7FFCF61C77E0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF61C45A0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L91:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L92:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L93:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L94:
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L95:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       dword ptr [rdi+8],0FFFFFFFF
       mov       [rdi+0C],esi
       lea       rcx,[rdi+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L96:
       mov       rcx,r11
       mov       r11,7FFCF58513D8
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       je        short M00_L99
       jmp       near ptr M00_L00
M00_L97:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L98:
       mov       rcx,rbx
       mov       r11,7FFCF58513E0
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L99:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,256A0C02D58
       mov       rdi,[rcx]
       jmp       near ptr M00_L02
M00_L100:
       mov       rcx,rdi
       mov       r11,7FFCF58513D0
       call      qword ptr [r11]
       jmp       near ptr M00_L94
M00_L101:
       sub       rsp,38
       cmp       dword ptr [rbp-40],0
       je        short M00_L102
       cmp       qword ptr [rbp-90],0
       je        short M00_L103
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L102
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF612F018]
M00_L102:
       nop
       add       rsp,38
       ret
M00_L103:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-48],0
       je        short M00_L104
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L105
       mov       [rbp-44],ecx
M00_L104:
       add       rsp,38
       ret
M00_L105:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-54],0
       je        short M00_L106
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L107
       mov       [rbp-44],ecx
M00_L106:
       add       rsp,38
       ret
M00_L107:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-48],0
       je        short M00_L108
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L109
       mov       [rbp-44],ecx
M00_L108:
       add       rsp,38
       ret
M00_L109:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       dword ptr [rbp-54],0
       je        short M00_L110
       mov       ecx,[rbp-44]
       add       ecx,1
       jo        short M00_L111
       mov       [rbp-44],ecx
M00_L110:
       add       rsp,38
       ret
M00_L111:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       xor       ebx,ebx
       cmp       ebx,[rbp-44]
       jge       short M00_L117
M00_L112:
       mov       rcx,[rbp-80]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M00_L115
       mov       eax,ebx
       mov       rsi,[rcx+rax*8+10]
       test      rsi,rsi
       je        short M00_L114
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L113
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF612F018]
M00_L113:
       add       ebx,1
       jo        short M00_L116
       cmp       ebx,[rbp-44]
       jl        short M00_L112
       jmp       short M00_L117
M00_L114:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EF10]
       int       3
M00_L115:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L116:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L117:
       add       rsp,38
       ret
       sub       rsp,38
       cmp       qword ptr [rbp-78],0
       je        short M00_L118
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       mov       rdi,[rbp-78]
       cmp       [rdi],rcx
       je        short M00_L118
       mov       rcx,rdi
       mov       r11,7FFCF58513D0
       call      qword ptr [r11]
M00_L118:
       nop
       add       rsp,38
       ret
; Total bytes of code 3690
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M01_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       cmp       [rcx+30],r8
       jne       short M01_L01
       add       rsp,28
       ret
M01_L00:
       call      qword ptr [7FFCF612CDE0]
       int       3
M01_L01:
       call      qword ptr [7FFCF61C4EB8]
       int       3
; Total bytes of code 45
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
; 				newLength = FindNextValidLength((currentLength * 2) + 1);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return newLength <= maxLength;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (OverflowException)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^
; 			newLength = maxLength;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+20],r8d
       mov       [rbp+28],r9
       imul      ecx,edx,2
       jo        near ptr M02_L02
       add       ecx,1
       jo        short M02_L02
       nop       dword ptr [rax]
       jmp       short M02_L01
       nop       word ptr [rax+rax]
M02_L00:
       add       ecx,2
       jo        short M02_L02
M02_L01:
       mov       edx,55555556
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       add       eax,edx
       lea       eax,[rax+rax*2]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,66666667
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       eax,edx
       lea       eax,[rax+rax*4]
       mov       edx,ecx
       sub       edx,eax
       je        short M02_L00
       mov       edx,92492493
       mov       eax,edx
       imul      ecx
       add       edx,ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       edx,[rax*8]
       sub       edx,eax
       mov       eax,ecx
       sub       eax,edx
       je        short M02_L00
       mov       [r9],ecx
       cmp       [r9],r8d
       setle     al
       movzx     eax,al
       mov       [rbp-4],eax
       jmp       short M02_L03
M02_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
M02_L03:
       mov       eax,[rbp-4]
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       r9,[rbp+28]
       mov       r8d,[rbp+20]
       mov       [r9],r8d
       xor       eax,eax
       mov       [rbp-4],eax
       lea       rax,[M02_L03]
       add       rsp,28
       ret
; Total bytes of code 205
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       cmp       rsi,rbx
       je        short M03_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M03_L06
M03_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       add       rbx,4000
       add       rsi,4000
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L04
M03_L01:
       cmp       rdi,4000
       ja        short M03_L00
M03_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M03_L05
M03_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L04:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L01
M03_L05:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       short M03_L03
M03_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M03_L07
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
M03_L07:
       cmp       rdi,4000
       ja        short M03_L06
       jmp       short M03_L02
; Total bytes of code 199
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M04_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M04_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M04_L03
       test      r8b,18
       jne       short M04_L00
       test      r8b,4
       je        short M04_L02
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M04_L01
M04_L00:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
M04_L01:
       vzeroupper
       ret
M04_L02:
       test      r8,r8
       je        short M04_L01
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L01
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L01
M04_L03:
       cmp       r8,40
       ja        short M04_L07
M04_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M04_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M04_L06
M04_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M04_L01
M04_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M04_L05
M04_L07:
       cmp       r8,800
       ja        short M04_L11
       cmp       r8,100
       jb        short M04_L08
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
M04_L08:
       mov       r9,r8
       shr       r9,6
M04_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M04_L04
       jmp       near ptr M04_L05
M04_L10:
       cmp       rcx,rdx
       jne       short M04_L11
       cmp       [rdx],dl
       jmp       near ptr M04_L01
M04_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFCF59066E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       mov       ebp,r9d
       test      rbx,rbx
       je        near ptr M05_L09
       test      rsi,rsi
       je        near ptr M05_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L00
       mov       rcx,[rbx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       edx,1
       test      ecx,ecx
       cmove     ecx,edx
       mov       rdx,[rsi]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       eax,1
       test      edx,edx
       cmove     edx,eax
       cmp       ecx,edx
       jne       near ptr M05_L10
M05_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M05_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M05_L07
       sub       edi,eax
       js        near ptr M05_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M05_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFD433DA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M05_L06
       sub       ebp,eax
       js        near ptr M05_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M05_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M05_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFD433DA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M05_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M05_L16
       mov       [rsp+70],r14d
       mov       [rsp+78],eax
       mov       rcx,rbx
       mov       edx,edi
       mov       r8,rsi
       mov       r9d,ebp
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L01:
       mov       rcx,[rbx]
       movzx     edx,word ptr [rcx]
       mov       r8d,r14d
       imul      r8,rdx
       lea       rax,[rbx+8]
       mov       r10,[rbx]
       mov       r10d,[r10+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,edi
       imul      r10,rdx
       add       r10,rax
       lea       rax,[rsi+8]
       mov       r9,[rsi]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       short M05_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M05_L15
M05_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M05_L04:
       cmp       r8,4000
       jbe       short M05_L05
       mov       rcx,rdx
       mov       rdx,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       jmp       qword ptr [rax]
M05_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFD433DA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M05_L02
       jmp       near ptr M05_L14
M05_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFD433F1928]
       int       3
M05_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFD433DC210]
       int       3
M05_L10:
       call      qword ptr [7FFD433D3788]
       mov       rbx,rax
       call      qword ptr [7FFD433DED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFD433F1910]
       int       3
M05_L12:
       call      qword ptr [7FFD433D3550]
       mov       rdi,rax
       call      qword ptr [7FFD433DDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L13:
       call      qword ptr [7FFD433D3550]
       mov       rbp,rax
       call      qword ptr [7FFD433DDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFD433DC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
M05_L14:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L02
M05_L15:
       call      qword ptr [7FFD433C9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L03
M05_L16:
       call      qword ptr [7FFD433D3578]
       mov       rbx,rax
       call      qword ptr [7FFD433DE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD433DC240]
       mov       rcx,rbx
       call      qword ptr [7FFD433C8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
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
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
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
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,29735DC0008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFCF61C4B70]
       int       3
; Total bytes of code 235
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFCF5905C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       sub       rsp,0B0
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-68],3E8
       mov       rax,[rbp+10]
       mov       rcx,[rax+2E8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D17230]; Precode of System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       [rbp-40],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFCF6158868
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF6158870
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,7FFCF5831550
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       mov       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF610D0F8]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       mov       [rbp-74],eax
       mov       edx,[rbp-74]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF610D0E0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
M00_L01:
       mov       eax,[rbp-68]
       dec       eax
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0
       jg        short M00_L02
       lea       rcx,[rbp-68]
       mov       edx,27
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-40]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       rdx,7FFCF6158978
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       r11,7FFCF5831548
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFCF6158B94
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0B0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L04
       mov       rcx,7FFCF6158A80
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       mov       rdx,7FFCF6158A88
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-60]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       r11,7FFCF5831558
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFCF6158B90
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 413
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
; 		item = item.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return this.AddInternal(item, this._comparer.GetHashCode(item), acquireLock: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-88],rax
       mov       [rbp-60],rax
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       rbx,rdx
       cmp       [rcx],ecx
       test      rbx,rbx
       je        near ptr M01_L72
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r11,[rax+38]
       test      r11,r11
       je        near ptr M01_L69
M01_L00:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M01_L75
       mov       rsi,[rbx+28]
       test      rsi,rsi
       je        near ptr M01_L73
       mov       ecx,4
       call      qword ptr [7FFCF6105308]; System.StringComparer.FromComparison(System.StringComparison)
       mov       rdx,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],rdx
       jne       near ptr M01_L74
       mov       edx,[rsi+8]
       add       edx,edx
       lea       rcx,[rsi+0C]
       mov       r8d,0FF86CE16
       mov       r9d,0ACD81C16
       call      qword ptr [7FFCF5D0E268]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
M01_L01:
       mov       [rbp-88],rbx
       mov       [rbp-44],eax
M01_L02:
       mov       rcx,[rbp+10]
       mov       rbx,[rcx+10]
       mov       rax,[rbx+8]
       mov       r8d,[rax+8]
       mov       r10,[rbx+10]
       mov       r9d,[r10+8]
       mov       eax,[rbp-44]
       and       eax,7FFFFFFF
       cdq
       idiv      r8d
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r9d
       mov       edi,edx
       cmp       edi,[r10+8]
       jae       near ptr M01_L79
       mov       eax,edi
       mov       rax,[r10+rax*8+10]
       mov       [rbp-90],rax
       xor       eax,eax
       mov       [rbp-48],eax
       cmp       qword ptr [rbp-90],0
       je        near ptr M01_L10
       mov       rcx,[rbp-90]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M01_L11
M01_L03:
       mov       dword ptr [rbp-48],1
       mov       rcx,[rbp+10]
       cmp       rbx,[rcx+10]
       jne       near ptr M01_L77
       mov       r14d,[rbp-44]
       mov       rdx,[rbx+8]
       cmp       esi,[rdx+8]
       jae       near ptr M01_L15
       mov       eax,esi
       mov       r15,[rdx+rax*8+10]
       test      r15,r15
       je        short M01_L06
M01_L04:
       cmp       r14d,[r15+18]
       je        near ptr M01_L12
M01_L05:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M01_L04
M01_L06:
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r12,[rax+40]
       test      r12,r12
       je        near ptr M01_L09
M01_L07:
       mov       r15,r12
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,r15
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r15,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M01_L15
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r13+8]
       mov       rdx,[rbp-88]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r13+18],r14d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r15
       mov       rdx,r13
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M01_L15
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M01_L16
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M01_L15
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       rax,[rbp+10]
       cmp       ecx,[rax+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M01_L08:
       movzx     esi,r13b
       jmp       near ptr M01_L17
M01_L09:
       mov       rcx,rdx
       mov       rdx,7FFCF6120528
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r12,rax
       jmp       near ptr M01_L07
M01_L10:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L11:
       mov       rcx,[rbp-90]
       call      qword ptr [7FFCF610DBC0]
       jmp       near ptr M01_L03
       nop       dword ptr [rax]
M01_L12:
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r11,[rax+48]
       test      r11,r11
       je        short M01_L13
       jmp       short M01_L14
M01_L13:
       mov       rcx,rdx
       mov       rdx,7FFCF61207E0
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M01_L14:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-88]
       call      qword ptr [r11]
       test      eax,eax
       mov       rcx,[rbp+10]
       je        near ptr M01_L05
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       near ptr M01_L08
M01_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L16:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L17:
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M01_L76
M01_L18:
       test      esi,esi
       je        near ptr M01_L67
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M01_L49
       cmp       dword ptr [rsi+8],0
       jle       near ptr M01_L49
       jmp       short M01_L20
M01_L19:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M01_L64
       mov       [rbp-4C],ecx
       add       edi,1
       jo        near ptr M01_L64
       test      edi,edi
       jg        short M01_L24
M01_L20:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M01_L21
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L22
       jmp       short M01_L23
M01_L21:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L22:
       mov       dword ptr [rbp-54],1
       jmp       short M01_L19
M01_L23:
       mov       rcx,r14
       call      qword ptr [7FFCF610DBC0]
       jmp       short M01_L22
M01_L24:
       mov       rax,[rbp+10]
       cmp       rbx,[rax+10]
       jne       near ptr M01_L66
       xor       edx,edx
       xor       ecx,ecx
       mov       r9,[rbx+18]
       cmp       dword ptr [r9+8],0
       je        short M01_L26
M01_L25:
       mov       r9,[rbx+18]
       cmp       ecx,[r9+8]
       jae       near ptr M01_L63
       movsxd    r9,dword ptr [r9+rcx*4+10]
       add       rdx,r9
       jo        near ptr M01_L64
       add       ecx,1
       jo        near ptr M01_L64
       mov       r9,[rbx+18]
       mov       r9d,[r9+8]
       movsxd    r8,ecx
       cmp       r9,r8
       jg        short M01_L25
M01_L26:
       mov       rcx,[rbx+8]
       mov       r9d,[rcx+8]
       shr       r9,2
       cmp       r9,rdx
       jg        near ptr M01_L61
       mov       edx,[rcx+8]
       mov       rcx,[rax]
       lea       r9,[rbp-60]
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF610D2D8]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        near ptr M01_L62
       mov       esi,[rbp-60]
       xor       edi,edi
M01_L27:
       mov       [rbp-50],edi
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M01_L33
       test      r13,r13
       je        near ptr M01_L55
       cmp       [r13+8],r14d
       jl        near ptr M01_L55
       jmp       short M01_L29
M01_L28:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M01_L64
       mov       [rbp-4C],ecx
       add       r12d,1
       jo        near ptr M01_L64
       cmp       r12d,r14d
       jge       short M01_L33
M01_L29:
       xor       ecx,ecx
       mov       [rbp-64],ecx
       mov       ecx,r12d
       mov       rdx,[r13+rcx*8+10]
       test      rdx,rdx
       je        short M01_L30
       mov       [rbp-0A0],rdx
       mov       rcx,rdx
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L31
       jmp       short M01_L32
M01_L30:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L31:
       mov       dword ptr [rbp-64],1
       jmp       short M01_L28
M01_L32:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF610DBC0]
       jmp       short M01_L31
M01_L33:
       mov       rax,[rbp+10]
       cmp       byte ptr [rax+1C],0
       je        near ptr M01_L44
       mov       rdx,[rbx+10]
       cmp       dword ptr [rdx+8],400
       jge       near ptr M01_L44
       mov       rdx,[rbx+10]
       mov       edx,[rdx+8]
       imul      rdx,2
       jo        near ptr M01_L64
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       mov       rcx,[rbx+10]
       mov       ecx,[rcx+8]
       mov       [rsp+20],ecx
       mov       rcx,[rbx+10]
       mov       r8,r14
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5E3DE48]; System.Array.Copy(System.Array, Int32, System.Array, Int32, Int32)
       mov       rcx,[rbx+10]
       mov       r13d,[rcx+8]
       mov       r12d,[r14+8]
       cmp       r12,r13
       jle       short M01_L35
M01_L34:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r13,r12
       jae       near ptr M01_L63
       lea       rcx,[r14+r13*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r13,1
       jo        near ptr M01_L64
       cmp       r12,r13
       jg        short M01_L34
M01_L35:
       mov       [rbp-98],r14
       mov       rax,[rbp+10]
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r8,[rdx+20]
       test      r8,r8
       je        short M01_L38
       mov       rcx,r8
M01_L36:
       movsxd    rdx,esi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       mov       rax,[rbp+10]
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r8,[rdx+40]
       test      r8,r8
       je        short M01_L39
       mov       r14,[rbp-98]
M01_L37:
       xor       r10d,r10d
       jmp       short M01_L42
M01_L38:
       mov       rdx,7FFCF60CD910
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L36
M01_L39:
       mov       r14,[rbp-98]
       mov       rdx,7FFCF6120528
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r8,rax
       jmp       short M01_L37
M01_L40:
       mov       [rbp-70],r8
M01_L41:
       mov       rdi,[rbp-80]
       add       edi,1
       jo        near ptr M01_L64
       mov       r10,rdi
       mov       r8,[rbp-70]
       mov       r14,[rbp-98]
M01_L42:
       mov       rdx,[rbx+8]
       mov       ecx,[rdx+8]
       movsxd    r9,r10d
       cmp       rcx,r9
       jle       near ptr M01_L45
       cmp       r10d,[rdx+8]
       jae       near ptr M01_L63
       mov       [rbp-80],r10
       mov       r9,[rdx+r10*8+10]
       test      r9,r9
       je        short M01_L40
M01_L43:
       mov       r11,[r9+10]
       mov       [rbp-0B0],r11
       mov       [rbp-0A8],r9
       lea       rdx,[r9+18]
       mov       ecx,[rsi+8]
       mov       [rbp-74],ecx
       mov       edi,ecx
       mov       r14d,r13d
       mov       edx,[rdx]
       mov       eax,edx
       and       eax,7FFFFFFF
       cdq
       idiv      edi
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r14d
       mov       r14d,edx
       mov       [rbp-70],r8
       mov       rcx,r8
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B8],rax
       mov       r8,[rbp-0A8]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-68],r8d
       cmp       edi,[rbp-74]
       jae       near ptr M01_L63
       mov       ecx,edi
       mov       r10,[rsi+rcx*8+10]
       mov       [rbp-0C0],r10
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B8]
       mov       ecx,[rbp-68]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    rdx,edi
       mov       rcx,rsi
       mov       r8,[rbp-0B8]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       cmp       r14d,[r12+8]
       jae       near ptr M01_L63
       mov       eax,r14d
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M01_L64
       mov       [rax],edx
       mov       rdi,[rbp-0B0]
       test      rdi,rdi
       mov       r9,rdi
       je        near ptr M01_L41
       mov       r8,[rbp-70]
       jmp       near ptr M01_L43
M01_L44:
       mov       r14,[rbx+10]
       jmp       near ptr M01_L35
M01_L45:
       mov       ecx,[rsi+8]
       mov       ebx,ecx
       cmp       dword ptr [rbp-50],0
       jne       near ptr M01_L65
       mov       eax,ebx
       cdq
       idiv      r13d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
M01_L46:
       mov       rax,[rbp+10]
       mov       [rax+18],ecx
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        near ptr M01_L60
M01_L47:
       mov       rcx,rdx
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp+10]
       lea       rcx,[rax+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L66
M01_L48:
       mov       edx,[rbp-4C]
       add       edx,1
       jo        near ptr M01_L64
       mov       [rbp-4C],edx
       add       edi,1
       jo        near ptr M01_L64
       test      edi,edi
       jg        near ptr M01_L24
M01_L49:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       cmp       edi,[rsi+8]
       jae       short M01_L52
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M01_L50
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L51
       jmp       short M01_L53
M01_L50:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L51:
       mov       dword ptr [rbp-54],1
       jmp       short M01_L48
M01_L52:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L53:
       mov       rcx,r14
       call      qword ptr [7FFCF610DBC0]
       jmp       short M01_L51
M01_L54:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M01_L64
       mov       [rbp-4C],ecx
       add       r12d,1
       jo        near ptr M01_L64
       cmp       r12d,r14d
       jge       near ptr M01_L33
M01_L55:
       xor       ecx,ecx
       mov       [rbp-64],ecx
       cmp       r12d,[r13+8]
       jae       short M01_L58
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rdx,rcx
       test      rdx,rdx
       je        short M01_L56
       mov       [rbp-0A0],rdx
       mov       rcx,rdx
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L57
       jmp       short M01_L59
M01_L56:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L57:
       mov       dword ptr [rbp-64],1
       jmp       short M01_L54
M01_L58:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L59:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF610DBC0]
       jmp       short M01_L57
M01_L60:
       mov       rdx,7FFCF60CDB58
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M01_L47
M01_L61:
       movsxd    rcx,dword ptr [rax+18]
       imul      rcx,2
       jo        short M01_L64
       mov       edx,7FFFFFFF
       cmp       rcx,7FFFFFFF
       cmovg     rcx,rdx
       movsxd    rdx,ecx
       cmp       rcx,rdx
       jne       short M01_L64
       mov       [rax+18],ecx
       jmp       short M01_L66
M01_L62:
       mov       esi,7FEFFFFF
       mov       edi,1
       jmp       near ptr M01_L27
M01_L63:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L64:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L65:
       mov       ecx,7FFFFFFF
       jmp       near ptr M01_L46
M01_L66:
       xor       ebx,ebx
       cmp       dword ptr [rbp-4C],0
       jg        short M01_L71
M01_L67:
       mov       eax,r15d
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L68:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L69:
       mov       rcx,rdx
       mov       rdx,7FFCF61203B0
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L00
M01_L70:
       add       ebx,1
       jo        near ptr M01_L80
       cmp       ebx,[rbp-4C]
       jge       short M01_L67
M01_L71:
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M01_L79
       mov       edx,ebx
       mov       rsi,[rcx+rdx*8+10]
       test      rsi,rsi
       je        short M01_L68
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M01_L70
       jmp       near ptr M01_L78
M01_L72:
       call      qword ptr [7FFCF5B0E328]
       mov       ecx,2664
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
       call      qword ptr [7FFCF610FE70]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF610FE88]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L73:
       xor       eax,eax
       jmp       near ptr M01_L01
M01_L74:
       mov       rcx,rax
       mov       rdx,rsi
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M01_L01
M01_L75:
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [r11]
       jmp       near ptr M01_L01
M01_L76:
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF610DBD8]
       jmp       near ptr M01_L18
M01_L77:
       call      M01_L81
       jmp       near ptr M01_L02
M01_L78:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF610DBD8]
       jmp       near ptr M01_L70
M01_L79:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L80:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L81:
       sub       rsp,28
       cmp       dword ptr [rbp-48],0
       je        short M01_L82
       cmp       qword ptr [rbp-90],0
       je        short M01_L83
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M01_L82
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF610DBD8]
M01_L82:
       nop
       add       rsp,28
       ret
M01_L83:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-54],0
       je        short M01_L84
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M01_L85
       mov       [rbp-4C],ecx
M01_L84:
       add       rsp,28
       ret
M01_L85:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-64],0
       je        short M01_L86
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M01_L87
       mov       [rbp-4C],ecx
M01_L86:
       add       rsp,28
       ret
M01_L87:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-54],0
       je        short M01_L88
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M01_L89
       mov       [rbp-4C],ecx
M01_L88:
       add       rsp,28
       ret
M01_L89:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-64],0
       je        short M01_L90
       mov       edx,[rbp-4C]
       add       edx,1
       jo        short M01_L91
       mov       [rbp-4C],edx
M01_L90:
       add       rsp,28
       ret
M01_L91:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       ebx,ebx
       cmp       ebx,[rbp-4C]
       jge       short M01_L95
M01_L92:
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M01_L96
       mov       edx,ebx
       mov       rsi,[rcx+rdx*8+10]
       test      rsi,rsi
       je        short M01_L94
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M01_L93
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF610DBD8]
M01_L93:
       add       ebx,1
       jo        short M01_L97
       cmp       ebx,[rbp-4C]
       jl        short M01_L92
       jmp       short M01_L95
M01_L94:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F300]
       int       3
M01_L95:
       add       rsp,28
       ret
M01_L96:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L97:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2942
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       mov       rax,[rcx+90]
       mov       [rax+4C],dl
       ret
; Total bytes of code 11
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryAdd()
       push      rbp
       sub       rsp,0B0
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       dword ptr [rbp-68],3E8
       mov       rax,[rbp+10]
       mov       rcx,[rax+2E8]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF5D17230]; Precode of System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       [rbp-40],rax
       jmp       short M00_L01
M00_L00:
       mov       rcx,7FFCF61CFAB8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-50],rax
       mov       rcx,[rbp-50]
       mov       rdx,7FFCF61CFAC0
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       r11,7FFCF58315D8
       call      qword ptr [r11]
       mov       [rbp-48],rax
       mov       rax,[rbp+10]
       mov       rcx,[rax+2F0]
       mov       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFCF612FD98]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
       mov       [rbp-74],eax
       mov       edx,[rbp-74]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFCF612FD80]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
M00_L01:
       mov       eax,[rbp-68]
       dec       eax
       mov       [rbp-68],eax
       cmp       dword ptr [rbp-68],0
       jg        short M00_L02
       lea       rcx,[rbp-68]
       mov       edx,27
       call      CORINFO_HELP_PATCHPOINT
M00_L02:
       mov       rax,[rbp-40]
       mov       [rbp-58],rax
       mov       rcx,[rbp-58]
       mov       rdx,7FFCF61CFBC8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       r11,7FFCF58315D0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M00_L00
       call      M00_L03
       nop
       mov       rcx,7FFCF61CFDE4
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0B0
       pop       rbp
       ret
M00_L03:
       sub       rsp,28
       cmp       qword ptr [rbp-40],0
       je        short M00_L04
       mov       rcx,7FFCF61CFCD0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       mov       rdx,7FFCF61CFCD8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-60]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       r11,7FFCF58315E0
       call      qword ptr [r11]
M00_L04:
       mov       rcx,7FFCF61CFDE0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 413
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryAdd(System.__Canon)
; 		item = item.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return this.AddInternal(item, this._comparer.GetHashCode(item), acquireLock: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-88],rax
       mov       [rbp-60],rax
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       rbx,rdx
       cmp       [rcx],ecx
       test      rbx,rbx
       je        near ptr M01_L74
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r11,[rax+38]
       test      r11,r11
       je        near ptr M01_L71
M01_L00:
       mov       rcx,[rbp+10]
       mov       rax,[rcx+8]
       mov       rdx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rdx
       jne       near ptr M01_L77
       mov       rsi,[rbx+28]
       test      rsi,rsi
       je        near ptr M01_L75
       mov       ecx,4
       call      qword ptr [7FFCF6127F00]; System.StringComparer.FromComparison(System.StringComparison)
       mov       rdx,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [rax],rdx
       jne       near ptr M01_L76
       mov       edx,[rsi+8]
       add       edx,edx
       lea       rcx,[rsi+0C]
       mov       r8d,2556CCD8
       mov       r9d,0A3C878AC
       call      qword ptr [7FFCF5D0E268]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
M01_L01:
       mov       [rbp-88],rbx
       mov       [rbp-44],eax
M01_L02:
       mov       rcx,[rbp+10]
       mov       rbx,[rcx+10]
       mov       rax,[rbx+8]
       mov       r8d,[rax+8]
       mov       r10,[rbx+10]
       mov       r9d,[r10+8]
       mov       eax,[rbp-44]
       and       eax,7FFFFFFF
       cdq
       idiv      r8d
       mov       esi,edx
       mov       eax,esi
       cdq
       idiv      r9d
       mov       edi,edx
       cmp       edi,[r10+8]
       jae       near ptr M01_L81
       mov       eax,edi
       mov       rax,[r10+rax*8+10]
       mov       [rbp-90],rax
       xor       eax,eax
       mov       [rbp-48],eax
       cmp       qword ptr [rbp-90],0
       je        near ptr M01_L10
       mov       rcx,[rbp-90]
       call      00007FFD5558DBB0
       test      eax,eax
       je        near ptr M01_L11
M01_L03:
       mov       dword ptr [rbp-48],1
       mov       rcx,[rbp+10]
       cmp       rbx,[rcx+10]
       jne       near ptr M01_L79
       mov       r14d,[rbp-44]
       mov       rdx,[rbx+8]
       cmp       esi,[rdx+8]
       jae       near ptr M01_L15
       mov       eax,esi
       mov       r15,[rdx+rax*8+10]
       test      r15,r15
       je        short M01_L06
M01_L04:
       cmp       r14d,[r15+18]
       je        near ptr M01_L12
M01_L05:
       mov       r15,[r15+10]
       test      r15,r15
       jne       short M01_L04
M01_L06:
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r12,[rax+40]
       test      r12,r12
       je        near ptr M01_L09
M01_L07:
       mov       r15,r12
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,[rbx+8]
       mov       edx,esi
       mov       r8,r15
       call      System.Runtime.CompilerServices.CastHelpers.LdelemaRef(System.Object[], IntPtr, Void*)
       mov       r15,rax
       mov       rcx,[rbx+8]
       cmp       esi,[rcx+8]
       jae       near ptr M01_L15
       mov       edx,esi
       mov       rsi,[rcx+rdx*8+10]
       lea       rcx,[r13+8]
       mov       rdx,[rbp-88]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r13+18],r14d
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r15
       mov       rdx,r13
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M01_L15
       mov       eax,edi
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       add       eax,1
       jo        near ptr M01_L16
       mov       [rcx],eax
       mov       rcx,[rbx+18]
       cmp       edi,[rcx+8]
       jae       near ptr M01_L15
       mov       eax,edi
       mov       ecx,[rcx+rax*4+10]
       mov       rax,[rbp+10]
       cmp       ecx,[rax+18]
       setg      r13b
       movzx     r13d,r13b
       mov       r15d,1
M01_L08:
       movzx     esi,r13b
       jmp       near ptr M01_L17
M01_L09:
       mov       rcx,rdx
       mov       rdx,7FFCF617FF10
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r12,rax
       jmp       near ptr M01_L07
M01_L10:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L11:
       mov       rcx,[rbp-90]
       call      qword ptr [7FFCF601C630]
       jmp       near ptr M01_L03
       nop       dword ptr [rax]
M01_L12:
       mov       rdx,[rcx]
       mov       rax,[rdx+30]
       mov       rax,[rax]
       mov       r11,[rax+48]
       test      r11,r11
       je        short M01_L13
       jmp       short M01_L14
M01_L13:
       mov       rcx,rdx
       mov       rdx,7FFCF61901D0
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M01_L14:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+8]
       mov       rdx,[r15+8]
       mov       r8,[rbp-88]
       call      qword ptr [r11]
       test      eax,eax
       mov       rcx,[rbp+10]
       je        near ptr M01_L05
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       near ptr M01_L08
M01_L15:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L16:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L17:
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M01_L78
M01_L18:
       test      esi,esi
       je        near ptr M01_L69
       xor       ecx,ecx
       mov       [rbp-4C],ecx
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rsi,[rcx+10]
       xor       edi,edi
       test      rsi,rsi
       je        near ptr M01_L61
       cmp       dword ptr [rsi+8],0
       jle       near ptr M01_L61
       jmp       short M01_L20
M01_L19:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M01_L67
       mov       [rbp-4C],ecx
       add       edi,1
       jo        near ptr M01_L67
       test      edi,edi
       jg        short M01_L24
M01_L20:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M01_L21
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L22
       jmp       short M01_L23
M01_L21:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L22:
       mov       dword ptr [rbp-54],1
       jmp       short M01_L19
M01_L23:
       mov       rcx,r14
       call      qword ptr [7FFCF601C630]
       jmp       short M01_L22
M01_L24:
       mov       rax,[rbp+10]
       cmp       rbx,[rax+10]
       jne       near ptr M01_L68
       xor       edx,edx
       xor       ecx,ecx
       mov       r9,[rbx+18]
       cmp       dword ptr [r9+8],0
       je        short M01_L26
M01_L25:
       mov       r9,[rbx+18]
       cmp       ecx,[r9+8]
       jae       near ptr M01_L66
       movsxd    r9,dword ptr [r9+rcx*4+10]
       add       rdx,r9
       jo        near ptr M01_L67
       add       ecx,1
       jo        near ptr M01_L67
       mov       r9,[rbx+18]
       mov       r9d,[r9+8]
       movsxd    r8,ecx
       cmp       r9,r8
       jg        short M01_L25
M01_L26:
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       shr       rcx,2
       cmp       rcx,rdx
       jg        near ptr M01_L59
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       mov       rcx,[rax]
       lea       r9,[rbp-60]
       mov       r8d,7FEFFFFF
       call      qword ptr [7FFCF612FF90]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]].TryComputeDoublePlusOne(Int32, Int32, Int32 ByRef)
       test      eax,eax
       je        short M01_L27
       mov       esi,[rbp-60]
       xor       edi,edi
       jmp       short M01_L28
M01_L27:
       mov       esi,7FEFFFFF
       mov       edi,1
M01_L28:
       mov       [rbp-50],edi
       mov       rcx,[rbx+10]
       mov       r14d,[rcx+8]
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       r13,[rcx+10]
       mov       r12d,1
       cmp       r14d,1
       jle       short M01_L34
       test      r13,r13
       je        near ptr M01_L40
       cmp       [r13+8],r14d
       jl        near ptr M01_L40
       jmp       short M01_L30
M01_L29:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M01_L67
       mov       [rbp-4C],ecx
       add       r12d,1
       jo        near ptr M01_L67
       cmp       r12d,r14d
       jge       short M01_L34
M01_L30:
       xor       ecx,ecx
       mov       [rbp-64],ecx
       mov       ecx,r12d
       mov       rdx,[r13+rcx*8+10]
       test      rdx,rdx
       je        short M01_L31
       mov       [rbp-0A0],rdx
       mov       rcx,rdx
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L32
       jmp       short M01_L33
M01_L31:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L32:
       mov       dword ptr [rbp-64],1
       jmp       short M01_L29
M01_L33:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF601C630]
       jmp       short M01_L32
M01_L34:
       mov       rax,[rbp+10]
       cmp       byte ptr [rax+1C],0
       je        short M01_L35
       mov       rdx,[rbx+10]
       cmp       dword ptr [rdx+8],400
       jl        near ptr M01_L45
M01_L35:
       mov       r14,[rbx+10]
M01_L36:
       mov       [rbp-98],r14
       mov       rax,[rbp+10]
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r8,[rdx+20]
       test      r8,r8
       je        near ptr M01_L48
       mov       rcx,r8
M01_L37:
       movsxd    rdx,esi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       r13d,[r14+8]
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       mov       rax,[rbp+10]
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r8,[rdx+40]
       test      r8,r8
       je        near ptr M01_L49
       mov       r14,[rbp-98]
M01_L38:
       xor       r10d,r10d
       jmp       near ptr M01_L52
M01_L39:
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        near ptr M01_L67
       mov       [rbp-4C],ecx
       add       r12d,1
       jo        near ptr M01_L67
       cmp       r12d,r14d
       jge       near ptr M01_L34
M01_L40:
       xor       ecx,ecx
       mov       [rbp-64],ecx
       cmp       r12d,[r13+8]
       jae       short M01_L43
       mov       ecx,r12d
       mov       rcx,[r13+rcx*8+10]
       mov       rdx,rcx
       test      rdx,rdx
       je        short M01_L41
       mov       [rbp-0A0],rdx
       mov       rcx,rdx
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L42
       jmp       short M01_L44
M01_L41:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L42:
       mov       dword ptr [rbp-64],1
       jmp       short M01_L39
M01_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L44:
       mov       rcx,[rbp-0A0]
       call      qword ptr [7FFCF601C630]
       jmp       short M01_L42
M01_L45:
       mov       rdx,[rbx+10]
       mov       edx,[rdx+8]
       imul      rdx,2
       jo        near ptr M01_L67
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       mov       rcx,[rbx+10]
       mov       ecx,[rcx+8]
       mov       [rsp+20],ecx
       mov       rcx,[rbx+10]
       mov       r8,r14
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFCF5E3DE48]; System.Array.Copy(System.Array, Int32, System.Array, Int32, Int32)
       mov       rcx,[rbx+10]
       mov       r13d,[rcx+8]
       mov       r12d,[r14+8]
       cmp       r12,r13
       jle       short M01_L47
M01_L46:
       mov       rcx,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       cmp       r13,r12
       jae       near ptr M01_L66
       lea       rcx,[r14+r13*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r13,1
       jo        near ptr M01_L67
       cmp       r12,r13
       jg        short M01_L46
M01_L47:
       jmp       near ptr M01_L36
M01_L48:
       mov       rdx,7FFCF617D408
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L37
M01_L49:
       mov       r14,[rbp-98]
       mov       rdx,7FFCF617FF10
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r8,rax
       jmp       near ptr M01_L38
M01_L50:
       mov       [rbp-70],r8
M01_L51:
       mov       rdi,[rbp-80]
       add       edi,1
       jo        near ptr M01_L67
       mov       r10,rdi
       mov       r8,[rbp-70]
       mov       r14,[rbp-98]
M01_L52:
       mov       rdx,[rbx+8]
       mov       ecx,[rdx+8]
       movsxd    r9,r10d
       cmp       rcx,r9
       jle       near ptr M01_L54
       cmp       r10d,[rdx+8]
       jae       near ptr M01_L66
       mov       [rbp-80],r10
       mov       r9,[rdx+r10*8+10]
       test      r9,r9
       je        short M01_L50
M01_L53:
       mov       r11,[r9+10]
       mov       [rbp-0B0],r11
       mov       [rbp-0A8],r9
       lea       rdx,[r9+18]
       mov       ecx,[rsi+8]
       mov       [rbp-74],ecx
       mov       edi,ecx
       mov       r14d,r13d
       mov       edx,[rdx]
       mov       eax,edx
       and       eax,7FFFFFFF
       cdq
       idiv      edi
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r14d
       mov       r14d,edx
       mov       [rbp-70],r8
       mov       rcx,r8
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0B8],rax
       mov       r8,[rbp-0A8]
       mov       rdx,[r8+8]
       mov       r8d,[r8+18]
       mov       [rbp-68],r8d
       cmp       edi,[rbp-74]
       jae       near ptr M01_L66
       mov       ecx,edi
       mov       r10,[rsi+rcx*8+10]
       mov       [rbp-0C0],r10
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0B8]
       mov       ecx,[rbp-68]
       mov       [rax+18],ecx
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    rdx,edi
       mov       rcx,rsi
       mov       r8,[rbp-0B8]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       cmp       r14d,[r12+8]
       jae       near ptr M01_L66
       mov       eax,r14d
       lea       rax,[r12+rax*4+10]
       mov       edx,[rax]
       add       edx,1
       jo        near ptr M01_L67
       mov       [rax],edx
       mov       rdi,[rbp-0B0]
       test      rdi,rdi
       mov       r9,rdi
       je        near ptr M01_L51
       mov       r8,[rbp-70]
       jmp       near ptr M01_L53
M01_L54:
       mov       ecx,[rsi+8]
       mov       ebx,ecx
       cmp       dword ptr [rbp-50],0
       je        short M01_L55
       mov       ecx,7FFFFFFF
       jmp       short M01_L56
M01_L55:
       mov       eax,ebx
       cdq
       idiv      r13d
       mov       ecx,1
       cmp       eax,1
       cmovg     ecx,eax
M01_L56:
       mov       rax,[rbp+10]
       mov       [rax+18],ecx
       mov       rcx,[rax]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+28]
       test      rdx,rdx
       je        short M01_L58
M01_L57:
       mov       rcx,rdx
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp+10]
       lea       rcx,[rax+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp+10]
       jmp       near ptr M01_L68
M01_L58:
       mov       rdx,7FFCF617D650
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       short M01_L57
M01_L59:
       movsxd    rcx,dword ptr [rax+18]
       imul      rcx,2
       jo        near ptr M01_L67
       mov       edx,7FFFFFFF
       cmp       rcx,7FFFFFFF
       cmovg     rcx,rdx
       movsxd    rdx,ecx
       cmp       rcx,rdx
       jne       short M01_L67
       mov       [rax+18],ecx
       jmp       short M01_L68
M01_L60:
       mov       edx,[rbp-4C]
       add       edx,1
       jo        short M01_L67
       mov       [rbp-4C],edx
       add       edi,1
       jo        short M01_L67
       test      edi,edi
       jg        near ptr M01_L24
M01_L61:
       xor       ecx,ecx
       mov       [rbp-54],ecx
       cmp       edi,[rsi+8]
       jae       short M01_L64
       mov       ecx,edi
       mov       r14,[rsi+rcx*8+10]
       test      r14,r14
       je        short M01_L62
       mov       rcx,r14
       call      00007FFD5558DBB0
       test      eax,eax
       jne       short M01_L63
       jmp       short M01_L65
M01_L62:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L63:
       mov       dword ptr [rbp-54],1
       jmp       short M01_L60
M01_L64:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L65:
       mov       rcx,r14
       call      qword ptr [7FFCF601C630]
       jmp       short M01_L63
M01_L66:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L67:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L68:
       xor       ebx,ebx
       cmp       dword ptr [rbp-4C],0
       jg        short M01_L73
M01_L69:
       mov       eax,r15d
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L70:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L71:
       mov       rcx,rdx
       mov       rdx,7FFCF617FD98
       call      qword ptr [7FFCF58EC5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L00
M01_L72:
       add       ebx,1
       jo        near ptr M01_L82
       cmp       ebx,[rbp-4C]
       jge       short M01_L69
M01_L73:
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       near ptr M01_L81
       mov       edx,ebx
       mov       rsi,[rcx+rdx*8+10]
       test      rsi,rsi
       je        short M01_L70
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M01_L72
       jmp       near ptr M01_L80
M01_L74:
       call      qword ptr [7FFCF5B0E328]
       mov       ecx,2664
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
       call      qword ptr [7FFCF6017048]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFCF6017060]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L75:
       xor       eax,eax
       jmp       near ptr M01_L01
M01_L76:
       mov       rcx,rax
       mov       rdx,rsi
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+18]
       jmp       near ptr M01_L01
M01_L77:
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [r11]
       jmp       near ptr M01_L01
M01_L78:
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF6017228]
       jmp       near ptr M01_L18
M01_L79:
       call      M01_L83
       jmp       near ptr M01_L02
M01_L80:
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF6017228]
       jmp       near ptr M01_L72
M01_L81:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L82:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L83:
       sub       rsp,28
       cmp       dword ptr [rbp-48],0
       je        short M01_L84
       cmp       qword ptr [rbp-90],0
       je        short M01_L85
       mov       rcx,[rbp-90]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M01_L84
       mov       ecx,eax
       mov       rdx,[rbp-90]
       call      qword ptr [7FFCF6017228]
M01_L84:
       nop
       add       rsp,28
       ret
M01_L85:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-54],0
       je        short M01_L86
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M01_L87
       mov       [rbp-4C],ecx
M01_L86:
       add       rsp,28
       ret
M01_L87:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-64],0
       je        short M01_L88
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M01_L89
       mov       [rbp-4C],ecx
M01_L88:
       add       rsp,28
       ret
M01_L89:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-54],0
       je        short M01_L90
       mov       ecx,[rbp-4C]
       add       ecx,1
       jo        short M01_L91
       mov       [rbp-4C],ecx
M01_L90:
       add       rsp,28
       ret
M01_L91:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       dword ptr [rbp-64],0
       je        short M01_L92
       mov       edx,[rbp-4C]
       add       edx,1
       jo        short M01_L93
       mov       [rbp-4C],edx
M01_L92:
       add       rsp,28
       ret
M01_L93:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       xor       ebx,ebx
       cmp       ebx,[rbp-4C]
       jge       short M01_L97
M01_L94:
       mov       rax,[rbp+10]
       mov       rcx,[rax+10]
       mov       rcx,[rcx+10]
       cmp       ebx,[rcx+8]
       jae       short M01_L98
       mov       edx,ebx
       mov       rsi,[rcx+rdx*8+10]
       test      rsi,rsi
       je        short M01_L96
       mov       rcx,rsi
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M01_L95
       mov       ecx,eax
       mov       rdx,rsi
       call      qword ptr [7FFCF6017228]
M01_L95:
       add       ebx,1
       jo        short M01_L99
       cmp       ebx,[rbp-4C]
       jl        short M01_L94
       jmp       short M01_L97
M01_L96:
       xor       ecx,ecx
       call      qword ptr [7FFCF6017120]
       int       3
M01_L97:
       add       rsp,28
       ret
M01_L98:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L99:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2937
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       mov       rax,[rcx+90]
       mov       [rax+4C],dl
       ret
; Total bytes of code 11
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryRemove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       xor       eax,eax
       mov       [rbp-2C],eax
       test      rdx,rdx
       je        near ptr M00_L14
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,20B13000068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,7E607A58
       mov       ebx,5DDBEEA
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L27
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF613ED60]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF613DAA0]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5861358
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       eax,eax
M00_L15:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       mov       [rcx+4C],al
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jb        short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5861350
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF613EE68]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L28
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L28
       nop
       mov       eax,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L29
       cmp       qword ptr [rbp-50],0
       je        short M00_L30
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L29
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF613EE68]
M00_L29:
       nop
       add       rsp,28
       ret
M00_L30:
       xor       ecx,ecx
       call      qword ptr [7FFCF613ED60]
       int       3
; Total bytes of code 980
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+90]
       mov       [rbp+10],rcx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rbx,rax
       mov       rcx,rsp
       mov       [rbp-58],rcx
       mov       rcx,rbp
       mov       [rbp-48],rcx
       lea       rcx,[rbp+10]
       mov       rax,7FFCF5958230
       mov       [rbp-60],rax
       lea       rax,[M01_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7FFD5558DFF0
       call      rax
M01_L00:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M01_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M01_L01:
       mov       rax,[rbp-68]
       mov       [rbx+8],rax
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 154
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryRemove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       xor       eax,eax
       mov       [rbp-2C],eax
       test      rdx,rdx
       je        near ptr M00_L14
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,20717000068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,0A90758A3
       mov       ebx,0A3C92CA8
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L27
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EDA8]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF612FD08]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5851500
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       eax,eax
M00_L15:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       mov       [rcx+4C],al
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jb        short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF58514F8
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF612EEB0]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L28
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L28
       nop
       mov       eax,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L29
       cmp       qword ptr [rbp-50],0
       je        short M00_L30
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L29
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF612EEB0]
M00_L29:
       nop
       add       rsp,28
       ret
M00_L30:
       xor       ecx,ecx
       call      qword ptr [7FFCF612EDA8]
       int       3
; Total bytes of code 980
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+90]
       mov       [rbp+10],rcx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rbx,rax
       mov       rcx,rsp
       mov       [rbp-58],rcx
       mov       rcx,rbp
       mov       [rbp-48],rcx
       lea       rcx,[rbp+10]
       mov       rax,7FFCF5948230
       mov       [rbp-60],rax
       lea       rax,[M01_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7FFD5558DFF0
       call      rax
M01_L00:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FFD55843B10],0
       je        short M01_L01
       call      qword ptr [7FFD55832648]; CORINFO_HELP_STOP_FOR_GC
M01_L01:
       mov       rax,[rbp-68]
       mov       [rbx+8],rax
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 154
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryRemove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       xor       eax,eax
       mov       [rbp-2C],eax
       test      rdx,rdx
       je        near ptr M00_L14
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L18
       mov       r9,239FF400068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,3761C6
       mov       ebx,0FE28E750
       cmp       r10d,8
       jb        near ptr M00_L16
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L17
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L27
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F2D0]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF610E9A0]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5851448
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       eax,eax
M00_L15:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       mov       [rcx+4C],al
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       cmp       r10d,4
       jb        short M00_L19
M00_L17:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L18:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5851440
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF610E9B8]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L28
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L28
       nop
       mov       eax,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L29
       cmp       qword ptr [rbp-50],0
       je        short M00_L30
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L29
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF610E9B8]
M00_L29:
       nop
       add       rsp,28
       ret
M00_L30:
       xor       ecx,ecx
       call      qword ptr [7FFCF610F2D0]
       int       3
; Total bytes of code 980
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Collections.Generic.Concurrent.ConcurrentHashSetMutatingCollectionBenchmark.TryRemove()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp-48],xmm4
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp+10],rcx
       mov       r8,[rcx+2F0]
       mov       [rbp-38],r8
       mov       rdx,[rcx+50]
       mov       [rbp-40],rdx
       cmp       [r8],r8b
       xor       eax,eax
       mov       [rbp-2C],eax
       test      rdx,rdx
       je        near ptr M00_L14
       mov       rax,[r8+8]
       mov       [rbp-48],rax
       mov       r10,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],r10
       jne       near ptr M00_L23
       mov       rax,[rbp-48]
       mov       r10,[rdx+28]
       test      r10,r10
       je        near ptr M00_L16
       mov       r9,1E200000068
       mov       r9,[r9]
       mov       r11,offset MT_System.OrdinalCaseSensitiveComparer
       cmp       [r9],r11
       jne       near ptr M00_L22
       lea       r9,[r10+0C]
       mov       r10d,[r10+8]
       add       r10d,r10d
       mov       r11d,0BCD8CFD0
       mov       ebx,0E1064244
       cmp       r10d,8
       jb        near ptr M00_L17
       mov       esi,r10d
       shr       esi,3
M00_L00:
       add       r11d,[r9]
       mov       edi,[r9+4]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       add       edi,r11d
       mov       r11d,ebx
       xor       r11d,edi
       rol       edi,14
       add       edi,r11d
       rol       r11d,9
       xor       r11d,edi
       rol       edi,1B
       add       edi,r11d
       rol       r11d,13
       mov       ebx,edi
       add       r9,8
       dec       esi
       mov       ecx,ebx
       mov       ebx,r11d
       mov       r11d,ecx
       jne       short M00_L00
       test      r10b,4
       jne       near ptr M00_L18
M00_L01:
       mov       esi,r10d
       and       rsi,7
       mov       r9d,[r9+rsi-4]
       shr       r9d,8
       or        r9d,80000000
       not       r10d
       shl       r10d,3
       shrx      r10d,r9d,r10d
M00_L02:
       add       r10d,r11d
       mov       r9d,ebx
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r9d,r10d
       rol       r10d,14
       add       r10d,r9d
       rol       r9d,9
       xor       r9d,r10d
       rol       r10d,1B
       add       r10d,r9d
       rol       r9d,13
       xor       r10d,r9d
M00_L03:
       mov       [rbp-24],r10d
M00_L04:
       mov       r8,[rbp-38]
       mov       rbx,[r8+10]
       mov       rsi,[rbx+8]
       mov       rcx,[rbx+10]
       mov       r10d,[rsi+8]
       mov       r9d,[rcx+8]
       mov       r11d,r9d
       mov       eax,[rbp-24]
       and       eax,7FFFFFFF
       cdq
       idiv      r10d
       mov       edi,edx
       mov       eax,edi
       cdq
       idiv      r11d
       mov       r14d,edx
       cmp       r14d,r9d
       jae       near ptr M00_L27
       mov       eax,r14d
       mov       rcx,[rcx+rax*8+10]
       mov       [rbp-50],rcx
       xor       ecx,ecx
       mov       [rbp-28],ecx
       cmp       qword ptr [rbp-50],0
       je        short M00_L08
       mov       rcx,[rbp-50]
       call      00007FFD5558DBB0
       test      eax,eax
       je        short M00_L09
M00_L05:
       mov       dword ptr [rbp-28],1
       mov       r8,[rbp-38]
       cmp       rbx,[r8+10]
       jne       near ptr M00_L25
       cmp       edi,[rsi+8]
       jae       near ptr M00_L11
       mov       edx,edi
       lea       rsi,[rsi+rdx*8+10]
       mov       rdi,[rsi]
       test      rdi,rdi
       je        near ptr M00_L13
M00_L06:
       mov       edx,[rbp-24]
       cmp       edx,[rdi+18]
       je        short M00_L10
M00_L07:
       lea       rsi,[rdi+10]
       mov       rdi,[rdi+10]
       test      rdi,rdi
       jne       short M00_L06
       jmp       short M00_L13
M00_L08:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FE7888]
       int       3
M00_L09:
       mov       rcx,[rbp-50]
       call      qword ptr [7FFCF5FE6B50]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       short M00_L05
M00_L10:
       mov       rdx,[rdi+8]
       mov       rcx,[rbp-48]
       mov       r8,[rbp-40]
       mov       r11,7FFCF5831630
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L07
       mov       rdx,[rdi+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rcx,[rbx+18]
       cmp       r14d,[rcx+8]
       jae       short M00_L11
       mov       eax,r14d
       lea       rcx,[rcx+rax*4+10]
       mov       eax,[rcx]
       sub       eax,1
       jo        short M00_L12
       mov       [rcx],eax
       mov       dword ptr [rbp-2C],1
       jmp       near ptr M00_L26
M00_L11:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L12:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L13:
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       jne       near ptr M00_L24
M00_L14:
       xor       eax,eax
M00_L15:
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       mov       [rcx+4C],al
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L16:
       xor       r10d,r10d
       jmp       near ptr M00_L03
M00_L17:
       cmp       r10d,4
       jb        short M00_L19
M00_L18:
       add       r11d,[r9]
       xor       ebx,r11d
       rol       r11d,14
       add       r11d,ebx
       rol       ebx,9
       xor       ebx,r11d
       rol       r11d,1B
       add       r11d,ebx
       rol       ebx,13
       jmp       near ptr M00_L01
M00_L19:
       mov       esi,80
       test      r10b,1
       je        short M00_L20
       mov       esi,r10d
       and       rsi,2
       movzx     esi,byte ptr [r9+rsi]
       or        esi,8000
M00_L20:
       test      r10b,2
       je        short M00_L21
       shl       esi,10
       movzx     r10d,word ptr [r9]
       or        esi,r10d
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L21:
       mov       r10d,esi
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,r9
       mov       rdx,r10
       mov       r10,[r9]
       mov       r10,[r10+48]
       call      qword ptr [r10+18]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L23:
       mov       rax,[rbp-48]
       mov       rcx,rax
       mov       r11,7FFCF5831628
       call      qword ptr [r11]
       mov       r10d,eax
       mov       rax,[rbp-48]
       jmp       near ptr M00_L03
M00_L24:
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF5FE6B68]
       jmp       near ptr M00_L14
M00_L25:
       call      M00_L28
       jmp       near ptr M00_L04
M00_L26:
       call      M00_L28
       nop
       mov       eax,[rbp-2C]
       jmp       near ptr M00_L15
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       sub       rsp,28
       cmp       dword ptr [rbp-28],0
       je        short M00_L29
       cmp       qword ptr [rbp-50],0
       je        short M00_L30
       mov       rcx,[rbp-50]
       call      00007FFD5558DAD0
       test      eax,eax
       je        short M00_L29
       mov       ecx,eax
       mov       rdx,[rbp-50]
       call      qword ptr [7FFCF5FE6B68]
M00_L29:
       nop
       add       rsp,28
       ret
M00_L30:
       xor       ecx,ecx
       call      qword ptr [7FFCF5FE7888]
       int       3
; Total bytes of code 980
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFD433C9038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```

