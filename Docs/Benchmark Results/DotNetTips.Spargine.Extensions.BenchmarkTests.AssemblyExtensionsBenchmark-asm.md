## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark.GetAllInterfaces()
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
       xor       eax,eax
       mov       [rbp-68],rax
       mov       rbx,rcx
       mov       rcx,offset MT_System.Collections.Generic.List<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,25698C01B88
       mov       rdx,[rcx]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,25698C00D48
       mov       rcx,[rcx]
       call      qword ptr [7FFD6E557408]; DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper.GetLoadableTypes(System.Reflection.Assembly)
       mov       rdi,rax
       xor       r14d,r14d
       cmp       [rdi+8],r14d
       jg        near ptr M00_L09
M00_L00:
       mov       rdx,rsi
       mov       rcx,7FFD6E7CF390
       xor       r8d,r8d
       call      qword ptr [7FFD6E2A7330]; System.Linq.Enumerable.Distinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rdx,rax
       mov       rcx,7FFD6E581610
       call      qword ptr [7FFD6E355260]; DotNetTips.Spargine.Extensions.EnumerableExtensions.ToReadOnlyCollection[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-68],rax
       mov       rcx,[rbx+90]
       lea       r8,[rbp-68]
       mov       rdx,7FFD6E8978C0
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E72D728]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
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
M00_L01:
       call      qword ptr [7FFD6DF17C30]; System.RuntimeType.InitializeCache()
       mov       r13,rax
M00_L02:
       cmp       [r13],r13b
       lea       r15,[r13+58]
       mov       rcx,[r15]
       test      rcx,rcx
       je        near ptr M00_L10
M00_L03:
       cmp       byte ptr [rcx+18],0
       je        near ptr M00_L11
       mov       r15,[rcx+8]
M00_L04:
       test      r15,r15
       je        near ptr M00_L12
       lea       r13,[r15+10]
       mov       r15d,[r15+8]
M00_L05:
       test      r15d,r15d
       jne       near ptr M00_L13
       mov       rdx,25698C00208
       mov       r12,[rdx]
M00_L06:
       test      r12,r12
       je        near ptr M00_L71
       mov       rdx,r12
       mov       rcx,offset MT_System.Collections.Generic.ICollection<System.Type>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       r15,rax
       test      r15,r15
       je        near ptr M00_L35
       mov       r12,[r15]
       mov       rcx,offset MT_System.Type[]
       cmp       r12,rcx
       jne       near ptr M00_L50
       mov       r13d,[r15+8]
M00_L07:
       test      r13d,r13d
       jg        near ptr M00_L15
M00_L08:
       inc       r14d
       cmp       [rdi+8],r14d
       jle       near ptr M00_L00
M00_L09:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L76
       mov       rcx,[rdi+r14*8+10]
       mov       rax,offset MT_System.RuntimeType
       cmp       [rcx],rax
       jne       near ptr M00_L49
       cmp       qword ptr [rcx+10],0
       je        near ptr M00_L01
       mov       rax,[rcx+10]
       mov       r15,[rax]
       test      r15,r15
       je        near ptr M00_L01
       mov       r13,r15
       jmp       near ptr M00_L02
M00_L10:
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache+MemberInfoCache<System.RuntimeType>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r15
       mov       rdx,r12
       xor       r8d,r8d
       call      00007FFDCDB357D0
       mov       rcx,rax
       test      rcx,rcx
       jne       near ptr M00_L03
       mov       rcx,r12
       jmp       near ptr M00_L03
M00_L11:
       xor       edx,edx
       xor       r8d,r8d
       mov       r9d,5
       call      qword ptr [7FFD6DF1D2C0]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
       mov       r15,rax
       jmp       near ptr M00_L04
M00_L12:
       xor       r13d,r13d
       xor       r15d,r15d
       jmp       near ptr M00_L05
