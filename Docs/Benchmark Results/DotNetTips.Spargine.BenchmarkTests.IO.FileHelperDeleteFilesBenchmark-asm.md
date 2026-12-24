## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.BenchmarkTests.IO.FileHelperDeleteFilesBenchmark.DeleteFiles()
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
       xor       eax,eax
       mov       [rbp-68],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       test      rsi,rsi
       je        near ptr M00_L46
       mov       rcx,offset MT_DotNetTips.Spargine.Core.SimpleResult<System.Collections.ObjectModel.ReadOnlyCollection<System.String>>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.DistinctConcurrentBag<System.Exception>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,offset MT_System.Collections.Concurrent.ConcurrentBag<System.Exception>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,offset MT_System.Threading.ThreadLocal<System.Collections.Concurrent.ConcurrentBag<System.Exception>+WorkStealingQueue>
       call      CORINFO_HELP_NEWFAST
       mov       r13,rax
       mov       rcx,offset MT_System.Threading.ThreadLocal<System.Collections.Concurrent.ConcurrentBag<System.Exception>+WorkStealingQueue>+LinkedSlot
       call      CORINFO_HELP_NEWSFAST
       xor       ecx,ecx
       mov       [rax+18],rcx
       lea       rcx,[r13+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],rcx
       mov       byte ptr [r13+1D],0
       mov       rcx,269E54022D0
       mov       r12,[rcx]
       mov       rax,[r12+18]
       mov       rcx,rax
       mov       [rbp-88],rcx
       cmp       [rcx],cl
       call      qword ptr [7FFC0FC8FBE8]; System.Threading.Lock.EnterAndGetCurrentThreadId()
       mov       ecx,eax
       mov       rdx,[rbp-88]
       mov       [rbp-0D8],rdx
       mov       [rbp-6C],ecx
       mov       rax,[r12+10]
       mov       r8d,[rax+10]
       mov       [rbp-70],r8d
       mov       r9d,r8d
       mov       [rbp-3C],r9d
       test      r9d,r9d
       jg        short M00_L00
       mov       r10d,[r12+20]
       jmp       short M00_L01
M00_L00:
       mov       r10,rax
       lea       edx,[r9-1]
       cmp       edx,r8d
       jae       near ptr M00_L37
       mov       rcx,[r10+8]
       cmp       edx,[rcx+8]
       jae       near ptr M00_L38
       mov       r10d,[rcx+rdx*4+10]
       mov       [rbp-40],r10d
       mov       r9d,[rbp-3C]
       mov       r10d,[rbp-40]
M00_L01:
       mov       [rbp-80],rax
       mov       rdx,[r12+8]
       mov       ecx,[rdx+38]
       sub       ecx,[rdx+40]
       inc       ecx
       cmp       [rax],al
       test      ecx,ecx
       jl        near ptr M00_L23
       mov       rdx,[rax+8]
       cmp       [rdx+8],ecx
       jge       near ptr M00_L04
       mov       rdx,[rax+8]
       cmp       dword ptr [rdx+8],0
       jne       near ptr M00_L06
       mov       edx,4