M00_L13:
       mov       edx,r15d
       mov       rcx,offset MT_System.Type[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       lea       rcx,[r12+10]
       mov       r8d,r15d
       shl       r8,3
       cmp       r8,4000
       ja        near ptr M00_L48
       mov       rdx,r13
       call      00007FFDCDB106F0
       cmp       dword ptr [7FFDCDE53B10],0
       jne       near ptr M00_L47
M00_L14:
       jmp       near ptr M00_L06
M00_L15:
       mov       rdx,[rsi+8]
       mov       edx,[rdx+8]
       sub       edx,[rsi+10]
       cmp       edx,r13d
       jl        near ptr M00_L17
M00_L16:
       mov       rax,[rsi+8]
       mov       [rbp-80],rax
       mov       edx,[rsi+10]
       mov       [rbp-3C],edx
       mov       rcx,offset MT_System.Type[]
       cmp       r12,rcx
       jne       near ptr M00_L68
       mov       r8d,[r15+8]
       mov       [rbp-48],r8d
       test      rax,rax
       je        near ptr M00_L46
       mov       r10,r12
       mov       r9,[rax]
       mov       [rbp-70],r9
       mov       rcx,offset MT_System.Type[]
       cmp       r9,rcx
       jne       near ptr M00_L23
       cmp       dword ptr [r10+4],18
       jne       near ptr M00_L23
       test      edx,edx
       jl        near ptr M00_L23
       cmp       r8d,[r15+8]
       ja        near ptr M00_L23
       lea       ecx,[rdx+r8]
       cmp       ecx,[rax+8]
       mov       edx,[rbp-3C]
       mov       r8d,[rbp-48]
       ja        near ptr M00_L23
       movzx     ecx,word ptr [MT_System.Type[]]
       mov       r8d,r8d
       imul      r8,rcx
       add       r15,10
       mov       edx,edx
       imul      rcx,rdx
       lea       rcx,[rax+rcx+10]
       test      dword ptr [r10],1000000
       je        near ptr M00_L34
       cmp       r8,4000
       ja        near ptr M00_L65
       mov       rdx,r15
       call      00007FFDCDB106F0
       cmp       dword ptr [7FFDCDE53B10],0
       je        near ptr M00_L30
       jmp       near ptr M00_L64
M00_L17:
       mov       edx,r13d
       add       edx,[rsi+10]
       jo        near ptr M00_L77
       mov       rcx,[rsi+8]
       cmp       dword ptr [rcx+8],0
       jne       near ptr M00_L22
       mov       ecx,4
M00_L18:
       cmp       ecx,7FFFFFC7
       ja        near ptr M00_L51
M00_L19:
       cmp       ecx,edx
       jl        near ptr M00_L52
M00_L20:
       cmp       ecx,[rsi+10]
       jl        near ptr M00_L72
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       je        near ptr M00_L16
       test      ecx,ecx
       jle       near ptr M00_L63
       mov       edx,ecx
       mov       rcx,offset MT_System.Type[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-88],rax
       cmp       dword ptr [rsi+10],0
       jle       near ptr M00_L21
       mov       rcx,[rsi+8]
       mov       rdx,rcx
       mov       [rbp-90],rdx
       mov       r10d,[rsi+10]
       mov       [rbp-44],r10d
       test      rdx,rdx
       je        near ptr M00_L60
       mov       rcx,[rdx]
       cmp       rcx,[rax]
       jne       near ptr M00_L57
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L56
       cmp       r10d,[rdx+8]
       ja        near ptr M00_L55
       cmp       r10d,[rax+8]
       ja        near ptr M00_L54
       mov       r8d,r10d
       movzx     r10d,word ptr [rcx]
       imul      r8,r10
       add       rdx,10
       lea       r10,[rax+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L59
       mov       rax,[rbp-88]
       cmp       r8,4000
       ja        near ptr M00_L58
       mov       rcx,r10
       call      00007FFDCDB106F0
       cmp       dword ptr [7FFDCDE53B10],0
       jne       near ptr M00_L53
       mov       rax,[rbp-88]
M00_L21:
       lea       rcx,[rsi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L16
M00_L22:
       mov       rcx,[rsi+8]
       mov       ecx,[rcx+8]
       add       ecx,ecx
       jmp       near ptr M00_L18
M00_L23:
       cmp       r12,r9
       jne       short M00_L24
       jmp       short M00_L27
M00_L24:
       mov       rcx,r12
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       near ptr M00_L66
       mov       r10d,1
M00_L25:
       mov       rcx,r9
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       near ptr M00_L67
       mov       r11d,1
M00_L26:
       cmp       r10d,r11d
       jne       near ptr M00_L73
M00_L27:
       mov       rcx,r15
       call      qword ptr [7FFD6E72F5B8]
       mov       [rbp-5C],eax
       test      eax,eax
       jne       near ptr M00_L31
       xor       edx,edx
M00_L28:
       mov       [rbp-58],edx
       xor       ecx,ecx
       mov       r8,2972DAC0C28
       call      qword ptr [7FFD6E72E7F0]
       mov       ecx,[rbp-58]
       mov       eax,ecx
       neg       eax
       mov       [rbp-4C],eax
       test      eax,eax
       jl        near ptr M00_L74
       mov       rcx,r15
       call      qword ptr [7FFD6E72F5E8]
       mov       r10d,[rbp-48]
       mov       ecx,r10d
       add       ecx,[rbp-4C]
       cmp       rax,rcx
       jb        near ptr M00_L74
       mov       rcx,[rbp-80]
       xor       edx,edx
       call      qword ptr [7FFD6E556F70]; System.Array.GetLowerBound(Int32)
       mov       [rbp-50],eax
       mov       ecx,[rbp-3C]
       mov       edx,eax
       mov       r8,2972DAC0C58
       call      qword ptr [7FFD6E72E7F0]
       mov       eax,[rbp-3C]
       sub       eax,[rbp-50]
       mov       [rbp-54],eax
       test      eax,eax
       jl        near ptr M00_L75
       mov       rcx,[rbp-80]
       call      qword ptr [7FFD6E72F5E8]
       mov       r10d,[rbp-48]
       mov       ecx,r10d
       add       ecx,[rbp-54]
       cmp       rax,rcx
       jb        near ptr M00_L75
       mov       rcx,[rbp-70]
       cmp       r12,rcx
       je        short M00_L29
       mov       rcx,r15
       mov       rdx,[rbp-80]
       call      qword ptr [7FFD6E556FA0]; System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       jne       near ptr M00_L32
M00_L29:
       movzx     ecx,word ptr [MT_System.Type[]]
       mov       r12d,[rbp-48]
       imul      r12,rcx
       mov       eax,[rbp-4C]
       imul      rax,rcx
       lea       r15,[r15+rax+10]
       mov       eax,[rbp-54]
       imul      rcx,rax
       mov       rax,[rbp-80]
       lea       rax,[rax+rcx+10]
       mov       [rbp-98],rax
       mov       rcx,offset MT_System.Type[]
       call      qword ptr [7FFD6E72F600]
       test      eax,eax
       je        short M00_L33
       mov       rcx,[rbp-98]
       mov       rdx,r15
       mov       r8,r12
       call      qword ptr [7FFD6DF157A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
M00_L30:
       add       [rsi+10],r13d
       inc       dword ptr [rsi+14]
       jmp       near ptr M00_L08
M00_L31:
       mov       rcx,r15
       call      qword ptr [7FFD6E72F5D0]
       movsxd    rdx,dword ptr [rbp-5C]
       mov       edx,[rax+rdx*4]
       mov       eax,edx
       mov       edx,eax
       jmp       near ptr M00_L28
M00_L32:
       mov       r12d,[rbp-48]
       mov       [rsp+20],r12d
       mov       [rsp+28],eax
       mov       rcx,r15
       mov       edx,[rbp-4C]
       mov       r8,[rbp-80]
       mov       r9d,[rbp-54]
       call      qword ptr [7FFD6E72F498]
       jmp       short M00_L30
M00_L33:
       mov       rcx,[rbp-98]
       mov       rdx,r15
       mov       r8,r12
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L30
M00_L34:
       mov       rdx,r15
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L30
M00_L35:
       mov       rcx,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [r12],rcx
       jne       near ptr M00_L69
       mov       rcx,r12
       call      qword ptr [7FFD6E13FB28]; System.Linq.Enumerable+Iterator`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
M00_L36:
       mov       [rbp-78],rax
       cmp       qword ptr [rbp-78],0
       je        near ptr M00_L42
       mov       rcx,[rbp-78]
       mov       rax,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [rcx],rax
       jne       short M00_L42
M00_L37:
       mov       rcx,[rbp-78]
       call      qword ptr [7FFD6E2E3730]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].MoveNext()
       test      eax,eax
       je        near ptr M00_L45
       mov       rcx,[rbp-78]
       mov       rdx,[rcx+8]
       mov       rcx,rsi
       call      qword ptr [7FFD6E003598]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       jmp       short M00_L37
M00_L38:
       mov       rcx,[rbp-78]
       mov       r11,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [rcx],r11
       jne       short M00_L44
       mov       rcx,[rbp-78]
       mov       rdx,[rcx+8]
M00_L39:
       mov       rcx,rsi
       call      qword ptr [7FFD6E003598]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M00_L40:
       mov       rcx,[rbp-78]
       mov       rax,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [rcx],rax
       jne       short M00_L43
       mov       rcx,[rbp-78]
       call      qword ptr [7FFD6E2E3730]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].MoveNext()
M00_L41:
       test      eax,eax
       jne       short M00_L38
       jmp       short M00_L45
M00_L42:
       mov       rcx,[rbp-78]
       cmp       [rcx],ecx
       jmp       short M00_L40
M00_L43:
       mov       rcx,[rbp-78]
       mov       r11,7FFD6DE60B18
       call      qword ptr [r11]
       jmp       short M00_L41
M00_L44:
       mov       rcx,[rbp-78]
       mov       r11,7FFD6DE60B20
       call      qword ptr [r11]
       mov       rdx,rax
       jmp       short M00_L39
M00_L45:
       mov       rcx,[rbp-78]
       mov       rax,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [rcx],rax
       jne       near ptr M00_L70
       mov       rcx,[rbp-78]
       call      qword ptr [7FFD6E2E3728]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].Dispose()
       jmp       near ptr M00_L08
M00_L46:
       mov       ecx,145
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       rcx,rax
       call      qword ptr [7FFD6E4BEC28]
       int       3
M00_L47:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L14
M00_L48:
       mov       rdx,r13
       call      qword ptr [7FFD6E55C600]
       jmp       near ptr M00_L14
M00_L49:
       mov       rax,[rcx]
       mov       rax,[rax+98]
       call      qword ptr [rax+38]
       mov       r12,rax
       jmp       near ptr M00_L06
M00_L50:
       mov       rcx,r15
       mov       r11,7FFD6DE60B30
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M00_L07
M00_L51:
       mov       ecx,7FFFFFC7
       jmp       near ptr M00_L19
M00_L52:
       mov       ecx,edx
       jmp       near ptr M00_L20
M00_L53:
       call      CORINFO_HELP_POLL_GC
       mov       rax,[rbp-88]
       jmp       near ptr M00_L21
M00_L54:
       jmp       short M00_L61
M00_L55:
       jmp       short M00_L61
M00_L56:
       jmp       short M00_L61
M00_L57:
       jmp       short M00_L61
M00_L58:
       mov       rcx,r10
       call      qword ptr [7FFD6E55C600]
       mov       rax,[rbp-88]
       jmp       near ptr M00_L21
M00_L59:
       mov       rcx,r10
       call      qword ptr [7FFD6DF15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,[rbp-88]
       jmp       near ptr M00_L21
M00_L60:
       xor       ecx,ecx
       mov       [rbp-40],ecx
       jmp       short M00_L62
M00_L61:
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFD6E556F70]; System.Array.GetLowerBound(Int32)
       mov       [rbp-40],eax
       mov       rax,[rbp-88]
M00_L62:
       mov       rcx,rax
       xor       edx,edx
       call      qword ptr [7FFD6E556F70]; System.Array.GetLowerBound(Int32)
       mov       r9d,eax
       mov       ecx,[rbp-44]
       mov       [rsp+20],ecx
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,[rbp-90]
       mov       edx,[rbp-40]
       mov       r8,[rbp-88]
       call      qword ptr [7FFD6E556F88]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       mov       rax,[rbp-88]
       jmp       near ptr M00_L21
M00_L63:
       mov       rcx,25698C01B88
       mov       rdx,[rcx]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L16
M00_L64:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L30
M00_L65:
       mov       rdx,r15
       call      qword ptr [7FFD6E55C600]
       jmp       near ptr M00_L30
M00_L66:
       mov       r10d,ecx
       jmp       near ptr M00_L25
M00_L67:
       mov       r11d,ecx
       jmp       near ptr M00_L26
M00_L68:
       mov       rcx,r15
       mov       r8d,edx
       mov       rdx,rax
       mov       r11,7FFD6DE60B38
       call      qword ptr [r11]
       jmp       near ptr M00_L30
M00_L69:
       mov       rcx,r12
       mov       r11,7FFD6DE60B10
       call      qword ptr [r11]
       jmp       near ptr M00_L36
M00_L70:
       mov       rcx,[rbp-78]
       mov       r11,7FFD6DE60B28
       call      qword ptr [r11]
       jmp       near ptr M00_L08
M00_L71:
       mov       ecx,17
       call      qword ptr [7FFD6E13C228]
       int       3
M00_L72:
       mov       ecx,7
       mov       edx,0F
       call      qword ptr [7FFD6E4BC468]
       int       3
M00_L73:
       mov       rcx,offset MT_System.RankException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFD6E72F438]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6E72F450]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L74:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFD6E72F468]
       mov       rsi,rax
       mov       ecx,12D
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFD6E2A6310]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L75:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFD6E72F480]
       mov       rbx,rax
       mov       ecx,145
       mov       rdx,7FFD6DE54000
       call      qword ptr [7FFD6E137798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFD6E2A6310]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L76:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L77:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       qword ptr [rbp-78],0
       je        short M00_L79
       mov       rcx,[rbp-78]
       mov       rax,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [rcx],rax
       jne       short M00_L78
       mov       rcx,[rbp-78]
       call      qword ptr [7FFD6E2E3728]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].Dispose()
       jmp       short M00_L79
M00_L78:
       mov       rcx,[rbp-78]
       mov       r11,7FFD6DE60B28
       call      qword ptr [r11]
M00_L79:
       nop
       add       rsp,38
       ret
; Total bytes of code 2565
```
```assembly
; DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper.GetLoadableTypes(System.Reflection.Assembly)
; 		assembly = assembly.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return assembly.GetTypes();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			return [.. ex.Types
; 			^^^^^^^^^^^^^^^^^^^
; 				.Where(static type => type is not null)
; 				                                       
; 				.Cast<Type>()];
; 				               
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,28
       lea       rbp,[rsp+40]
       test      rcx,rcx
       je        short M01_L03
       mov       rax,offset MT_System.Reflection.RuntimeAssembly
       cmp       [rcx],rax
       jne       short M01_L01
       call      qword ptr [7FFD6E050218]; System.Reflection.Assembly.GetTypes()
M01_L00:
       mov       [rbp-20],rax
       jmp       short M01_L02
M01_L01:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       jmp       short M01_L00
M01_L02:
       mov       rax,[rbp-20]
       add       rsp,28
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M01_L03:
       call      qword ptr [7FFD6E4BF1C8]
       mov       ecx,5F
       mov       rdx,7FFD6E312650
       call      qword ptr [7FFD6E137798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFD6E1E4F28
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF17840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,0D
       mov       rdx,7FFD6E312650
       call      qword ptr [7FFD6E137798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF17840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFD6E72F570]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFD6E4BEA90]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E5574F8]
       mov       rbx,rax
       test      byte ptr [7FFD6E581A98],1
       jne       short M01_L04
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper+<>c
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L04:
       mov       rsi,25698C01F98
       mov       r8,[rsi]
       test      r8,r8
       jne       short M01_L05
       mov       rcx,offset MT_System.Func<System.Type, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,25698C01F90
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFD6E5534E0
       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,rsi
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       r8,rdi
M01_L05:
       mov       rdx,rbx
       mov       rcx,7FFD6E581BE8
       call      qword ptr [7FFD6E2A47C8]; System.Linq.Enumerable.Where[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       mov       rdx,rax
       mov       rcx,7FFD6E581D00
       call      qword ptr [7FFD6E557498]
       mov       rdx,rax
       mov       rcx,7FFD6E581D88
       call      qword ptr [7FFD6E2A6B50]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-20],rax
       lea       rax,[M01_L02]
       add       rsp,28
       ret
; Total bytes of code 414
```
```assembly
; System.Linq.Enumerable.Distinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,r8
       test      rsi,rsi
       je        near ptr M02_L08
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        short M02_L04
M02_L00:
       mov       rdx,[rcx+18]
       mov       rax,[rdx+18]
       test      rax,rax
       je        short M02_L05
       mov       rcx,rax
M02_L01:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny(Void*, System.Object)
       test      rax,rax
       jne       short M02_L06
M02_L02:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M02_L07
M02_L03:
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbx+10],eax
       lea       rcx,[rbx+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L04:
       mov       rcx,rbx
       mov       rdx,7FFD6E87FA68
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L00
M02_L05:
       mov       rdx,7FFD6E87FD80
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L01
M02_L06:
       cmp       dword ptr [rax+8],0
       jne       short M02_L02
       jmp       short M02_L09
M02_L07:
       mov       rcx,rbx
       mov       rdx,7FFD6E87FCB0
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M02_L03
M02_L08:
       mov       ecx,11
       call      qword ptr [7FFD6E137E58]
       int       3
M02_L09:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M02_L10
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M02_L10
       jmp       short M02_L11
M02_L10:
       mov       rcx,rbx
       mov       rdx,7FFD6E87FD60
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M02_L11:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M02_L12
       jmp       short M02_L13
M02_L12:
       mov       rdx,7FFD6E6DB6E0
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M02_L13:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rax]
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 322
```
```assembly
; DotNetTips.Spargine.Extensions.EnumerableExtensions.ToReadOnlyCollection[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
; 			if (collection is IList<T> list)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				return new ReadOnlyCollection<T>(list);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (collection is ICollection<T> col)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				var sized = new List<T>(col.Count);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				sized.AddRange(col);
; 				^^^^^^^^^^^^^^^^^^^^
; 				return new ReadOnlyCollection<T>(sized);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return new ReadOnlyCollection<T>([.. collection]);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       mov       [rbp-30],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+10]
       test      rcx,rcx
       je        near ptr M03_L10
M03_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       jne       near ptr M03_L20
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+18]
       test      rcx,rcx
       je        near ptr M03_L11
M03_L01:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       jne       near ptr M03_L23
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M03_L12
M03_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       r14,[rdi]
       mov       rcx,r14
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       rdx,[rdx+50]
       test      rdx,rdx
       je        near ptr M03_L13
M03_L03:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       test      rsi,rsi
       je        near ptr M03_L30
       mov       rcx,[r14+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+0A0]
       test      rcx,rcx
       je        near ptr M03_L14
M03_L04:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       r15,rax
       test      r15,r15
       je        near ptr M03_L32
       mov       rcx,[r14+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+0B8]
       test      r11,r11
       je        near ptr M03_L15
M03_L05:
       mov       rcx,r15
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       jle       short M03_L08
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       sub       ecx,[rdi+10]
       cmp       ecx,esi
       jl        near ptr M03_L16
M03_L06:
       mov       rcx,[r14+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+0C0]
       test      r11,r11
       je        near ptr M03_L18
M03_L07:
       mov       rdx,[rdi+8]
       mov       r8d,[rdi+10]
       mov       rcx,r15
       call      qword ptr [r11]
       add       [rdi+10],esi
       inc       dword ptr [rdi+14]
M03_L08:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M03_L19
M03_L09:
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L10:
       mov       rcx,rbx
       mov       rdx,7FFD6E530740
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L00
M03_L11:
       mov       rcx,rbx
       mov       rdx,7FFD6E5307C0
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L01
M03_L12:
       mov       rcx,rbx
       mov       rdx,7FFD6E530A98
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L02
M03_L13:
       mov       rdx,7FFD6E5C8230
       call      qword ptr [7FFD6DF1C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M03_L03
M03_L14:
       mov       rcx,r14
       mov       rdx,7FFD6E8C0F00
       call      qword ptr [7FFD6DF1C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L04
M03_L15:
       mov       rcx,r14
       mov       rdx,7FFD6E8C0F40
       call      qword ptr [7FFD6DF1C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M03_L05
M03_L16:
       mov       ecx,esi
       add       ecx,[rdi+10]
       jo        near ptr M03_L46
       mov       rdx,[rdi+8]
       cmp       dword ptr [rdx+8],0
       jne       near ptr M03_L31
       mov       edx,4
M03_L17:
       mov       eax,7FFFFFC7
       cmp       edx,7FFFFFC7
       cmova     edx,eax
       cmp       edx,ecx
       cmovl     edx,ecx
       mov       rcx,rdi
       call      qword ptr [7FFD6E08E3E8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].set_Capacity(Int32)
       jmp       near ptr M03_L06
M03_L18:
       mov       rcx,r14
       mov       rdx,7FFD6E8C0F58
       call      qword ptr [7FFD6DF1C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M03_L07
M03_L19:
       mov       rcx,rbx
       mov       rdx,7FFD6E530B18
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L09
M03_L20:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M03_L21
       jmp       short M03_L22
M03_L21:
       mov       rcx,rbx
       mov       rdx,7FFD6E530B18
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M03_L22:
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       mov       rdx,rdi
       call      qword ptr [7FFD6E356A48]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IList`1<System.__Canon>)
       mov       rax,rbx
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L23:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M03_L24
       mov       rsi,[rcx+30]
       test      rsi,rsi
       je        short M03_L24
       jmp       short M03_L25
M03_L24:
       mov       rcx,rbx
       mov       rdx,7FFD6E530BB0
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
M03_L25:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        short M03_L26
       jmp       short M03_L27
M03_L26:
       mov       rcx,rbx
       mov       rdx,7FFD6E530A98
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M03_L27:
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,rdi
       mov       r11,rsi
       call      qword ptr [rsi]
       mov       edx,eax
       mov       rcx,r14
       call      qword ptr [7FFD6E4B5470]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       mov       rcx,r14
       mov       rdx,rdi
       call      qword ptr [7FFD6E4BF120]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M03_L28
       jmp       short M03_L29
M03_L28:
       mov       rcx,rbx
       mov       rdx,7FFD6E530B18
       call      qword ptr [7FFD6E137B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M03_L29:
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       mov       rdx,r14
       call      qword ptr [7FFD6E356A48]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IList`1<System.__Canon>)
       mov       rax,rbx
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L30:
       mov       ecx,17
       call      qword ptr [7FFD6E13C228]
       int       3
M03_L31:
       mov       rdx,[rdi+8]
       mov       edx,[rdx+8]
       add       edx,edx
       jmp       near ptr M03_L17
M03_L32:
       mov       rcx,[r14+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+0A8]
       test      r11,r11
       je        short M03_L33
       jmp       short M03_L34
M03_L33:
       mov       rcx,r14
       mov       rdx,7FFD6E8C0F10
       call      qword ptr [7FFD6DF1C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
M03_L34:
       mov       r15,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       cmp       [rsi],r15
       jne       short M03_L35
       mov       rcx,rsi
       call      qword ptr [7FFD6E13FB28]; System.Linq.Enumerable+Iterator`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       mov       rcx,rax
       jmp       short M03_L36
M03_L35:
       mov       rcx,rsi
       call      qword ptr [r11]
       mov       rcx,rax
M03_L36:
       mov       [rbp-38],rcx
       mov       rcx,[rbp-38]
       cmp       [rcx],ecx
       jmp       short M03_L39
M03_L37:
       mov       rcx,[rbp-38]
       cmp       [rcx],r15
       jne       short M03_L41
       mov       r8,[rcx+8]
M03_L38:
       inc       dword ptr [rdi+14]
       mov       rax,[rdi+8]
       mov       edx,[rdi+10]
       cmp       [rax+8],edx
       jbe       short M03_L42
       lea       r10d,[rdx+1]
       mov       [rdi+10],r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rcx,[rbp-38]
M03_L39:
       cmp       [rcx],r15
       jne       short M03_L43
       call      qword ptr [7FFD6E2E3730]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].MoveNext()
M03_L40:
       test      eax,eax
       je        short M03_L44
       mov       rcx,[r14+30]
       mov       rcx,[rcx]
       mov       r11,[rcx+0B0]
       test      r11,r11
       jne       short M03_L37
       mov       rcx,r14
       mov       rdx,7FFD6E8C0F28
       call      qword ptr [7FFD6DF1C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M03_L37
M03_L41:
       call      qword ptr [r11]
       mov       r8,rax
       mov       rcx,[rbp-38]
       jmp       short M03_L38
M03_L42:
       mov       rcx,rdi
       mov       rdx,r8
       call      qword ptr [7FFD6E08E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       mov       rcx,[rbp-38]
       jmp       short M03_L39
M03_L43:
       mov       r11,7FFD6DE60AD8
       call      qword ptr [r11]
       jmp       short M03_L40
M03_L44:
       mov       rcx,[rbp-38]
       cmp       [rcx],r15
       jne       short M03_L45
       call      qword ptr [7FFD6E2E3728]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].Dispose()
       jmp       near ptr M03_L08
M03_L45:
       mov       r11,7FFD6DE60AE0
       call      qword ptr [r11]
       jmp       near ptr M03_L08
M03_L46:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,28
       cmp       qword ptr [rbp-38],0
       je        short M03_L48
       mov       r15,offset MT_System.Linq.Enumerable+DistinctIterator<System.Type>
       mov       rcx,[rbp-38]
       cmp       [rcx],r15
       jne       short M03_L47
       call      qword ptr [7FFD6E2E3728]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].Dispose()
       jmp       short M03_L48
M03_L47:
       mov       r11,7FFD6DE60AE0
       call      qword ptr [r11]
M03_L48:
       nop
       add       rsp,28
       ret
; Total bytes of code 1286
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
; System.RuntimeType.InitializeCache()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       vzeroupper
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       cmp       qword ptr [rbx+10],0
       je        near ptr M05_L08
M05_L00:
       mov       rcx,[rbx+10]
       mov       rdx,[rcx]
       mov       rdi,rdx
       test      rdi,rdi
       je        short M05_L01
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rdi],rcx
       jne       near ptr M05_L15
M05_L01:
       test      rdi,rdi
       jne       near ptr M05_L07
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rbp-0B8],rdi
       xor       ecx,ecx
       mov       [rdi+98],ecx
       lea       rcx,[rdi+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      00007FFDCDB3C870
       mov       r14,rax
       test      r14,r14
       je        near ptr M05_L16
M05_L02:
       mov       rax,[r14+8]
       test      rax,rax
       jne       near ptr M05_L05
       mov       [rbp+10],rbx
       mov       [rbp-0C0],r14
       mov       [rbp-58],r14
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       rcx,[rbp-58]
       mov       rcx,[rcx+18]
       lea       rdx,[rbp-58]
       mov       [rbp-0B0],rdx
       mov       [rbp-0A8],rcx
       lea       rcx,[rbp-0B0]
       lea       rdx,[rbp-50]
       mov       rax,7FFD6E051B50
       mov       [rbp-80],rax
       lea       rax,[M05_L03]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFDCDA1D790
       call      rax
M05_L03:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFDCDE53B10],0
       je        short M05_L04
       call      qword ptr [7FFDCDE42648]; CORINFO_HELP_STOP_FOR_GC
M05_L04:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rbx,[rbp-50]
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       r14,[rbp-0C0]
       lea       rcx,[r14+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       mov       rbx,[rbp+10]
M05_L05:
       cmp       rax,rbx
       sete      cl
       mov       rdi,[rbp-0B8]
       mov       [rdi+9C],cl
       mov       rcx,[rbx+10]
       mov       rdx,rdi
       xor       r8d,r8d
       call      00007FFDCDB5C2E0
       mov       rdx,rax
       test      rdx,rdx
       je        short M05_L06
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rdx],rcx
       jne       near ptr M05_L17
M05_L06:
       test      rdx,rdx
       cmovne    rdi,rdx
M05_L07:
       mov       rax,rdi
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
M05_L08:
       mov       [rbp+10],rbx
       mov       [rbp-40],rbx
       mov       rcx,[rbp-40]
       test      rcx,rcx
       je        near ptr M05_L12
       mov       [rbp-48],rcx
       mov       rcx,[rbp-48]
       test      rcx,rcx
       je        near ptr M05_L13
       mov       rcx,[rcx+18]
M05_L09:
       lea       rdx,[rbp-48]
       mov       [rbp-0A0],rdx
       mov       [rbp-98],rcx
       lea       rcx,[rbp-0A0]
       mov       edx,1
       mov       rax,7FFD6DF56068
       mov       [rbp-80],rax
       lea       rax,[M05_L10]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFDCDB50830
       call      rax
M05_L10:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFDCDE53B10],0
       je        short M05_L11
       call      qword ptr [7FFDCDE42648]; CORINFO_HELP_STOP_FOR_GC
M05_L11:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       mov       rdx,rax
       mov       rbx,[rbp+10]
       lea       rcx,[rbx+10]
       xor       eax,eax
       lock cmpxchg [rcx],rdx
       test      rax,rax
       je        near ptr M05_L00
       jmp       short M05_L14
M05_L12:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFD6E4BEA78]
       mov       r8,rax
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFD6E4BEA90]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M05_L13:
       xor       ecx,ecx
       jmp       near ptr M05_L09
M05_L14:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFD6E55CDF8]
       jmp       near ptr M05_L00
M05_L15:
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M05_L16:
       mov       [rbp+10],rbx
       mov       rcx,rbx
       call      qword ptr [7FFD6DF17C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       r14,rax
       mov       rbx,[rbp+10]
       jmp       near ptr M05_L02
M05_L17:
       mov       rdx,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
; Total bytes of code 772
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M06_L04
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M06_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M06_L01
       cmp       [r10],rcx
       je        short M06_L04
M06_L00:
       cmp       [r10+8],rcx
       je        short M06_L04
       cmp       [r10+10],rcx
       je        short M06_L04
       cmp       [r10+18],rcx
       je        short M06_L04
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M06_L05
       test      r8,r8
       je        short M06_L03
M06_L01:
       cmp       [r10],rcx
       je        short M06_L04
M06_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jg        short M06_L06
M06_L03:
       test      dword ptr [rax],500C0000
       jne       short M06_L07
       xor       edx,edx
M06_L04:
       mov       rax,rdx
       ret
M06_L05:
       cmp       [r10],rcx
       je        short M06_L04
       jmp       short M06_L00
M06_L06:
       cmp       [r10],rcx
       je        short M06_L04
       jmp       short M06_L02
M06_L07:
       jmp       qword ptr [7FFD6E2AD9B0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
; Total bytes of code 121
```
```assembly
; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rbp+8],xmm4
       xor       eax,eax
       mov       [rbp+18],rax
       mov       rax,0DF7716D49364
       mov       [rbp],rax
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       r14d,r9d
       test      rbx,rbx
       je        short M07_L00
       cmp       dword ptr [rbx+8],0
       jne       short M07_L03
M07_L00:
       xor       r8d,r8d
       mov       [rbp+8],r8
       mov       [rbp+10],r8d
       mov       [rsp+20],r14d
       lea       r8,[rbp+8]
       mov       rcx,rsi
       mov       r9d,edi
       mov       rdx,2972DAB0008
       call      qword ptr [7FFD6DF1D320]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].GetListByName(System.String, System.Span`1<Byte>, MemberListType, CacheType)
       mov       [rbp+18],rax
M07_L01:
       lea       rdx,[rbp+18]
       mov       rcx,rsi
       mov       r8,rbx
       mov       r9d,edi
       call      qword ptr [7FFD6DF1D578]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Insert(System.__Canon[] ByRef, System.String, MemberListType)
       mov       rax,[rbp+18]
       mov       r8,0DF7716D49364
       cmp       [rbp],r8
       je        short M07_L02
       call      CORINFO_HELP_FAIL_FAST
M07_L02:
       nop
       lea       rsp,[rbp+20]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M07_L03:
       cmp       r14d,1
       jne       short M07_L04
       cmp       word ptr [rbx+0C],2E
       je        short M07_L04
       cmp       word ptr [rbx+0C],2A
       jne       short M07_L00
M07_L04:
       mov       rcx,25698C00220
       mov       rcx,[rcx]
       mov       rdx,rbx
       call      qword ptr [7FFD6E06F1A8]; Precode of System.Text.UTF8Encoding.GetByteCount(System.String)
       cmp       eax,400
       jbe       short M07_L05
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Byte[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       r8,[rax+10]
       mov       eax,[rax+8]
       jmp       short M07_L07
M07_L05:
       mov       edx,eax
       mov       r8,rdx
       test      r8,r8
       je        short M07_L07
       mov       rcx,r8
       add       rcx,0F
       and       rcx,0FFFFFFFFFFFFFFF0
       add       rsp,30
       neg       rcx
       add       rcx,rsp
       jb        short M07_L06
       xor       ecx,ecx
M07_L06:
       test      [rsp],esp
       sub       rsp,1000
       cmp       rsp,rcx
       jae       short M07_L06
       mov       rsp,rcx
       test      [rsp],esp
       sub       rsp,30
       lea       r8,[rsp+30]
M07_L07:
       mov       [rbp+8],r8
       mov       [rbp+10],eax
       mov       [rsp+20],r14d
       lea       r8,[rbp+8]
       mov       rdx,rbx
       mov       rcx,rsi
       mov       r9d,edi
       call      qword ptr [7FFD6DF1D320]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].GetListByName(System.String, System.Span`1<Byte>, MemberListType, CacheType)
       mov       [rbp+18],rax
       jmp       near ptr M07_L01