M00_L02:
       mov       r11d,7FFFFFC7
       cmp       edx,7FFFFFC7
       cmova     edx,r11d
       cmp       edx,ecx
       cmovl     edx,ecx
       cmp       edx,r8d
       jl        near ptr M00_L24
       mov       rcx,[rax+8]
       cmp       [rcx+8],edx
       je        near ptr M00_L30
       test      edx,edx
       jle       near ptr M00_L36
       mov       [rbp-40],r10d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rbp-90],rax
       mov       r10d,[rbp-70]
       test      r10d,r10d
       jle       near ptr M00_L03
       mov       r9,[rbp-80]
       mov       rcx,[r9+8]
       mov       rdx,rcx
       mov       [rbp-98],rdx
       mov       [rbp-48],r10d
       test      rdx,rdx
       je        near ptr M00_L33
       mov       rcx,[rdx]
       cmp       rcx,[rax]
       jne       near ptr M00_L29
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L28
       cmp       r10d,[rdx+8]
       ja        near ptr M00_L27
       cmp       r10d,[rax+8]
       ja        near ptr M00_L26
       mov       r8d,r10d
       movzx     r10d,word ptr [rcx]
       imul      r8,r10
       add       rdx,10
       lea       r10,[rax+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L32
       mov       rax,[rbp-90]
       cmp       r8,4000
       ja        near ptr M00_L31
       mov       rcx,r10
       call      00007FFC6F2506F0
       cmp       dword ptr [7FFC6F593B10],0
       jne       near ptr M00_L25
       mov       rax,[rbp-90]
M00_L03:
       mov       r8,[rbp-80]
       lea       rcx,[r8+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-80]
       mov       r9d,[rbp-3C]
       mov       r10d,[rbp-40]
M00_L04:
       mov       rcx,[rax+8]
       mov       ecx,[rcx+8]
       mov       rax,[r12+8]
       mov       [rbp-0A0],rax
       mov       [rbp-40],r10d
       mov       [rbp-4C],r10d
       cmp       qword ptr [rax+8],0
       jne       near ptr M00_L05
       xor       ecx,ecx
       call      qword ptr [7FFC0F635A88]; System.Collections.HashHelpers.GetPrime(Int32)
       mov       [rbp-5C],eax
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rbp-0C0],rax
       movsxd    rdx,dword ptr [rbp-5C]
       mov       rcx,offset MT_System.Collections.Generic.Dictionary<System.Int32, System.Boolean>+Entry[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rbp-0C8],rax
       mov       r10,[rbp-0A0]
       mov       dword ptr [r10+3C],0FFFFFFFF
       mov       rax,0FFFFFFFFFFFFFFFF
       mov       ecx,[rbp-5C]
       xor       edx,edx
       div       rcx
       inc       rax
       mov       [r10+30],rax
       lea       rcx,[r10+8]
       mov       rdx,[rbp-0C0]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-0A0]
       lea       rcx,[rax+10]
       mov       rdx,[rbp-0C8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       r9d,[rbp-3C]
M00_L05:
       mov       rax,[rbp-0A0]
       mov       r8,[rax+10]
       mov       [rbp-0A8],r8
       mov       r11,[rax+18]
       mov       [rbp-0B0],r11
       test      r11,r11
       je        short M00_L07
       mov       rcx,r11
       mov       edx,[rbp-4C]
       mov       r11,7FFC0F5810D8
       call      qword ptr [r11]
       jmp       short M00_L08
M00_L06:
       mov       rdx,[rax+8]
       mov       edx,[rdx+8]
       add       edx,edx
       jmp       near ptr M00_L02
M00_L07:
       mov       edx,[rbp-4C]
       mov       ecx,edx
       mov       eax,ecx
M00_L08:
       mov       [rbp-50],eax
       xor       r10d,r10d
       mov       [rbp-54],r10d
       mov       r9,[rbp-0A0]
       mov       rdx,[r9+8]
       mov       ecx,eax
       imul      rcx,[r9+30]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M00_L38
       mov       ecx,ecx
       lea       r11,[rdx+rcx*4+10]
       mov       [rbp-0B8],r11
       mov       r8d,[r11]
       dec       r8d
       mov       rcx,[rbp-0B0]
       test      rcx,rcx
       je        near ptr M00_L11
       mov       rdx,[rbp-0A8]
       cmp       [rdx+8],r8d
       jbe       near ptr M00_L14
M00_L09:
       mov       r8d,r8d
       shl       r8,4
       mov       [rbp-78],r8
       cmp       [rdx+r8+10],eax
       jne       short M00_L10
       mov       [rbp-0A8],rdx
       mov       edx,[rdx+r8+18]
       mov       r8d,[rbp-40]
       mov       r11,7FFC0F5810D0
       call      qword ptr [r11]
       test      eax,eax
       mov       rcx,[rbp-0B0]
       mov       rdx,[rbp-0A8]
       mov       r8,[rbp-78]
       jne       near ptr M00_L22
M00_L10:
       mov       r8d,[rdx+r8+14]
       mov       r10d,[rbp-54]
       inc       r10d
       cmp       [rdx+8],r10d
       jb        near ptr M00_L21
       cmp       [rdx+8],r8d
       mov       [rbp-54],r10d
       mov       eax,[rbp-50]
       ja        short M00_L09
       jmp       short M00_L14
M00_L11:
       mov       rdx,[rbp-0A8]
       cmp       [rdx+8],r8d
       jbe       short M00_L14
M00_L12:
       mov       r8d,r8d
       shl       r8,4
       cmp       [rdx+r8+10],eax
       jne       short M00_L13
       mov       ecx,[rbp-40]
       cmp       [rdx+r8+18],ecx
       je        near ptr M00_L22
M00_L13:
       mov       r8d,[rdx+r8+14]
       mov       r10d,[rbp-54]
       inc       r10d
       cmp       [rdx+8],r10d
       jb        near ptr M00_L21
       cmp       [rdx+8],r8d
       mov       [rbp-54],r10d
       mov       eax,[rbp-50]
       ja        short M00_L12
M00_L14:
       mov       r9,[rbp-0A0]
       cmp       dword ptr [r9+40],0
       jg        near ptr M00_L16
       mov       r8d,[r9+38]
       mov       [rbp-58],r8d
       cmp       [rdx+8],r8d
       jne       short M00_L15
       mov       ecx,[r9+38]
       call      qword ptr [7FFC0F7A5038]; System.Collections.HashHelpers.ExpandPrime(Int32)
       mov       edx,eax
       mov       rcx,[rbp-0A0]
       xor       r8d,r8d
       call      qword ptr [7FFC0FE944E0]
       mov       r8,[rbp-0A0]
       mov       rcx,[r8+8]
       mov       edx,[rbp-50]
       mov       r9d,edx
       imul      r9,[r8+30]
       shr       r9,20
       inc       r9
       mov       eax,[rcx+8]
       mov       r10d,eax
       imul      r9,r10
       shr       r9,20
       cmp       r9d,eax
       jae       near ptr M00_L38
       mov       r9d,r9d
       lea       r11,[rcx+r9*4+10]
       mov       rcx,r11
       mov       [rbp-0B8],rcx
       mov       eax,edx
       mov       r9,r8
M00_L15:
       mov       r8d,[rbp-58]
       lea       edx,[r8+1]
       mov       [r9+38],edx
       mov       rdx,[r9+10]
       jmp       short M00_L17
M00_L16:
       mov       r10d,[r9+3C]
       mov       r8d,r10d
       cmp       r10d,[rdx+8]
       jae       near ptr M00_L38
       shl       r10,4
       mov       r10d,[rdx+r10+14]
       neg       r10d
       add       r10d,0FFFFFFFD
       mov       [r9+3C],r10d
       dec       dword ptr [r9+40]
M00_L17:
       cmp       r8d,[rdx+8]
       jae       near ptr M00_L38
       mov       r10d,r8d
       shl       r10,4
       lea       rdx,[rdx+r10+10]
       mov       [rdx],eax
       mov       r11,[rbp-0B8]
       mov       eax,[r11]
       dec       eax
       mov       [rdx+4],eax
       mov       ecx,[rbp-40]
       mov       [rdx+8],ecx
       mov       byte ptr [rdx+0C],0
       inc       r8d
       mov       [r11],r8d
       inc       dword ptr [r9+44]
       mov       r9d,[rbp-3C]
       test      r9d,r9d
       jg        short M00_L18
       mov       [rbp-40],ecx
       lea       r9d,[rcx+1]
       mov       [r12+20],r9d
       jmp       short M00_L20
M00_L18:
       mov       rax,[r12+10]
       mov       [rbp-0D0],rax
       dec       r9d
       mov       r8d,[rax+10]
       cmp       r9d,r8d
       jae       near ptr M00_L37
       dec       r8d
       mov       [rax+10],r8d
       cmp       r9d,r8d
       jl        near ptr M00_L39
M00_L19:
       inc       dword ptr [rax+14]
       mov       [rbp-40],ecx
M00_L20:
       inc       dword ptr [r12+24]
       jmp       near ptr M00_L40
M00_L21:
       call      qword ptr [7FFC0F857A08]
       int       3
M00_L22:
       mov       ecx,[rbp-4C]
       call      qword ptr [7FFC0FD3FE70]
       int       3
M00_L23:
       mov       ecx,16
       mov       edx,0D
       call      qword ptr [7FFC0FBF6850]
       int       3
M00_L24:
       mov       ecx,7
       mov       edx,0F
       call      qword ptr [7FFC0FBF6850]
       int       3
M00_L25:
       call      CORINFO_HELP_POLL_GC
       mov       rax,[rbp-90]
       jmp       near ptr M00_L03
M00_L26:
       jmp       short M00_L34
M00_L27:
       jmp       short M00_L34
M00_L28:
       jmp       short M00_L34
M00_L29:
       jmp       short M00_L34
M00_L30:
       mov       rax,[rbp-80]
       jmp       near ptr M00_L04
M00_L31:
       mov       rcx,r10
       call      qword ptr [7FFC0FBFF138]
       mov       rax,[rbp-90]
       jmp       near ptr M00_L03
M00_L32:
       mov       rcx,r10
       call      qword ptr [7FFC0F635818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,[rbp-90]
       jmp       near ptr M00_L03
M00_L33:
       xor       ecx,ecx
       mov       [rbp-44],ecx
       jmp       short M00_L35
M00_L34:
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFC0FC86F28]; System.Array.GetLowerBound(Int32)
       mov       [rbp-44],eax
       mov       rax,[rbp-90]
M00_L35:
       mov       rcx,rax
       xor       edx,edx
       call      qword ptr [7FFC0FC86F28]; System.Array.GetLowerBound(Int32)
       mov       r9d,eax
       mov       ecx,[rbp-48]
       mov       [rsp+20],ecx
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,[rbp-98]
       mov       edx,[rbp-44]
       mov       r8,[rbp-90]
       call      qword ptr [7FFC0FC86F40]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       mov       rax,[rbp-90]
       jmp       near ptr M00_L03
M00_L36:
       mov       rcx,2AA7A281948
       mov       rax,[rbp-80]
       mov       [rax+8],rcx
       jmp       near ptr M00_L04
M00_L37:
       call      qword ptr [7FFC0FD35518]
       int       3
M00_L38:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L39:
       mov       [rbp-40],ecx
       sub       r8d,r9d
       mov       [rsp+20],r8d
       mov       r8,[rax+8]
       mov       rcx,[rax+8]
       lea       edx,[r9+1]
       call      qword ptr [7FFC0FB7D7B8]; System.Array.Copy(System.Array, Int32, System.Array, Int32, Int32)
       mov       rax,[rbp-0D0]
       mov       ecx,[rbp-40]
       jmp       near ptr M00_L19
M00_L40:
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-6C]
       call      qword ptr [7FFC0FC8FD20]; System.Threading.Lock.Exit(ThreadId)
       mov       r12d,[rbp-40]
       mov       ecx,r12d
       not       ecx
       mov       [r13+18],ecx
       mov       byte ptr [r13+1C],1
       lea       rcx,[r15+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+8]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,269E54022E8
       mov       r15,[rcx]
       lea       rcx,[r14+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<System.Exception>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       [rsp+20],r15
       mov       rcx,r13
       mov       edx,0C
       mov       r8d,1F
       mov       r9d,1
       call      qword ptr [7FFC0FC8FD50]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32, Int32, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       lea       rcx,[r14+18]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rdi+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.DistinctConcurrentBag<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,offset MT_System.Collections.Concurrent.ConcurrentBag<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,offset MT_System.Threading.ThreadLocal<System.Collections.Concurrent.ConcurrentBag<System.String>+WorkStealingQueue>
       call      CORINFO_HELP_NEWFAST
       mov       r13,rax
       mov       rcx,offset MT_System.Threading.ThreadLocal<System.Collections.Concurrent.ConcurrentBag<System.String>+WorkStealingQueue>+LinkedSlot
       call      CORINFO_HELP_NEWSFAST
       xor       ecx,ecx
       mov       [rax+18],rcx
       lea       rcx,[r13+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],rcx
       mov       byte ptr [r13+1D],0
       mov       rcx,269E54022F0
       mov       rcx,[rcx]
       xor       edx,edx
       call      qword ptr [7FFC0FC8FBD0]; System.Threading.ThreadLocal`1+IdManager[[System.__Canon, System.Private.CoreLib]].GetId(Boolean)
       mov       ecx,eax
       not       ecx
       mov       [r13+18],ecx
       mov       byte ptr [r13+1C],1
       lea       rcx,[r15+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+8]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,269E5400048
       mov       r15,[rcx]
       lea       rcx,[r14+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       [rsp+20],r15
       mov       rcx,r13
       mov       edx,0C
       mov       r8d,1F
       mov       r9d,1
       call      qword ptr [7FFC0FC8FD50]; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32, Int32, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       lea       rcx,[r14+18]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rdi+18]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rdi+20],rcx
       mov       rcx,[rsi+8]
       mov       r14,offset MT_System.Collections.Generic.List<System.String>
       cmp       [rcx],r14
       jne       near ptr M00_L47
       mov       r15d,[rcx+10]
M00_L41:
       mov       rcx,r14
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       test      r15d,r15d
       jl        near ptr M00_L48
       test      r15d,r15d
       je        near ptr M00_L49
       mov       edx,r15d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       lea       rcx,[r13+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
M00_L42:
       xor       r12d,r12d
       test      r15d,r15d
       jle       short M00_L45
M00_L43:
       mov       rcx,[rsi+8]
       cmp       [rcx],r14
       jne       near ptr M00_L50
       mov       edx,r12d
       call      qword ptr [7FFC0F723578]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Item(Int32)
M00_L44:
       mov       rcx,rax
       mov       rdx,rdi
       mov       r8,r13
       xor       r9d,r9d
       call      qword ptr [7FFC0FC8F9F0]; DotNetTips.Spargine.IO.FileHelper.ProcessFileDeletion(System.String, DotNetTips.Spargine.Core.SimpleResult`1<System.Collections.ObjectModel.ReadOnlyCollection`1<System.String>>, System.Collections.Generic.List`1<System.String>, Boolean)
       test      eax,eax
       jne       short M00_L45
       add       r12d,1
       jo        near ptr M00_L51
       cmp       r12d,r15d
       jl        short M00_L43