; Total bytes of code 350
```
```assembly
; System.Array.GetLowerBound(Int32)
       push      rbx
       sub       rsp,20
       mov       rax,[rcx]
       mov       eax,[rax+4]
       add       eax,0FFFFFFE8
       shr       eax,3
       mov       r8d,eax
       or        r8d,edx
       je        short M08_L00
       cmp       edx,eax
       jae       short M08_L01
       add       eax,edx
       cdqe
       mov       eax,[rcx+rax*4+10]
       add       rsp,20
       pop       rbx
       ret
M08_L00:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       ret
M08_L01:
       call      qword ptr [7FFDCD973668]
       mov       rbx,rax
       call      qword ptr [7FFDCD97E8F8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFDCD97D088]
       mov       rcx,rbx
       call      qword ptr [7FFDCD968FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 88
```
```assembly
; System.Array.CanAssignArrayType(System.Array, System.Array)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       rax,[rcx]
       mov       rcx,[rax+30]
       mov       rbx,rcx
       mov       rax,[rdx]
       mov       rsi,[rax+30]
       mov       rdi,rsi
       cmp       rbx,rdi
       je        near ptr M09_L46
       mov       eax,ecx
       and       eax,2
       mov       edx,esi
       and       edx,2
       or        eax,edx
       jne       near ptr M09_L39
       mov       rbp,rbx
       mov       r14,rdi
       mov       eax,[rcx]
       and       eax,0C0000
       cmp       eax,40000
       je        near ptr M09_L06
       mov       eax,[rsi]
       and       eax,0C0000
       cmp       eax,40000
       jne       near ptr M09_L07
       call      qword ptr [7FFDCD969C18]
       mov       rdx,[rax]
       mov       r8,rbx
       mov       rax,rdi
       add       rdx,10
       rol       r8,20
       xor       r8,rax
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       ecx,[rdx]
       shr       r8,cl
       xor       ecx,ecx
M09_L00:
       lea       eax,[r8+1]
       cdqe
       lea       rax,[rax+rax*2]
       lea       rax,[rdx+rax*8]
       mov       r10d,[rax]
       and       r10d,0FFFFFFFE
       cmp       [rax+8],rbx
       jne       short M09_L01
       mov       r9,rdi
       xor       r9,[rax+10]
       cmp       r9,1
       jbe       near ptr M09_L22
M09_L01:
       test      r10d,r10d
       je        short M09_L02
       inc       ecx
       add       r8d,ecx
       and       r8d,[rdx+4]
       cmp       ecx,8
       jl        short M09_L00
M09_L02:
       mov       ecx,2
M09_L03:
       test      ecx,ecx
       je        near ptr M09_L23
       cmp       ecx,1
       je        short M09_L04
       mov       rcx,rbx
       mov       rdx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFDCD984EA0]; Precode of System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       test      eax,eax
       je        near ptr M09_L23
M09_L04:
       mov       eax,4
       jmp       near ptr M09_L21
M09_L05:
       cmp       r10d,[rax]
       jne       near ptr M09_L26
       jmp       near ptr M09_L49
M09_L06:
       mov       eax,[rsi]
       and       eax,0C0000
       cmp       eax,40000
       jne       near ptr M09_L32
M09_L07:
       mov       eax,[rcx]
       and       eax,0E0000
       cmp       eax,60000
       jne       short M09_L08
       mov       eax,[rsi]
       and       eax,0E0000
       cmp       eax,60000
       je        near ptr M09_L29
M09_L08:
       call      qword ptr [7FFDCD969C18]
       mov       rdx,[rax]
       add       rdx,10
       mov       r8,rbp
       rol       r8,20
       xor       r8,r14
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       ecx,[rdx]
       shr       r8,cl
       xor       ecx,ecx
M09_L09:
       lea       eax,[r8+1]
       cdqe
       lea       rax,[rax+rax*2]
       lea       rax,[rdx+rax*8]
       mov       r10d,[rax]
       and       r10d,0FFFFFFFE
       cmp       [rax+8],rbp
       jne       short M09_L10
       mov       r9,r14
       xor       r9,[rax+10]
       cmp       r9,1
       jbe       near ptr M09_L15
M09_L10:
       test      r10d,r10d
       je        short M09_L11
       inc       ecx
       add       r8d,ecx
       and       r8d,[rdx+4]
       cmp       ecx,8
       jl        short M09_L09
M09_L11:
       mov       ecx,2
M09_L12:
       test      ecx,ecx
       je        short M09_L13
       cmp       ecx,1
       je        near ptr M09_L46
       mov       rcx,rbp
       mov       rdx,r14
       xor       r8d,r8d
       call      qword ptr [7FFDCD984EA0]; Precode of System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       test      eax,eax
       jne       near ptr M09_L46
M09_L13:
       call      qword ptr [7FFDCD969C18]
       mov       rdx,[rax]
       add       rdx,10
       mov       r8,r14
       rol       r8,20
       xor       r8,rbp
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       ecx,[rdx]
       shr       r8,cl
       xor       ecx,ecx
M09_L14:
       lea       eax,[r8+1]
       cdqe
       lea       rax,[rax+rax*2]
       lea       rax,[rdx+rax*8]
       mov       r10d,[rax]
       and       r10d,0FFFFFFFE
       cmp       [rax+8],r14
       jne       short M09_L16
       mov       r9,rbp
       xor       r9,[rax+10]
       cmp       r9,1
       ja        short M09_L16
       cmp       r10d,[rax]
       jne       short M09_L17
       mov       ecx,r9d
       jmp       short M09_L18
M09_L15:
       cmp       r10d,[rax]
       jne       near ptr M09_L11
       mov       ecx,r9d
       jmp       near ptr M09_L12
M09_L16:
       test      r10d,r10d
       je        short M09_L17
       inc       ecx
       add       r8d,ecx
       and       r8d,[rdx+4]
       cmp       ecx,8
       jl        short M09_L14
M09_L17:
       mov       ecx,2
M09_L18:
       test      ecx,ecx
       je        short M09_L19
       cmp       ecx,1
       je        short M09_L20
       mov       rcx,r14
       mov       rdx,rbp
       xor       r8d,r8d
       call      qword ptr [7FFDCD984EA0]; Precode of System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       test      eax,eax
       jne       short M09_L20
M09_L19:
       mov       ecx,[r14]
       and       ecx,0F0000
       cmp       ecx,0C0000
       je        short M09_L20
       mov       ecx,[rbp]
       and       ecx,0F0000
       cmp       ecx,0C0000
       jne       near ptr M09_L28
M09_L20:
       mov       eax,2
M09_L21:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L22:
       cmp       r10d,[rax]
       jne       near ptr M09_L02
       mov       ecx,r9d
       jmp       near ptr M09_L03
M09_L23:
       call      qword ptr [7FFDCD969C18]
       mov       rdx,[rax]
       mov       r8,rdi
       mov       rax,rbx
       add       rdx,10
       rol       r8,20
       xor       r8,rax
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       ecx,[rdx]
       shr       r8,cl
       xor       ecx,ecx
M09_L24:
       lea       eax,[r8+1]
       cdqe
       lea       rax,[rax+rax*2]
       lea       rax,[rdx+rax*8]
       mov       r10d,[rax]
       and       r10d,0FFFFFFFE
       cmp       [rax+8],rdi
       jne       short M09_L25
       mov       r9,rbx
       xor       r9,[rax+10]
       cmp       r9,1
       jbe       near ptr M09_L05
M09_L25:
       test      r10d,r10d
       je        short M09_L26
       inc       ecx
       add       r8d,ecx
       and       r8d,[rdx+4]
       cmp       ecx,8
       jl        short M09_L24
M09_L26:
       mov       ecx,2
M09_L27:
       test      ecx,ecx
       je        short M09_L28
       cmp       ecx,1
       je        near ptr M09_L04
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [7FFDCD984EA0]; Precode of System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       test      eax,eax
       jne       near ptr M09_L04
M09_L28:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L29:
       call      qword ptr [7FFDCD984E80]
       mov       ebx,eax
       mov       rcx,rsi
       call      qword ptr [7FFDCD984E80]
       mov       esi,eax
       mov       ecx,ebx
       call      qword ptr [7FFDCD97A2A8]; Precode of System.Array.GetNormalizedIntegralArrayElementType(System.Reflection.CorElementType)
       mov       edi,eax
       mov       ecx,esi
       call      qword ptr [7FFDCD97A2A8]; Precode of System.Array.GetNormalizedIntegralArrayElementType(System.Reflection.CorElementType)
       cmp       edi,eax
       je        near ptr M09_L46
       cmp       ebx,0E
       jge       short M09_L30
       cmp       ebx,0E
       jae       near ptr M09_L50
       mov       eax,ebx
       lea       rcx,[7FFDCCCF8650]
       movsx     rax,word ptr [rcx+rax*2]
       bt        eax,esi
       jae       short M09_L28
       jmp       short M09_L31
M09_L30:
       cmp       ebx,esi
       jne       short M09_L28
M09_L31:
       mov       eax,5
       jmp       near ptr M09_L21
M09_L32:
       call      qword ptr [7FFDCD969C18]
       mov       rdx,[rax]
       add       rdx,10
       mov       r8,rbx
       rol       r8,20
       xor       r8,rsi
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       ecx,[rdx]
       shr       r8,cl
       xor       ecx,ecx
M09_L33:
       lea       eax,[r8+1]
       cdqe
       lea       rax,[rax+rax*2]
       lea       rax,[rdx+rax*8]
       mov       r10d,[rax]
       and       r10d,0FFFFFFFE
       cmp       [rax+8],rbx
       jne       short M09_L34
       mov       r9,rsi
       xor       r9,[rax+10]
       cmp       r9,1
       jbe       short M09_L38
M09_L34:
       test      r10d,r10d
       je        short M09_L35
       inc       ecx
       add       r8d,ecx
       and       r8d,[rdx+4]
       cmp       ecx,8
       jl        short M09_L33
M09_L35:
       mov       ecx,2
M09_L36:
       test      ecx,ecx
       je        near ptr M09_L28
       cmp       ecx,1
       je        short M09_L37
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFDCD984EA0]; Precode of System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       test      eax,eax
       je        near ptr M09_L28
M09_L37:
       mov       eax,3
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L38:
       cmp       r10d,[rax]
       jne       short M09_L35
       mov       ecx,r9d
       jmp       short M09_L36
M09_L39:
       mov       rdi,rsi
       test      cl,2
       jne       short M09_L40
       test      sil,2
       jne       near ptr M09_L48
M09_L40:
       call      qword ptr [7FFDCD969C18]
       mov       rdx,[rax]
       add       rdx,10
       mov       r8,rbx
       rol       r8,20
       xor       r8,rdi
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       ecx,[rdx]
       shr       r8,cl
       xor       ecx,ecx
M09_L41:
       lea       eax,[r8+1]
       cdqe
       lea       rax,[rax+rax*2]
       lea       rax,[rdx+rax*8]
       mov       r10d,[rax]
       and       r10d,0FFFFFFFE
       cmp       [rax+8],rbx
       jne       short M09_L42
       mov       rsi,rdi
       xor       rsi,[rax+10]
       cmp       rsi,1
       jbe       short M09_L47
M09_L42:
       test      r10d,r10d
       je        short M09_L43
       inc       ecx
       add       r8d,ecx
       and       r8d,[rdx+4]
       cmp       ecx,8
       jl        short M09_L41
M09_L43:
       mov       ecx,2
M09_L44:
       mov       esi,ecx
M09_L45:
       test      esi,esi
       je        near ptr M09_L28
       cmp       esi,1
       je        short M09_L46
       mov       rcx,rbx
       mov       rdx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFDCD984EA0]; Precode of System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       test      eax,eax
       je        near ptr M09_L28
M09_L46:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M09_L47:
       cmp       r10d,[rax]
       jne       short M09_L43
       mov       ecx,esi
       jmp       short M09_L44
M09_L48:
       xor       esi,esi
       jmp       short M09_L45
M09_L49:
       mov       ecx,r9d
       jmp       near ptr M09_L27
M09_L50:
       call      qword ptr [7FFDCD968FD8]
       int       3
; Total bytes of code 1342
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M10_L02
       call      00007FFDCDB106F0
       cmp       dword ptr [7FFDCDE53B10],0
       jne       short M10_L01
M10_L00:
       add       rsp,28
       ret
M10_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M10_L00
M10_L02:
       add       rsp,28
       jmp       qword ptr [7FFD6E55C600]
; Total bytes of code 49
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M11_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M11_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M11_L02
       test      r8b,18
       je        short M11_L00
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M11_L05
M11_L00:
       test      r8b,4
       je        short M11_L01
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M11_L05
M11_L01:
       test      r8,r8
       je        short M11_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M11_L05
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       short M11_L05
M11_L02:
       cmp       r8,40
       ja        short M11_L06
M11_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M11_L09
M11_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M11_L05:
       vzeroupper
       ret
M11_L06:
       cmp       r8,800
       ja        near ptr M11_L12
       cmp       r8,100
       jae       short M11_L10
M11_L07:
       mov       r9,r8
       shr       r9,6
M11_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M11_L08
       and       r8,3F
       cmp       r8,10
       ja        short M11_L03
       jmp       short M11_L04
M11_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M11_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M11_L04
M11_L10:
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
       jmp       short M11_L07
M11_L11:
       cmp       rcx,rdx
       jne       short M11_L12
       cmp       [rdx],dl
       jmp       near ptr M11_L05