M00_L45:
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       rdx,r13
       call      qword ptr [7FFC0FA56AF0]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IList`1<System.__Canon>)
       mov       rcx,rdi
       mov       rdx,rsi
       call      qword ptr [7FFC0FC8FA08]; DotNetTips.Spargine.Core.SimpleResult`1[[System.__Canon, System.Private.CoreLib]].SetValue(System.__Canon)
       mov       [rbp-68],rdi
       mov       rcx,[rbx+90]
       lea       r8,[rbp-68]
       mov       rdx,7FFC0FD17F50
       cmp       [rcx],ecx
       call      qword ptr [7FFC0FC8FF18]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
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
M00_L46:
       call      qword ptr [7FFC0FBFF1F8]
       mov       ecx,0A65
       mov       rdx,7FFC0FD0E330
       call      qword ptr [7FFC0F857798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F637858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFC0FD0E330
       call      qword ptr [7FFC0F857798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F637858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC0FD3F780]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC0FD3D0B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L47:
       mov       r11,7FFC0F5810E0
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L41
M00_L48:
       mov       ecx,16
       mov       edx,0D
       call      qword ptr [7FFC0FBF6850]
       int       3
M00_L49:
       mov       rcx,269E5400230
       mov       rdx,[rcx]
       lea       rcx,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L42
M00_L50:
       mov       edx,r12d
       mov       r11,7FFC0F5810E8
       call      qword ptr [r11]
       jmp       near ptr M00_L44
M00_L51:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       cmp       qword ptr [rbp-0D8],0
       je        short M00_L52
       mov       rcx,[rbp-0D8]
       mov       edx,[rbp-6C]
       call      qword ptr [7FFC0FC8FD20]; System.Threading.Lock.Exit(ThreadId)
M00_L52:
       nop
       add       rsp,38
       ret
; Total bytes of code 2763
```
```assembly
; System.Threading.Lock.EnterAndGetCurrentThreadId()
       sub       rsp,28
       mov       rax,gs:[58]
       mov       rax,[rax+30]
       add       rax,284
       mov       r8d,[rax+10]
       test      r8d,r8d
       je        short M01_L00
       mov       eax,[rcx+14]
       mov       [rsp+24],eax
       test      al,3
       je        short M01_L02
M01_L00:
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFC0FC8FC48]; System.Threading.Lock.TryEnterSlow(Int32, ThreadId)
M01_L01:
       nop
       add       rsp,28
       ret
M01_L02:
       lea       edx,[rax+1]
       lea       r10,[rcx+14]
       lock cmpxchg [r10],edx
       mov       edx,[rsp+24]
       cmp       eax,edx
       jne       short M01_L00
       mov       [rcx+10],r8d
       mov       eax,r8d
       jmp       short M01_L01
; Total bytes of code 89
```
```assembly
; System.Collections.HashHelpers.GetPrime(Int32)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       test      ebx,ebx
       jl        short M02_L02
       mov       rsi,7FFC6E441690
       xor       edi,edi
       mov       ebp,48
M02_L00:
       mov       r14d,[rsi+rdi]
       cmp       r14d,ebx
       jl        short M02_L01
       mov       rcx,7FFC0FD83520
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,r14d
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M02_L01:
       mov       rcx,7FFC0FD83524
       call      CORINFO_HELP_COUNTPROFILE32
       add       rdi,4
       dec       ebp
       jne       short M02_L00
       jmp       short M02_L03
M02_L02:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC0FD3CB58]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F9B4420]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L03:
       mov       esi,ebx
       or        esi,1
       jmp       short M02_L06
M02_L04:
       mov       ecx,esi
       call      qword ptr [7FFC0FD3CB70]
       test      eax,eax
       je        short M02_L05
       lea       ecx,[rsi-1]
       mov       edx,288DF0CB
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,4
       add       eax,edx
       imul      eax,65
       sub       ecx,eax
       jne       short M02_L07
       mov       rcx,7FFC0FD8352C
       call      CORINFO_HELP_COUNTPROFILE32
M02_L05:
       mov       rcx,7FFC0FD83530
       call      CORINFO_HELP_COUNTPROFILE32
       add       esi,2
M02_L06:
       cmp       esi,7FFFFFFF
       jl        short M02_L04
       jmp       short M02_L08