M11_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFD6DF166E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
```
```assembly
; System.Linq.Enumerable+Iterator`1[[System.__Canon, System.Private.CoreLib]].GetEnumerator()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       dword ptr [rbx+14],0
       jne       short M12_L01
       mov       esi,[rbx+10]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       cmp       esi,eax
       jne       short M12_L01
       mov       rax,rbx
M12_L00:
       mov       dword ptr [rax+14],1
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L01:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       jmp       short M12_L00
; Total bytes of code 59
```
```assembly
; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].MoveNext()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       xor       eax,eax
       mov       [rsp+38],rax
       mov       [rsp+30],rax
       mov       [rsp+50],rcx
       mov       rbx,rcx
       mov       ecx,[rbx+14]
       cmp       ecx,1
       je        near ptr M13_L29
       cmp       ecx,2
       jne       near ptr M13_L26
M13_L00:
       mov       rcx,[rbx+30]
       mov       rdx,offset MT_System.Collections.Generic.List<System.Type>+Enumerator
       cmp       [rcx],rdx
       jne       near ptr M13_L54
       lea       rsi,[rcx+8]
       mov       rcx,[rsi]
       mov       rdx,rcx
       mov       eax,[rsi+10]
       cmp       eax,[rcx+14]
       jne       near ptr M13_L57
       mov       ecx,[rsi+14]
       cmp       ecx,[rdx+10]
       jae       near ptr M13_L25
       mov       rdx,[rdx+8]
       cmp       ecx,[rdx+8]
       jae       near ptr M13_L58
       mov       ecx,ecx
       mov       rdx,[rdx+rcx*8+10]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       inc       dword ptr [rsi+14]
M13_L01:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       cmp       qword ptr [rdx+8],40
       jle       near ptr M13_L18
       mov       r11,[rdx+40]
       test      r11,r11
       je        near ptr M13_L18
M13_L02:
       mov       rcx,[rbx+30]
       mov       rax,offset MT_System.Collections.Generic.List<System.Type>+Enumerator
       cmp       [rcx],rax
       jne       near ptr M13_L41
       mov       rdi,[rcx+10]
M13_L03:
       mov       rbp,[rbx+28]
       cmp       qword ptr [rbp+8],0
       je        near ptr M13_L42
M13_L04:
       mov       r14,[rbp+10]
       mov       r15,[rbp+18]
       xor       r13d,r13d
       test      rdi,rdi
       je        near ptr M13_L43
       mov       rcx,[rbp]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+78]
       test      r11,r11
       je        near ptr M13_L19
M13_L05:
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [r15],rcx
       jne       near ptr M13_L46
       mov       [rsp+38],rdi
       xor       ecx,ecx
       mov       [rsp+30],rcx
       lea       rcx,[rsp+38]
       cmp       qword ptr [rsp+30],0
       jne       short M13_L06
       mov       rcx,[rsp+38]
       mov       [rsp+30],rcx
       lea       rcx,[rsp+30]
       cmp       qword ptr [rsp+30],0
       je        near ptr M13_L44
M13_L06:
       mov       r12,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r12],rcx
       jne       near ptr M13_L45
       mov       rcx,r12
       call      00007FFDCDB10F30
       test      eax,eax
       je        near ptr M13_L20
M13_L07:
       mov       r12d,eax
M13_L08:
       xor       ecx,ecx
       mov       [rsp+30],rcx
M13_L09:
       mov       rcx,[rbp+8]
       mov       edx,r12d
       imul      rdx,[rbp+20]
       shr       rdx,20
       inc       rdx
       mov       eax,[rcx+8]
       mov       r8d,eax
       imul      rdx,r8
       shr       rdx,20
       cmp       edx,eax
       jae       near ptr M13_L58
       mov       edx,edx
       lea       rsi,[rcx+rdx*4+10]
       mov       eax,[rsi]
       dec       eax
       js        near ptr M13_L13
       test      r15,r15
       je        near ptr M13_L22
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [r15],rcx
       jne       near ptr M13_L22
M13_L10:
       cmp       eax,[r14+8]
       jae       near ptr M13_L58
       mov       ecx,eax
       shl       rcx,4
       lea       r8,[r14+rcx+10]
       cmp       [r8+8],r12d
       jne       short M13_L12
       mov       [rsp+20],r8
       mov       r10,[r8]
       test      r10,r10
       je        near ptr M13_L49
       test      rdi,rdi
       je        near ptr M13_L47
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r10],rcx
       jne       near ptr M13_L48
       cmp       rdi,r10
       sete      r9b
       movzx     r9d,r9b
M13_L11:
       test      r9d,r9d
       mov       r8,[rsp+20]
       jne       near ptr M13_L00
M13_L12:
       mov       eax,[r8+0C]
       inc       r13d
       cmp       [r14+8],r13d
       jb        near ptr M13_L55
       test      eax,eax
       jge       short M13_L10
M13_L13:
       cmp       dword ptr [rbp+30],0
       jg        near ptr M13_L28
       mov       eax,[rbp+28]
       mov       [rsp+44],eax
       cmp       [r14+8],eax
       je        near ptr M13_L27
M13_L14:
       mov       eax,[rsp+44]
       mov       r14d,eax
       lea       ecx,[r14+1]
       mov       [rbp+28],ecx
       mov       rcx,[rbp+10]
       mov       rax,rcx
M13_L15:
       cmp       r14d,[rax+8]
       jae       near ptr M13_L58
       mov       ecx,r14d
       shl       rcx,4
       mov       [rsp+28],rax
       lea       rcx,[rax+rcx+10]
       mov       [rcx+8],r12d
       mov       edx,[rsi]
       dec       edx
       mov       [rcx+0C],edx
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       inc       r14d
       mov       [rsi],r14d
       inc       dword ptr [rbp+34]
       cmp       r13d,64
       ja        near ptr M13_L56
M13_L16:
       lea       rcx,[rbx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M13_L17:
       mov       eax,1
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
M13_L18:
       mov       rdx,7FFD6E8C1678
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M13_L02
M13_L19:
       mov       rdx,7FFD6E6DA3F0
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M13_L05
M13_L20:
       mov       rcx,r12
       call      qword ptr [7FFD6DF1E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M13_L07
M13_L21:
       mov       rax,[rsp+20]
       mov       eax,[rax+0C]
       inc       r13d
       cmp       [r14+8],r13d
       jb        near ptr M13_L55
       test      eax,eax
       jl        near ptr M13_L13
M13_L22:
       cmp       eax,[r14+8]
       jae       near ptr M13_L58
       mov       r8d,eax
       shl       r8,4
       lea       r8,[r14+r8+10]
       mov       rax,r8
       mov       [rsp+20],rax
       cmp       [rax+8],r12d
       jne       short M13_L21
       mov       rcx,[rbp]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+80]
       test      r11,r11
       je        near ptr M13_L50
M13_L23:
       mov       rax,[rsp+20]
       mov       r10,[rax]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [r15],rcx
       jne       near ptr M13_L51
       test      r10,r10
       je        near ptr M13_L52
       test      rdi,rdi
       je        near ptr M13_L21
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r10],rcx
       jne       near ptr M13_L53
       cmp       rdi,r10
       sete      r9b
       movzx     r9d,r9b
M13_L24:
       test      r9d,r9d
       je        near ptr M13_L21
       jmp       near ptr M13_L00
M13_L25:
       xor       eax,eax
       mov       [rsi+8],rax
       mov       dword ptr [rsi+14],0FFFFFFFF
M13_L26:
       mov       rcx,rbx
       call      qword ptr [7FFD6E2E3728]; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].Dispose()
       xor       eax,eax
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
M13_L27:
       mov       ecx,[rbp+28]
       call      qword ptr [7FFD6E085020]; System.Collections.HashHelpers.ExpandPrime(Int32)
       mov       edx,eax
       mov       rcx,rbp
       xor       r8d,r8d
       call      qword ptr [7FFD6E2A7F18]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       mov       rcx,[rbp+8]
       mov       edx,r12d
       imul      rdx,[rbp+20]
       shr       rdx,20
       inc       rdx
       mov       eax,[rcx+8]
       mov       r8d,eax
       imul      rdx,r8
       shr       rdx,20
       cmp       edx,eax
       jae       near ptr M13_L58
       mov       edx,edx
       lea       rsi,[rcx+rdx*4+10]
       jmp       near ptr M13_L14
M13_L28:
       mov       ecx,[rbp+2C]
       mov       eax,ecx
       dec       dword ptr [rbp+30]
       cmp       ecx,[r14+8]
       jae       near ptr M13_L58
       shl       rcx,4
       mov       ecx,[r14+rcx+1C]
       neg       ecx
       add       ecx,0FFFFFFFD
       mov       [rbp+2C],ecx
       mov       ecx,eax
       mov       rax,r14
       mov       r14d,ecx
       jmp       near ptr M13_L15
M13_L29:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       r11,[rdx+38]
       test      r11,r11
       je        near ptr M13_L35
M13_L30:
       mov       rcx,[rbx+18]
       mov       rax,offset MT_System.Collections.Generic.List<System.Type>
       cmp       [rcx],rax
       jne       near ptr M13_L36
       call      qword ptr [7FFD6E0035D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].System.Collections.Generic.IEnumerable<T>.GetEnumerator()
       lea       rcx,[rbx+30]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbx+30]
       mov       rdx,[rcx]
       mov       rax,offset MT_System.Collections.Generic.List<System.Type>+Enumerator
       cmp       rdx,rax
       jne       near ptr M13_L37
       add       rcx,8
       call      qword ptr [7FFD6E1344E0]; System.Collections.Generic.List`1+Enumerator[[System.__Canon, System.Private.CoreLib]].MoveNext()
M13_L31:
       test      eax,eax
       je        near ptr M13_L26
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       cmp       qword ptr [rdx+8],40
       jle       near ptr M13_L38
       mov       r11,[rdx+40]
       test      r11,r11
       je        near ptr M13_L38
M13_L32:
       mov       rcx,[rbx+30]
       mov       rax,offset MT_System.Collections.Generic.List<System.Type>+Enumerator
       cmp       [rcx],rax
       jne       near ptr M13_L39
       mov       rsi,[rcx+10]
M13_L33:
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       cmp       qword ptr [rdx+8],48
       jle       near ptr M13_L40
       mov       rdx,[rdx+48]
       test      rdx,rdx
       je        near ptr M13_L40
M13_L34:
       mov       rcx,rdx
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,[rbx+20]
       mov       rcx,rdi
       call      qword ptr [7FFD6DF1DBC0]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rcx,rdi
       mov       edx,7
       call      qword ptr [7FFD6DF1E8C8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
       lea       rcx,[rbx+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbx+28]
       cmp       [rcx],cl
       lea       r8,[rsp+48]
       mov       rdx,rsi
       call      qword ptr [7FFD6DF1E940]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].AddIfNotPresent(System.__Canon, Int32 ByRef)
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+14],2
       jmp       near ptr M13_L17
M13_L35:
       mov       rdx,7FFD6E8C1598
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M13_L30
M13_L36:
       call      qword ptr [r11]
       lea       rcx,[rbx+30]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbx+30]
M13_L37:
       mov       r11,7FFD6DE60AF8
       call      qword ptr [r11]
       jmp       near ptr M13_L31
M13_L38:
       mov       rdx,7FFD6E8C1678
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M13_L32
M13_L39:
       call      qword ptr [r11]
       mov       rsi,rax
       jmp       near ptr M13_L33
M13_L40:
       mov       rdx,7FFD6E8C1900
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
       jmp       near ptr M13_L34
M13_L41:
       call      qword ptr [r11]
       mov       rdi,rax
       jmp       near ptr M13_L03
M13_L42:
       mov       rcx,rbp
       xor       edx,edx
       call      qword ptr [7FFD6DF1E8C8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
       jmp       near ptr M13_L04
M13_L43:
       xor       r12d,r12d
       jmp       near ptr M13_L09
M13_L44:
       xor       r12d,r12d
       jmp       near ptr M13_L08
M13_L45:
       mov       rcx,r12
       mov       rax,[r12]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       r12d,eax
       jmp       near ptr M13_L08
M13_L46:
       mov       rcx,r15
       mov       rdx,rdi
       call      qword ptr [r11]
       mov       r12d,eax
       jmp       near ptr M13_L09
M13_L47:
       mov       r8,[rsp+20]
       jmp       near ptr M13_L12
M13_L48:
       mov       rcx,r10
       mov       rdx,rdi
       mov       rax,[r10]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       mov       r9d,eax
       jmp       near ptr M13_L11
M13_L49:
       test      rdi,rdi
       mov       r8,[rsp+20]
       jne       near ptr M13_L12
       jmp       near ptr M13_L00
M13_L50:
       mov       rdx,7FFD6E6DA408
       call      System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M13_L23
M13_L51:
       mov       rcx,r15
       mov       rdx,r10
       mov       r8,rdi
       call      qword ptr [r11]
       mov       r9d,eax
       jmp       near ptr M13_L24
M13_L52:
       test      rdi,rdi
       jne       near ptr M13_L21
       jmp       near ptr M13_L00
M13_L53:
       mov       rcx,r10
       mov       rdx,rdi
       mov       r8,[r10]
       mov       r8,[r8+40]
       call      qword ptr [r8+10]
       mov       r9d,eax
       jmp       near ptr M13_L24
M13_L54:
       mov       r11,7FFD6DE60B00
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M13_L01
       jmp       near ptr M13_L26
M13_L55:
       call      qword ptr [7FFD6E137A08]
       int       3
M13_L56:
       mov       rdx,r15
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M13_L16
       mov       r14,[rsp+28]
       mov       edx,[r14+8]
       mov       rcx,rbp
       mov       r8d,1
       call      qword ptr [7FFD6E2A7F18]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       mov       rcx,rbp
       mov       rdx,rdi
       call      qword ptr [7FFD6DF1E988]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
       jmp       near ptr M13_L16
M13_L57:
       call      qword ptr [7FFD6E13C138]
       int       3
M13_L58:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1892
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       sub       rsp,28
       mov       r8,rdx
       inc       dword ptr [rcx+14]
       mov       rax,[rcx+8]
       mov       edx,[rcx+10]
       cmp       [rax+8],edx
       jbe       short M14_L00
       lea       r10d,[rdx+1]
       mov       [rcx+10],r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       nop
       add       rsp,28
       ret
M14_L00:
       mov       rdx,r8
       add       rsp,28
       jmp       qword ptr [7FFD6E08E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
; Total bytes of code 57
```
```assembly
; System.Linq.Enumerable+DistinctIterator`1[[System.__Canon, System.Private.CoreLib]].Dispose()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx+30]
       test      rcx,rcx
       je        short M15_L01
       mov       r11,offset MT_System.Collections.Generic.List<System.Type>+Enumerator
       cmp       [rcx],r11
       jne       short M15_L02
M15_L00:
       xor       eax,eax
       mov       [rbx+30],rax
       mov       [rbx+28],rax
M15_L01:
       xor       eax,eax
       mov       [rbx+8],rax
       mov       dword ptr [rbx+14],0FFFFFFFF
       add       rsp,20
       pop       rbx
       ret
M15_L02:
       mov       r11,7FFD6DE60B08
       call      qword ptr [r11]
       jmp       short M15_L00
; Total bytes of code 76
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
       je        near ptr M16_L09
       test      rsi,rsi
       je        near ptr M16_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M16_L00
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
       jne       near ptr M16_L10
M16_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M16_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFDCD97A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M16_L07
       sub       edi,eax
       js        near ptr M16_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M16_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFDCD97A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M16_L06
       sub       ebp,eax
       js        near ptr M16_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M16_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M16_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFDCD97A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M16_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M16_L16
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
M16_L01:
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
       jne       short M16_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFDCD97D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M16_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M16_L15
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M16_L04:
       cmp       r8,4000
       jbe       short M16_L05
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
M16_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFDCD97A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M16_L02
       jmp       near ptr M16_L14
M16_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFDCD991928]
       int       3
M16_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFDCD991928]
       int       3
M16_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFDCD97C210]
       int       3
M16_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFDCD97C210]
       int       3
M16_L10:
       call      qword ptr [7FFDCD973788]
       mov       rbx,rax
       call      qword ptr [7FFDCD97ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFDCD97D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFDCD968FC0]; CORINFO_HELP_THROW
       int       3
M16_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFDCD991910]
       int       3
M16_L12:
       call      qword ptr [7FFDCD973550]
       mov       rdi,rax
       call      qword ptr [7FFDCD97DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFDCD97C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFDCD968FC0]; CORINFO_HELP_THROW
       int       3
M16_L13:
       call      qword ptr [7FFDCD973550]
       mov       rbp,rax
       call      qword ptr [7FFDCD97DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFDCD97C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFDCD968FC0]; CORINFO_HELP_THROW
       int       3
M16_L14:
       call      qword ptr [7FFDCD969040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M16_L02
M16_L15:
       call      qword ptr [7FFDCD969040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M16_L03
M16_L16:
       call      qword ptr [7FFDCD973578]
       mov       rbx,rax
       call      qword ptr [7FFDCD97E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFDCD97C240]
       mov       rcx,rbx
       call      qword ptr [7FFDCD968FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark.GetAllTypes()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,1FD33800D48
       mov       rcx,[rcx]
       call      qword ptr [7FFD6E536E68]; DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper.GetLoadableTypes(System.Reflection.Assembly)
       mov       rsi,rax
       mov       rcx,offset MT_System.Collections.Generic.List<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       ebp,[rsi+8]
       mov       edx,ebp
       test      edx,edx
       je        near ptr M00_L06
       mov       rcx,offset MT_System.Type[]
       call      CORINFO_HELP_NEWARR_1_PTR
       lea       rcx,[rdi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
M00_L00:
       test      ebp,ebp
       jle       short M00_L05
       add       rsi,10
       jmp       short M00_L03
M00_L01:
       inc       dword ptr [rdi+14]
       mov       rcx,[rdi+8]
       mov       edx,[rdi+10]
       cmp       [rcx+8],edx
       jbe       near ptr M00_L08
       lea       r8d,[rdx+1]
       mov       [rdi+10],r8d
       mov       r8,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
M00_L02:
       add       rsi,8
       dec       ebp
       je        short M00_L05
M00_L03:
       mov       r14,[rsi]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r14],rcx
       jne       short M00_L07
       mov       rcx,r14
       call      00007FFDCDB2C350
M00_L04:
       test      al,80
       jne       short M00_L02
       jmp       short M00_L01
M00_L05:
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       lea       rcx,[rsi+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+28],rsi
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
       pop       r14
       ret
M00_L06:
       mov       rcx,1FD33801B88
       mov       rdx,[rcx]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L07:
       mov       rcx,r14
       mov       rax,[r14]
       mov       rax,[rax+70]
       call      qword ptr [rax+18]
       jmp       short M00_L04
M00_L08:
       mov       rcx,rdi
       mov       rdx,r14
       call      qword ptr [7FFD6E07E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       jmp       near ptr M00_L02
; Total bytes of code 317
```
```assembly
; DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper.GetLoadableTypes(System.Reflection.Assembly)
; 		assembly = assembly.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return assembly.GetTypes();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			return [.. ex.Types
; 			^^^^^^^^^^^^^^^^^^^
; 				.Where(static type => type is not null)
; 				                                       
; 				.Cast<Type>()];
; 				               
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,28
       lea       rbp,[rsp+40]
       test      rcx,rcx
       je        short M01_L03
       mov       rax,offset MT_System.Reflection.RuntimeAssembly
       cmp       [rcx],rax
       jne       short M01_L01
       call      qword ptr [7FFD6E040218]; System.Reflection.Assembly.GetTypes()
M01_L00:
       mov       [rbp-20],rax
       jmp       short M01_L02
M01_L01:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       jmp       short M01_L00
M01_L02:
       mov       rax,[rbp-20]
       add       rsp,28
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M01_L03:
       call      qword ptr [7FFD6E4BECD0]
       mov       ecx,5F
       mov       rdx,7FFD6E302650
       call      qword ptr [7FFD6E127798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFD6E1D4F28
       call      qword ptr [7FFD6E127798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF07840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,0D
       mov       rdx,7FFD6E302650
       call      qword ptr [7FFD6E127798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF07840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFD6E797B58]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFD6E796B08]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E536F58]
       mov       rbx,rax
       test      byte ptr [7FFD6E56AF98],1
       jne       short M01_L04
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper+<>c
       call      qword ptr [7FFD6DF05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L04:
       mov       rsi,1FD33801F90
       mov       r8,[rsi]
       test      r8,r8
       jne       short M01_L05
       mov       rcx,offset MT_System.Func<System.Type, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,1FD33801F88
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFD6E532F40
       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,rsi
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       r8,rdi
M01_L05:
       mov       rdx,rbx
       mov       rcx,7FFD6E56B0E8
       call      qword ptr [7FFD6E2947C8]; System.Linq.Enumerable.Where[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       mov       rdx,rax
       mov       rcx,7FFD6E56B200
       call      qword ptr [7FFD6E536EF8]
       mov       rdx,rax
       mov       rcx,7FFD6E56B288
       call      qword ptr [7FFD6E296B50]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-20],rax
       lea       rax,[M01_L02]
       add       rsp,28
       ret
; Total bytes of code 415
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M02_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       mov       rdx,[rcx+30]
       test      r8,r8
       je        short M02_L02
       cmp       rdx,[r8]
       je        short M02_L01
       mov       r10,offset MT_System.Object[]
       cmp       rcx,r10
       je        short M02_L01
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFD6DF0D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
M02_L00:
       call      qword ptr [7FFD6E7954B8]
       int       3
M02_L01:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFDCDB93B20
M02_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
; Total bytes of code 94
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,[rbx+10]
       lea       ebp,[rdi+1]
       mov       ecx,ebp
       mov       rdx,[rbx+8]
       cmp       dword ptr [rdx+8],0
       jne       short M03_L01
       mov       edx,4
M03_L00:
       mov       eax,7FFFFFC7
       cmp       edx,7FFFFFC7
       cmova     edx,eax
       cmp       edx,ecx
       cmovl     edx,ecx
       mov       rcx,rbx
       call      qword ptr [7FFDCD98ED08]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].set_Capacity(Int32)
       mov       [rbx+10],ebp
       mov       rcx,[rbx+8]
       movsxd    rdx,edi
       mov       r8,rsi
       call      qword ptr [7FFDCD969008]; Precode of System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       nop
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M03_L01:
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       add       edx,edx
       jmp       short M03_L00
; Total bytes of code 105
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark.GetTypes()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       mov       rcx,23007000D48
       mov       rcx,[rcx]
       call      qword ptr [7FFD6E4BF6A8]; DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper.GetLoadableTypes(System.Reflection.Assembly)
       mov       rsi,rax
       mov       rcx,offset MT_System.Collections.Generic.List<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        near ptr M00_L20
       mov       edx,ebp
       mov       rcx,offset MT_System.Type[]
       call      CORINFO_HELP_NEWARR_1_PTR
       lea       rcx,[rdi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
M00_L00:
       xor       ebp,ebp
       mov       ecx,[rsi+8]
       cmp       ecx,ebp
       jg        near ptr M00_L08
M00_L01:
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       lea       rcx,[rsi+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+20],rsi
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
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L02:
       cmp       r9d,[r10]
       je        near ptr M00_L13
M00_L03:
       mov       edx,2
M00_L04:
       test      edx,edx
       jne       near ptr M00_L14
       xor       r15d,r15d
M00_L05:
       mov       rdx,2709BE70CD8
       movzx     r15d,r15b
M00_L06:
       test      r15d,r15d
       jne       near ptr M00_L18
M00_L07:
       inc       ebp
       mov       ecx,[rsi+8]
       cmp       ecx,ebp
       jle       near ptr M00_L01
M00_L08:
       mov       r14,[rsi+rbp*8+10]
       mov       r15,[r14]
       mov       r13,offset MT_System.RuntimeType
       cmp       r15,r13
       jne       near ptr M00_L21
       mov       rcx,r14
       call      00007FFDCDB2C350
M00_L09:
       test      al,80
       jne       short M00_L07
       mov       rcx,2709BE70CD8
       cmp       r14,rcx
       je        near ptr M00_L18
       cmp       r15,r13
       jne       near ptr M00_L22
       mov       r12,r14
M00_L10:
       test      r12,r12
       je        near ptr M00_L16
       cmp       [r12],r13
       jne       near ptr M00_L16
       mov       rcx,[r12+18]
       mov       rdx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark+IBenchmarkService
       cmp       rcx,rdx
       je        near ptr M00_L23
       mov       rdx,23007000038
       mov       rdx,[rdx]
       add       rdx,10
       rorx      r8,rcx,20
       mov       rax,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark+IBenchmarkService
       xor       r8,rax
       mov       rax,9E3779B97F4A7C15
       imul      r8,rax
       mov       eax,[rdx]
       shrx      r8,r8,rax
       xor       eax,eax
M00_L11:
       lea       r10d,[r8+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rdx+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M00_L12
       mov       r11,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark+IBenchmarkService
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       near ptr M00_L02
M00_L12:
       test      r9d,r9d
       je        near ptr M00_L03
       inc       eax
       add       r8d,eax
       and       r8d,[rdx+4]
       cmp       eax,8
       jl        short M00_L11
       jmp       near ptr M00_L03
M00_L13:
       mov       edx,r11d
       jmp       near ptr M00_L04
M00_L14:
       cmp       edx,1
       je        short M00_L15
       mov       rdx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.AssemblyExtensionsBenchmark+IBenchmarkService
       mov       r8d,1
       call      qword ptr [7FFD6DF0E868]; System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
       mov       r15d,eax
       jmp       near ptr M00_L05
M00_L15:
       mov       r15d,1
       jmp       near ptr M00_L05
M00_L16:
       mov       rdx,r14
       mov       rcx,offset MT_System.Reflection.Emit.TypeBuilder
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M00_L07
       mov       rcx,r14
       mov       rdx,2709BE70CD8
       mov       rax,[r15+0B0]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       short M00_L18
       mov       rcx,2709BE70CD8
       call      qword ptr [7FFD6DF0D398]; System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       near ptr M00_L19
       mov       rcx,2709BE70CD8
       call      00007FFDCDB3F330
       test      eax,eax
       je        near ptr M00_L07
       mov       rcx,2709BE70CD8
       call      qword ptr [7FFD6DE4A400]
       mov       r15d,[rax+8]
       test      r15d,r15d
       jle       short M00_L18
       lea       r13,[rax+10]
M00_L17:
       mov       rcx,[r13]
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+0B0]
       call      qword ptr [rax+20]
       test      eax,eax
       je        near ptr M00_L07
       add       r13,8
       dec       r15d
       jne       short M00_L17
M00_L18:
       inc       dword ptr [rdi+14]
       mov       rcx,[rdi+8]
       mov       edx,[rdi+10]
       cmp       [rcx+8],edx
       jbe       short M00_L24
       lea       r8d,[rdx+1]
       mov       [rdi+10],r8d
       mov       r8,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       jmp       near ptr M00_L07
M00_L19:
       mov       rcx,r14
       mov       rdx,2709BE70CD8
       call      qword ptr [7FFD6E774B40]
       mov       r15d,eax
       jmp       near ptr M00_L06
M00_L20:
       mov       rcx,23007001B88
       mov       rdx,[rcx]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L21:
       mov       rcx,r14
       mov       rax,[r15+70]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L09
M00_L22:
       mov       rcx,r14
       mov       rax,[r15+58]
       call      qword ptr [rax]
       mov       r12,rax
       jmp       near ptr M00_L10
M00_L23:
       mov       edx,1
       jmp       near ptr M00_L04
M00_L24:
       mov       rcx,rdi
       mov       rdx,r14
       call      qword ptr [7FFD6E07E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       jmp       near ptr M00_L07
; Total bytes of code 881
```
```assembly
; DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper.GetLoadableTypes(System.Reflection.Assembly)
; 		assembly = assembly.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return assembly.GetTypes();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			return [.. ex.Types
; 			^^^^^^^^^^^^^^^^^^^
; 				.Where(static type => type is not null)
; 				                                       
; 				.Cast<Type>()];
; 				               
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,28
       lea       rbp,[rsp+40]
       test      rcx,rcx
       je        short M01_L03
       mov       rax,offset MT_System.Reflection.RuntimeAssembly
       cmp       [rcx],rax
       jne       short M01_L01
       call      qword ptr [7FFD6E040218]; System.Reflection.Assembly.GetTypes()
M01_L00:
       mov       [rbp-20],rax
       jmp       short M01_L02
M01_L01:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       jmp       short M01_L00
M01_L02:
       mov       rax,[rbp-20]
       add       rsp,28
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M01_L03:
       call      qword ptr [7FFD6E4B74B0]
       mov       ecx,5F
       mov       rdx,7FFD6E302650
       call      qword ptr [7FFD6E127798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFD6E1D4F28
       call      qword ptr [7FFD6E127798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF07840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,0D
       mov       rdx,7FFD6E302650
       call      qword ptr [7FFD6E127798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFD6DF07840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFD6E7750C8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFD6E7750E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       cmp       [rcx],ecx
       call      qword ptr [7FFD6E4BF798]
       mov       rbx,rax
       test      byte ptr [7FFD6E525D18],1
       jne       short M01_L04
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.AssemblyExtensionsHelper+<>c
       call      qword ptr [7FFD6DF05728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
M01_L04:
       mov       rsi,23007001F68
       mov       r8,[rsi]
       test      r8,r8
       jne       short M01_L05
       mov       rcx,offset MT_System.Func<System.Type, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,23007001F60
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFD6E4BB780
       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,rsi
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       r8,rdi
M01_L05:
       mov       rdx,rbx
       mov       rcx,7FFD6E525E68
       call      qword ptr [7FFD6E2947C8]; System.Linq.Enumerable.Where[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       mov       rdx,rax
       mov       rcx,7FFD6E525F80
       call      qword ptr [7FFD6E4BF738]
       mov       rdx,rax
       mov       rcx,7FFD6E526008
       call      qword ptr [7FFD6E296B50]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-20],rax
       lea       rax,[M01_L02]
       add       rsp,28
       ret
; Total bytes of code 415
```
```assembly
; System.Runtime.CompilerServices.TypeHandle.CanCastToWorker(System.Runtime.CompilerServices.TypeHandle, System.Runtime.CompilerServices.TypeHandle, Boolean)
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
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       ecx,esi
       and       ecx,2
       mov       edx,ebx
       and       edx,2
       or        ecx,edx
       jne       short M02_L00
       mov       ecx,[rbx]
       and       ecx,0F0000
       cmp       ecx,50000
       je        short M02_L02
M02_L00:
       mov       rcx,rsi
       mov       [rbp-98],rcx
       mov       rdx,rbx
       mov       [rbp-0A0],rdx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFDCD969030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       mov       rdx,[rbp-0A0]
       call      qword ptr [rax]
       mov       edi,eax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFDCD969038]; CORINFO_HELP_JIT_PINVOKE_END
       test      edi,edi
       setne     dil
       movzx     edi,dil
M02_L01:
       movzx     eax,dil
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
M02_L02:
       mov       rcx,[rbx+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx]
       cmp       rcx,rsi
       jne       short M02_L04
M02_L03:
       movzx     edi,dil
       jmp       short M02_L01
M02_L04:
       mov       rdx,rsi
       call      qword ptr [7FFDCD984D48]
       test      eax,eax
       je        near ptr M02_L00
       jmp       short M02_L03
; Total bytes of code 211
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M03_L00
       cmp       [rdx],rcx
       jne       short M03_L01
M03_L00:
       mov       rax,rdx
       ret
M03_L01:
       mov       rax,[rdx]
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M03_L00
M03_L02:
       test      rax,rax
       je        short M03_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M03_L00
       test      rax,rax
       je        short M03_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M03_L00
       test      rax,rax
       je        short M03_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M03_L00
       test      rax,rax
       je        short M03_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M03_L00
       jmp       short M03_L02
M03_L03:
       xor       edx,edx
       jmp       short M03_L00
; Total bytes of code 88
```
```assembly
; System.RuntimeType.get_IsActualInterface()
       mov       rax,[rcx+18]
       test      al,2
       jne       short M04_L01
       mov       eax,[rax]
       and       eax,0F0000
       cmp       eax,0C0000
       sete      al
       movzx     eax,al
M04_L00:
       ret
M04_L01:
       xor       eax,eax
       jmp       short M04_L00
; Total bytes of code 31
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M05_L00
       lea       rax,[rcx+rdx*8+10]
       mov       rcx,[rcx]
       mov       rdx,[rcx+30]
       test      r8,r8
       je        short M05_L02
       cmp       rdx,[r8]
       je        short M05_L01
       mov       r10,offset MT_System.Object[]
       cmp       rcx,r10
       je        short M05_L01
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFD6DF0D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
M05_L00:
       call      qword ptr [7FFD6E774BD0]
       int       3
M05_L01:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFDCDB93B20
M05_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
; Total bytes of code 94
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       mov       edi,[rbx+10]
       lea       ebp,[rdi+1]
       mov       ecx,ebp
       mov       rdx,[rbx+8]
       cmp       dword ptr [rdx+8],0
       jne       short M06_L01
       mov       edx,4
M06_L00:
       mov       eax,7FFFFFC7
       cmp       edx,7FFFFFC7
       cmova     edx,eax
       cmp       edx,ecx
       cmovl     edx,ecx
       mov       rcx,rbx
       call      qword ptr [7FFDCD98ED08]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].set_Capacity(Int32)
       mov       [rbx+10],ebp
       mov       rcx,[rbx+8]
       movsxd    rdx,edi
       mov       r8,rsi
       call      qword ptr [7FFDCD969008]; Precode of System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       nop
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M06_L01:
       mov       rdx,[rbx+8]
       mov       edx,[rdx+8]
       add       edx,edx
       jmp       short M06_L00
; Total bytes of code 105
```