M02_L07:
       mov       rcx,7FFC0FD83528
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,esi
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M02_L08:
       mov       rcx,7FFC0FD83534
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,ebx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
; Total bytes of code 288
```
```assembly
; System.Collections.HashHelpers.ExpandPrime(Int32)
       lea       edx,[rcx+rcx]
       cmp       edx,7FFFFFC3
       ja        short M03_L01
M03_L00:
       mov       ecx,edx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       jmp       qword ptr [rax]
M03_L01:
       cmp       ecx,7FFFFFC3
       jge       short M03_L00
       mov       eax,7FFFFFC3
       ret
; Total bytes of code 37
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
       jbe       near ptr M04_L06
       cmp       r8,40
       ja        short M04_L03
M04_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M04_L01
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M04_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
M04_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M04_L02:
       vzeroupper
       ret
M04_L03:
       cmp       r8,800
       ja        near ptr M04_L11
       cmp       r8,100
       jae       near ptr M04_L09
M04_L04:
       mov       r9,r8
       shr       r9,6
M04_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M04_L05
       and       r8,3F
       cmp       r8,10
       ja        near ptr M04_L00
       jmp       short M04_L01
M04_L06:
       test      r8b,18
       jne       short M04_L07
       test      r8b,4
       jne       short M04_L08
       test      r8,r8
       je        short M04_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M04_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M04_L02
M04_L07:
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M04_L02
M04_L08:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M04_L02
M04_L09:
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
       jmp       near ptr M04_L04
M04_L10:
       cmp       rcx,rdx
       jne       short M04_L11
       cmp       [rdx],dl
       jmp       near ptr M04_L02
M04_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC0F6366E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 335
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
       je        short M05_L00
       cmp       edx,eax
       jae       short M05_L01
       add       eax,edx
       cdqe
       mov       eax,[rcx+rax*4+10]
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       xor       eax,eax
       add       rsp,20
       pop       rbx
       ret
M05_L01:
       call      qword ptr [7FFC6F0B3668]
       mov       rbx,rax
       call      qword ptr [7FFC6F0BE8F8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC6F0BD088]
       mov       rcx,rbx
       call      qword ptr [7FFC6F0A8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 88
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
       je        near ptr M06_L09
       test      rsi,rsi
       je        near ptr M06_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M06_L00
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
       jne       near ptr M06_L10
M06_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M06_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC6F0BA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M06_L07
       sub       edi,eax
       js        near ptr M06_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M06_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC6F0BA390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M06_L06
       sub       ebp,eax
       js        near ptr M06_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M06_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M06_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC6F0BA2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M06_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M06_L16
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
M06_L01:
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
       jne       short M06_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC6F0BD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M06_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M06_L15
M06_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M06_L04:
       cmp       r8,4000
       jbe       short M06_L05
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
M06_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC6F0BA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M06_L02
       jmp       near ptr M06_L14
M06_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC6F0D1928]
       int       3
M06_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC6F0D1928]
       int       3
M06_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC6F0BC210]
       int       3
M06_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC6F0BC210]
       int       3
M06_L10:
       call      qword ptr [7FFC6F0B3788]
       mov       rbx,rax
       call      qword ptr [7FFC6F0BED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC6F0BD7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC6F0A8FC0]; CORINFO_HELP_THROW
       int       3
M06_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC6F0D1910]
       int       3
M06_L12:
       call      qword ptr [7FFC6F0B3550]
       mov       rdi,rax
       call      qword ptr [7FFC6F0BDC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC6F0BC1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC6F0A8FC0]; CORINFO_HELP_THROW
       int       3
M06_L13:
       call      qword ptr [7FFC6F0B3550]
       mov       rbp,rax
       call      qword ptr [7FFC6F0BDC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC6F0BC1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC6F0A8FC0]; CORINFO_HELP_THROW
       int       3
M06_L14:
       call      qword ptr [7FFC6F0A9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M06_L02
M06_L15:
       call      qword ptr [7FFC6F0A9040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M06_L03
M06_L16:
       call      qword ptr [7FFC6F0B3578]
       mov       rbx,rax
       call      qword ptr [7FFC6F0BE6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC6F0BC240]
       mov       rcx,rbx
       call      qword ptr [7FFC6F0A8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```
```assembly
; System.Array.Copy(System.Array, Int32, System.Array, Int32, Int32)
       sub       rsp,38
       mov       r10d,[rsp+60]
       test      rcx,rcx
       je        near ptr M07_L04
       test      r8,r8
       je        near ptr M07_L04
       mov       rax,[rcx]
       cmp       rax,[r8]
       jne       near ptr M07_L04
       cmp       dword ptr [rax+4],18
       jne       near ptr M07_L04
       mov       r11d,r10d
       or        r11d,edx
       or        r11d,r9d
       jl        near ptr M07_L04
       lea       r11d,[rdx+r10]
       cmp       r11d,[rcx+8]
       ja        near ptr M07_L04
       lea       r11d,[r9+r10]
       cmp       r11d,[r8+8]
       ja        short M07_L04
       movzx     r11d,word ptr [rax]
       mov       r10d,r10d
       imul      r10,r11
       mov       edx,edx
       imul      rdx,r11
       lea       rdx,[rcx+rdx+10]
       mov       ecx,r9d
       imul      rcx,r11
       lea       rcx,[r8+rcx+10]
       test      dword ptr [rax],1000000
       je        short M07_L02
       cmp       r10,4000
       jbe       short M07_L00
       mov       r8,r10
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,38
       jmp       qword ptr [rax]
M07_L00:
       mov       r8,r10
       call      qword ptr [7FFC6F0BA630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       short M07_L05
M07_L01:
       add       rsp,38
       ret
M07_L02:
       cmp       r10,10
       je        short M07_L03
       mov       r8,r10
       call      qword ptr [7FFC6F0BD930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M07_L01
M07_L03:
       movups    xmm0,[rdx]
       movups    [rcx],xmm0
       jmp       short M07_L01
M07_L04:
       mov       [rsp+20],r10d
       xor       eax,eax
       mov       [rsp+28],eax
       call      qword ptr [7FFC6F0BA328]
       jmp       short M07_L01
M07_L05:
       call      qword ptr [7FFC6F0A9040]; CORINFO_HELP_POLL_GC
       jmp       short M07_L01
; Total bytes of code 234
```
```assembly
; System.Threading.Lock.Exit(ThreadId)
       push      rbx
       sub       rsp,20
       cmp       [rcx+10],edx
       jne       short M08_L02
       mov       ebx,[rcx+18]
       test      ebx,ebx
       jne       short M08_L00
       xor       edx,edx
       mov       [rcx+10],edx
       lea       rdx,[rcx+14]
       mov       eax,0FFFFFFFF
       lock xadd [rdx],eax
       lea       edx,[rax-1]
       cmp       edx,80
       jb        short M08_L01
       call      qword ptr [7FFC0FD3F888]
       jmp       short M08_L01
M08_L00:
       dec       ebx
       mov       [rcx+18],ebx
M08_L01:
       add       rsp,20
       pop       rbx
       ret
M08_L02:
       call      qword ptr [7FFC0FD3F870]
       int       3
; Total bytes of code 72
```
```assembly
; DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32, Int32, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
; 	private ConcurrentHashSet(int concurrencyLevel, int capacity, bool growLockArray, IEqualityComparer<T> comparer)
; 	^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		comparer = comparer.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		concurrencyLevel = Math.Max(concurrencyLevel, 1);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		capacity = Math.Max(capacity, 0);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		if (capacity < concurrencyLevel)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			capacity = concurrencyLevel;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var locks = CreateLockObjects(concurrencyLevel);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var countPerLock = new int[locks.Length];
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var buckets = new Node[capacity];
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		this._tables = new Tables(buckets, locks, countPerLock);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		this._growLockArray = growLockArray;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		this._budget = buckets.Length / locks.Length;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		this._comparer = comparer;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       [rsp+30],rcx
       mov       rdi,rcx
       mov       ebx,edx
       mov       esi,r8d
       mov       ebp,r9d
       mov       r14,[rsp+0A0]
       mov       r15,[rdi]
       test      r14,r14
       je        near ptr M09_L06
       mov       edx,1
       test      ebx,ebx
       cmovle    ebx,edx
       xor       edx,edx
       test      esi,esi
       cmovl     esi,edx
       cmp       esi,ebx
       cmovl     esi,ebx
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.Object[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r13,rax
       xor       r12d,r12d
       test      ebx,ebx
       jle       short M09_L01
       mov       rax,offset MT_System.Object
       mov       [rsp+28],rax
M09_L00:
       mov       rcx,rax
       call      CORINFO_HELP_NEWSFAST
       lea       rcx,[r13+r12*8+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       add       r12d,1
       jo        near ptr M09_L07
       cmp       r12d,ebx
       mov       rax,[rsp+28]
       jl        short M09_L00
M09_L01:
       mov       edx,[r13+8]
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,[r15+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M09_L04
M09_L02:
       movsxd    rdx,esi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rsi,rax
       mov       rcx,[r15+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M09_L05
M09_L03:
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       lea       rcx,[r15+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+18]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rdi+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rdi+1C],bpl
       mov       eax,[rsi+8]
       xor       edx,edx
       div       dword ptr [r13+8]
       mov       [rdi+18],eax
       lea       rcx,[rdi+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       nop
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
M09_L04:
       mov       rcx,r15
       mov       rdx,7FFC0FD20258
       call      qword ptr [7FFC0F63C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M09_L02
M09_L05:
       mov       rcx,r15
       mov       rdx,7FFC0FD204A0
       call      qword ptr [7FFC0F63C5B8]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M09_L03
M09_L06:
       call      qword ptr [7FFC0FBFF1F8]
       mov       ecx,6BC8
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F637858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,10EB
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F637858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC0FD3F780]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC0FD3D0B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M09_L07:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 543
```
```assembly
; System.Threading.ThreadLocal`1+IdManager[[System.__Canon, System.Private.CoreLib]].GetId(Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,58
       lea       rbp,[rsp+90]
       mov       rbx,rcx
       mov       esi,edx
       mov       rdi,[rbx+18]
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFC0FC8FBE8]; System.Threading.Lock.EnterAndGetCurrentThreadId()
       mov       [rbp-68],rdi
       mov       [rbp-48],eax
       mov       rdi,[rbx+10]
       mov       ecx,[rdi+10]
       mov       r14d,ecx
       test      r14d,r14d
       jle       near ptr M10_L12
       mov       rdx,rdi
       lea       eax,[r14-1]
       cmp       eax,ecx
       jae       near ptr M10_L24
       mov       rcx,[rdx+8]
       cmp       eax,[rcx+8]
       jae       near ptr M10_L25
       mov       edx,eax
       mov       r15d,[rcx+rdx*4+10]
M10_L00:
       mov       rcx,[rbx+8]
       mov       edx,[rcx+38]
       sub       edx,[rcx+40]
       inc       edx
       cmp       [rdi],dil
       test      edx,edx
       jl        near ptr M10_L10
       mov       rcx,[rdi+8]
       cmp       [rcx+8],edx
       jge       short M10_L02
       mov       rcx,[rdi+8]
       cmp       dword ptr [rcx+8],0
       jne       near ptr M10_L11
       mov       eax,4
M10_L01:
       mov       ecx,7FFFFFC7
       cmp       eax,7FFFFFC7
       cmova     eax,ecx
       cmp       eax,edx
       cmovl     eax,edx
       mov       rcx,rdi
       mov       edx,eax
       call      qword ptr [7FFC0FC8FC78]; System.Collections.Generic.List`1[[System.Int32, System.Private.CoreLib]].set_Capacity(Int32)
M10_L02:
       mov       rcx,[rdi+8]
       mov       ecx,[rcx+8]
       mov       rdi,[rbx+8]
       mov       r13d,r15d
       cmp       qword ptr [rdi+8],0
       je        near ptr M10_L13
M10_L03:
       mov       r12,[rdi+10]
       mov       rax,[rdi+18]
       mov       [rbp-58],rax
       test      rax,rax
       jne       near ptr M10_L14
       mov       r8d,r13d
M10_L04:
       mov       r10d,r8d
       mov       [rbp-3C],r10d
       xor       edx,edx
       mov       rcx,[rdi+8]
       mov       r8d,r10d
       imul      r8,[rdi+30]
       shr       r8,20
       inc       r8
       mov       r11d,[rcx+8]
       mov       r9d,r11d
       imul      r8,r9
       shr       r8,20
       cmp       r8d,r11d
       jae       near ptr M10_L25
       mov       r8d,r8d
       lea       r9,[rcx+r8*4+10]
       mov       [rbp-60],r9
       mov       r11d,[r9]
       dec       r11d
       test      rax,rax
       jne       near ptr M10_L19
       mov       r8d,[r12+8]
M10_L05:
       cmp       r8d,r11d
       ja        near ptr M10_L15
M10_L06:
       mov       ecx,[rdi+40]
       test      ecx,ecx
       jle       near ptr M10_L22
       mov       eax,[rdi+3C]
       mov       r13d,eax
       cmp       eax,r8d
       jae       near ptr M10_L25
       mov       r8d,eax
       shl       r8,4
       mov       eax,[r12+r8+14]
       neg       eax
       add       eax,0FFFFFFFD
       mov       [rdi+3C],eax
       dec       ecx
       mov       [rdi+40],ecx
M10_L07:
       cmp       r13d,[r12+8]
       jae       near ptr M10_L25
       mov       r8d,r13d
       shl       r8,4
       lea       r8,[r12+r8+10]
       mov       [r8],r10d
       mov       r9,[rbp-60]
       mov       ecx,[r9]
       dec       ecx
       mov       [r8+4],ecx
       mov       [r8+8],r15d
       mov       [r8+0C],sil
       inc       r13d
       mov       [r9],r13d
       inc       dword ptr [rdi+44]
       test      r14d,r14d
       jle       near ptr M10_L27
       mov       rdi,[rbx+10]
       lea       r9d,[r14-1]
       mov       r8d,[rdi+10]
       cmp       r9d,r8d
       jae       near ptr M10_L24
       dec       r8d
       mov       [rdi+10],r8d
       cmp       r9d,r8d
       jl        near ptr M10_L26
M10_L08:
       inc       dword ptr [rdi+14]
M10_L09:
       test      sil,sil
       jne       near ptr M10_L28
       inc       dword ptr [rbx+24]
       jmp       near ptr M10_L28
M10_L10:
       mov       ecx,16
       mov       edx,0D
       call      qword ptr [7FFC0FBF6850]
       int       3
M10_L11:
       mov       rax,[rdi+8]
       mov       eax,[rax+8]
       add       eax,eax
       jmp       near ptr M10_L01
M10_L12:
       mov       r15d,[rbx+20]
       jmp       near ptr M10_L00
M10_L13:
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFC0FC8FCA8]; System.Collections.Generic.Dictionary`2[[System.Int32, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]].Initialize(Int32)
       jmp       near ptr M10_L03
M10_L14:
       mov       rcx,rax
       mov       edx,r13d
       mov       r11,7FFC0F581298
       call      qword ptr [r11]
       mov       r8d,eax
       mov       rax,[rbp-58]
       jmp       near ptr M10_L04
M10_L15:
       mov       eax,r11d
       shl       rax,4
       cmp       [r12+rax+10],r10d
       jne       short M10_L16
       mov       ecx,r11d
       shl       rcx,4
       cmp       [r12+rcx+18],r15d
       je        near ptr M10_L20
M10_L16:
       mov       r11d,r11d
       shl       r11,4
       mov       r11d,[r12+r11+14]
       mov       eax,r11d
       inc       edx
       mov       [rbp-40],edx
       cmp       r8d,edx
       mov       r11d,eax
       mov       edx,[rbp-40]
       jae       near ptr M10_L05
       jmp       near ptr M10_L21
M10_L17:
       mov       ecx,r11d
       shl       rcx,4
       cmp       [r12+rcx+10],r10d
       jne       short M10_L18
       mov       [rbp-40],edx
       mov       [rbp-44],r11d
       mov       ecx,r11d
       shl       rcx,4
       mov       edx,[r12+rcx+18]
       mov       rcx,rax
       mov       r8d,r15d
       mov       r11,7FFC0F581290
       call      qword ptr [r11]
       test      eax,eax
       mov       rax,[rbp-58]
       mov       edx,[rbp-40]
       mov       r11d,[rbp-44]
       jne       short M10_L20
M10_L18:
       mov       r11d,r11d
       shl       r11,4
       mov       r11d,[r12+r11+14]
       mov       ecx,r11d
       inc       edx
       cmp       [rbp-4C],edx
       mov       r11d,ecx
       mov       r10d,[rbp-3C]
       jb        short M10_L21
M10_L19:
       mov       r8d,[r12+8]
       mov       [rbp-4C],r8d
       cmp       r8d,r11d
       ja        short M10_L17
       mov       r8d,[rbp-4C]
       jmp       near ptr M10_L06
M10_L20:
       mov       ecx,r13d
       call      qword ptr [7FFC0FD3FE70]
       int       3
M10_L21:
       call      qword ptr [7FFC0F857A08]
       int       3
M10_L22:
       mov       r13d,[rdi+38]
       cmp       r8d,r13d
       jne       short M10_L23
       mov       rcx,rdi
       call      qword ptr [7FFC0FD3FEA0]
       mov       r8,[rdi+8]
       mov       r12d,[rbp-3C]
       mov       ecx,r12d
       imul      rcx,[rdi+30]
       shr       rcx,20
       inc       rcx
       mov       edx,[r8+8]
       imul      rcx,rdx
       shr       rcx,20
       cmp       ecx,[r8+8]
       jae       short M10_L25
       mov       ecx,ecx
       lea       r9,[r8+rcx*4+10]
       mov       r8,r9
       mov       [rbp-60],r8
       mov       r10d,r12d
M10_L23:
       lea       r8d,[r13+1]
       mov       [rdi+38],r8d
       mov       r12,[rdi+10]
       jmp       near ptr M10_L07
M10_L24:
       call      qword ptr [7FFC0FD35518]
       int       3
M10_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M10_L26:
       sub       r8d,r9d
       mov       [rsp+20],r8d
       mov       r8,[rdi+8]
       mov       rcx,[rdi+8]
       lea       edx,[r9+1]
       call      qword ptr [7FFC0FB7D7B8]; System.Array.Copy(System.Array, Int32, System.Array, Int32, Int32)
       jmp       near ptr M10_L08
M10_L27:
       lea       ecx,[r15+1]
       mov       [rbx+20],ecx
       jmp       near ptr M10_L09
M10_L28:
       mov       rcx,[rbp-68]
       mov       edx,[rbp-48]
       call      qword ptr [7FFC0FC8FD20]; System.Threading.Lock.Exit(ThreadId)
       mov       eax,r15d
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
       sub       rsp,28
       cmp       qword ptr [rbp-68],0
       je        short M10_L29
       mov       rcx,[rbp-68]
       mov       edx,[rbp-48]
       call      qword ptr [7FFC0FC8FD20]; System.Threading.Lock.Exit(ThreadId)
M10_L29:
       nop
       add       rsp,28
       ret
; Total bytes of code 1008
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Item(Int32)
       sub       rsp,28
       cmp       edx,[rcx+10]
       jae       short M11_L00
       mov       rax,[rcx+8]
       cmp       edx,[rax+8]
       jae       short M11_L01
       mov       ecx,edx
       mov       rax,[rax+rcx*8+10]
       add       rsp,28
       ret
M11_L00:
       call      qword ptr [7FFC0FD35518]
       int       3
M11_L01:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 43
```
```assembly
; DotNetTips.Spargine.IO.FileHelper.ProcessFileDeletion(System.String, DotNetTips.Spargine.Core.SimpleResult`1<System.Collections.ObjectModel.ReadOnlyCollection`1<System.String>>, System.Collections.Generic.List`1<System.String>, Boolean)
; 		if (TryDeleteFile(fileName, out var exception))
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			filesDeleted.Add(fileName);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
; 		if (exception is null)
; 		^^^^^^^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
; 		result.AddException(exception);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return stopOnFirstError;
; 		^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rsi,rcx
       mov       rdi,rdx
       mov       rbx,r8
       mov       ebp,r9d
       lea       rdx,[rsp+20]
       mov       rcx,rsi
       call      qword ptr [7FFC0FC8FE88]; DotNetTips.Spargine.IO.FileHelper.TryDeleteFile(System.String, System.Exception ByRef)
       test      eax,eax
       je        short M12_L02
       inc       dword ptr [rbx+14]
       mov       rcx,[rbx+8]
       mov       edx,[rbx+10]
       mov       eax,[rcx+8]
       cmp       eax,edx
       jbe       short M12_L01
       lea       eax,[rdx+1]
       mov       [rbx+10],eax
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M12_L00:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M12_L01:
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC0F7AE3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
       jmp       short M12_L00
M12_L02:
       cmp       qword ptr [rsp+20],0
       je        short M12_L00
       mov       rcx,rdi
       mov       rdx,[rsp+20]
       cmp       [rcx],ecx
       call      qword ptr [7FFC0FC8FEA0]
       movzx     eax,bpl
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 143
```
```assembly
; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IList`1<System.__Canon>)
       sub       rsp,28
       test      rdx,rdx
       je        short M13_L00
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
M13_L00:
       mov       ecx,14
       call      qword ptr [7FFC0F85C228]
       int       3
; Total bytes of code 36
```
```assembly
; DotNetTips.Spargine.Core.SimpleResult`1[[System.__Canon, System.Private.CoreLib]].SetValue(System.__Canon)
; 		this._value = value.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		this._valueSet = true;
; 		^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       cmp       [rbx],ebx
       test      rdx,rdx
       je        short M14_L00
       lea       rcx,[rbx+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbx+28],1
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M14_L00:
       call      qword ptr [7FFC0FBFF1F8]
       mov       ecx,1269
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rsi,rax
       mov       ecx,1AD3
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFC0F637858]; System.String.Concat(System.String, System.String)
       mov       rsi,rax
       mov       ecx,10EB
       mov       rdx,7FFC0F904F20
       call      qword ptr [7FFC0F857798]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFC0F637858]; System.String.Concat(System.String, System.String)
       mov       rsi,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC0FD3F780]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rdi
       call      qword ptr [7FFC0FD3D0B0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 193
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
       je        near ptr M16_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M16_L00
       test      rbx,rbx
       je        near ptr M16_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M16_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M16_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFC6F2D4D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC0F635818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC0F635818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L00:
       test      rbx,rbx
       je        short M16_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M16_L02
M16_L01:
       mov       rax,2AA7A270008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L04:
       call      qword ptr [7FFC0FD37F18]
       int       3
; Total bytes of code 235
```

