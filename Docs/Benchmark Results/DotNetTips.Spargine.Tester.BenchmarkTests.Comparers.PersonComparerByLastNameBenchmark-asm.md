## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,1E12E000B18
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L18
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89DADE68
       call      qword ptr [7FFC89A0D440]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L19
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r13,[r14+10]
       mov       r12d,[r14+8]
       mov       rax,[r15+30]
       mov       [rsp+48],rax
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+64],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,[rsp+48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       mov       ecx,[rsp+64]
       mov       [rax+28],cl
       xor       ecx,ecx
       mov       [rax+18],rcx
       mov       r8,rax
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r15,r8
       mov       r9d,edi
       mov       [rsp+60],r9d
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L24
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,1E12E000B28
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r9d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+5C],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+5C]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+5C],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+5C]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+5C]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,[rsp+60]
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       mov       ebp,[rsp+60]
       cmp       ebp,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89DFD0A0]
       vbroadcastss ymm1,dword ptr [7FFC89DFD0C0]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[rbp-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+38]
       xor       r15d,r15d
       test      r12d,r12d
       jle       short M00_L14
       cmp       edi,r12d
       jl        short M00_L15
       xor       r15d,r15d
M00_L13:
       lea       rcx,[r13+r15*2]
       mov       eax,[rbp+r15+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r15,4
       dec       r12d
       jne       short M00_L13
M00_L14:
       mov       [rsp+50],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L15:
       mov       ecx,r15d
       lea       rcx,[r13+rcx*8]
       cmp       r15d,edi
       jae       near ptr M00_L26
       mov       edx,r15d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r15d
       cmp       r15d,r12d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,1E12E000B10
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E12E000B18
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898BC6F0]
       int       3
M00_L18:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1E12E000C10
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L19:
       mov       r14,rsi
       jmp       near ptr M00_L14
M00_L20:
       mov       rcx,[r15+20]
       mov       rdx,rax
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       r8,r15
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L22:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,[rsp+60]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r9d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1143
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L35
       mov       rcx,rax
       call      qword ptr [7FFC89A88208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L19
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F19730
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8980F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F195C8
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F19710
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F1A5E0
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F1A6A0
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F1A6A8
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8980F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L36
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L39
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L38
       cmp       r8,4000
       jbe       short M01_L17
       mov       rcx,rax
       call      qword ptr [7FFC89E8D218]
       jmp       short M01_L18
M01_L17:
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L37
M01_L18:
       mov       rax,rbx
M01_L19:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L43
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L44
M01_L20:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L48
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,1E12E000B28
       cmp       rax,[rdx]
       je        near ptr M01_L46
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L23
M01_L21:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L25
       mov       rax,[rsp+38]
       jmp       short M01_L21
M01_L22:
       mov       rax,[rsp+38]
M01_L23:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L45
       mov       r8,rdx
M01_L24:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L22
M01_L25:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L26:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L47
M01_L27:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L29
       vmovups   ymm0,[7FFC89DF9F80]
       vbroadcastss ymm1,dword ptr [7FFC89DF9FA0]
       lea       rcx,[rdx-20]
M01_L28:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L28
       vmovd     ecx,xmm0
M01_L29:
       cmp       r9,rdx
       jb        near ptr M01_L49
M01_L30:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L32
       cmp       esi,r13d
       jl        short M01_L34
       xor       ebp,ebp
M01_L31:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L31
M01_L32:
       mov       rax,r14
M01_L33:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L34:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L34
       jmp       short M01_L32
M01_L35:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L36:
       mov       rcx,rsi
       mov       r11,7FFC895E0D00
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L37:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L39:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C5FF90]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0D08
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L41:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1E12E000C08
       mov       rbx,[rdx]
       jmp       near ptr M01_L18
M01_L42:
       mov       rdx,rbx
       mov       rcx,7FFC89F55298
       call      qword ptr [7FFC89F34B10]
       jmp       near ptr M01_L19
M01_L43:
       jmp       near ptr M01_L33
M01_L44:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L20
M01_L45:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L24
M01_L46:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L26
M01_L47:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L48:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L49:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L49
       jmp       near ptr M01_L30
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F1A680
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89EDAA28
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F196D8
       call      qword ptr [7FFC898BC3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89F34B10]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1900
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89E8C798]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8969D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89E8D1A0]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC89695C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,20238400B38
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rax,20222400068
       mov       r15,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r15
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89DF0C20
       call      qword ptr [7FFC89A1CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L18
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r15,rax
       lea       r13,[r15+10]
       mov       r12d,[r15+8]
       mov       rax,[r14+30]
       mov       rcx,20222400A08
       cmp       rax,[rcx]
       mov       [rsp+48],rax
       je        near ptr M00_L19
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+64],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,[rsp+48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       mov       ecx,[rsp+64]
       mov       [rax+28],cl
       xor       ecx,ecx
       mov       [rax+18],rcx
       mov       r8,rax
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r14,r8
       mov       r9d,edi
       mov       [rsp+60],r9d
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [r14],rdx
       jne       near ptr M00_L24
       mov       rax,[r14+8]
       mov       [rsp+28],rax
       mov       rdx,20238400B40
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r9d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+20],rax
       xor       r10d,r10d
       mov       r9,[rsp+28]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+5C],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+5C]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+20]
       jmp       short M00_L03
       nop
M00_L04:
       mov       rax,[rsp+20]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+5C],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+5C]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+5C]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+28]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+20]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,[rsp+60]
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       mov       ebp,[rsp+60]
       cmp       ebp,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E44B00]
       vbroadcastss ymm1,dword ptr [7FFC89E44B20]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[rbp-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r14]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+30]
       xor       r14d,r14d
       test      r12d,r12d
       jle       short M00_L14
       cmp       edi,r12d
       jl        short M00_L15
       xor       r14d,r14d
M00_L13:
       lea       rcx,[r13+r14*2]
       mov       eax,[rbp+r14+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r14,4
       dec       r12d
       jne       short M00_L13
M00_L14:
       mov       [rsp+50],r15
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L15:
       mov       ecx,r14d
       lea       rcx,[r13+rcx*8]
       cmp       r14d,edi
       jae       near ptr M00_L26
       mov       edx,r14d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r14d
       cmp       r14d,r12d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,20238400B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,20238400B38
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L18:
       mov       r15,rsi
       jmp       near ptr M00_L14
M00_L19:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,[rsp+38]
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rax,[rsp+38]
       mov       [rsp+48],rax
       jmp       near ptr M00_L01
M00_L20:
       mov       rcx,[r14+20]
       mov       rdx,rax
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       r8,r14
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+20]
       jmp       near ptr M00_L06
M00_L22:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r14+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,[rsp+60]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r9d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1219
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L52
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L35
       mov       rcx,rax
       call      qword ptr [7FFC89A98208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F39490
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L58
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L53
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F39328
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F39470
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F399A8
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F39A68
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F39A70
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L43
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L36
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L42
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L41
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L40
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L40
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L40
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L39
       cmp       r8,4000
       ja        near ptr M01_L38
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L37
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L44
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,20222400A08
       cmp       r12,[rcx]
       je        near ptr M01_L45
M01_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L46
M01_L20:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,20238400B40
       cmp       rax,[rdx]
       je        near ptr M01_L48
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L23
M01_L21:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L25
       mov       rax,[rsp+38]
       jmp       short M01_L21
M01_L22:
       mov       rax,[rsp+38]
M01_L23:
       cmp       r10d,esi
       jae       near ptr M01_L61
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L47
       mov       r8,[rdx+30]
M01_L24:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L22
M01_L25:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L26:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L49
M01_L27:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L29
       vmovups   ymm0,[7FFC89E414E0]
       vbroadcastss ymm1,dword ptr [7FFC89E41500]
       lea       rcx,[rdx-20]
M01_L28:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L28
       vmovd     ecx,xmm0
M01_L29:
       cmp       r9,rdx
       jb        near ptr M01_L51
M01_L30:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L32
       cmp       esi,r13d
       jl        short M01_L34
       xor       ebp,ebp
M01_L31:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L31
M01_L32:
       mov       rax,r14
M01_L33:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L34:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L61
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L34
       jmp       short M01_L32
M01_L35:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L36:
       mov       rcx,rsi
       mov       r11,7FFC89600DB8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L37:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F180]
       jmp       near ptr M01_L17
M01_L39:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L40:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600DC0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L42:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,20238400BE0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L43:
       mov       rdx,rbx
       mov       rcx,7FFC89F7E9F0
       call      qword ptr [7FFC89EAFA80]
       jmp       near ptr M01_L18
M01_L44:
       jmp       near ptr M01_L33
M01_L45:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L19
M01_L46:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L20
M01_L47:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L24
M01_L48:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rdi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L26
M01_L49:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L50:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L51:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L51
       jmp       near ptr M01_L30
M01_L52:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L53:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L54
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rcx,rsi
       mov       rdx,7FFC89F39A48
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L55:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L56
       jmp       short M01_L57
M01_L56:
       mov       rdx,7FFC89F39A88
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L57:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L58:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L59
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L59
       jmp       short M01_L60
M01_L59:
       mov       rcx,rbx
       mov       rdx,7FFC89F39438
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L60:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89EAFA80]
M01_L61:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1999
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EACDB0]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89EAE070]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       push      rbx
       sub       rsp,20
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],2
       jle       short M05_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M05_L03
M05_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M05_L02
M05_L01:
       mov       rcx,7FFC89F197D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M05_L02:
       mov       rcx,20222400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M05_L05
       mov       rcx,202224000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M05_L04
       mov       rcx,7FFC89F197D8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M05_L01
M05_L03:
       mov       ecx,2
       call      qword ptr [7FFC89EADC68]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M05_L00
M05_L04:
       mov       rcx,7FFC89F197D4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89F197D0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M05_L05:
       mov       rcx,7FFC89F197DC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L01
; Total bytes of code 204
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M06_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,20222400038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M07_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M07_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M07_L03
M07_L01:
       test      r9d,r9d
       je        short M07_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M07_L00
M07_L02:
       mov       rcx,7FFC89F1AD7C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896B6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89F1AD70
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89F1AD78
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89F1AD74
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,16D40800B30
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L18
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E12360
       call      qword ptr [7FFC89A1CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L19
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r13,[r14+10]
       mov       r12d,[r14+8]
       mov       rax,[r15+30]
       mov       [rsp+48],rax
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+64],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,[rsp+48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       mov       ecx,[rsp+64]
       mov       [rax+28],cl
       xor       ecx,ecx
       mov       [rax+18],rcx
       mov       r8,rax
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r15,r8
       mov       r9d,edi
       mov       [rsp+60],r9d
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L24
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,16D40800B40
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r9d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+5C],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+5C]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+5C],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+5C]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+5C]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,[rsp+60]
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       mov       ebp,[rsp+60]
       cmp       ebp,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E656A0]
       vbroadcastss ymm1,dword ptr [7FFC89E656C0]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[rbp-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+38]
       xor       r15d,r15d
       test      r12d,r12d
       jle       short M00_L14
       cmp       edi,r12d
       jl        short M00_L15
       xor       r15d,r15d
M00_L13:
       lea       rcx,[r13+r15*2]
       mov       eax,[rbp+r15+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r15,4
       dec       r12d
       jne       short M00_L13
M00_L14:
       mov       [rsp+50],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L15:
       mov       ecx,r15d
       lea       rcx,[r13+rcx*8]
       cmp       r15d,edi
       jae       near ptr M00_L26
       mov       edx,r15d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r15d
       cmp       r15d,r12d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,16D40800B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16D40800B30
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L18:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,16D40800BF8
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L19:
       mov       r14,rsi
       jmp       near ptr M00_L14
M00_L20:
       mov       rcx,[r15+20]
       mov       rdx,rax
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       r8,r15
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L22:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,[rsp+60]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r9d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1143
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L34
       mov       rcx,rax
       call      qword ptr [7FFC89A98208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F59C68
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F59B00
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F59C48
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F5A310
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F5A3D0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F5A3D8
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L39
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L38
       cmp       r8,4000
       ja        near ptr M01_L37
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L36
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L43
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L44
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L48
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,16D40800B40
       cmp       rax,[rdx]
       je        near ptr M01_L46
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L45
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L47
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E62580]
       vbroadcastss ymm1,dword ptr [7FFC89E625A0]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L49
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        short M01_L33
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L33
       jmp       short M01_L31
M01_L34:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC89600C20
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F180]
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L39:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17528]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600C28
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,16D40800BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L42:
       mov       rdx,rbx
       mov       rcx,7FFC89F86340
       call      qword ptr [7FFC89EBFFD8]
       jmp       near ptr M01_L18
M01_L43:
       jmp       near ptr M01_L32
M01_L44:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L45:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L46:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L47:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L48:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L49:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L49
       jmp       near ptr M01_L29
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F5A3B0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89F5A3F0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F59C10
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89EBFFD8]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1914
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EBCE28]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89EBE6B8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC896B5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,270E2000B30
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rax,270CC000068
       mov       r15,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r15
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89DE0860
       call      qword ptr [7FFC89A0CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L18
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r15,rax
       lea       r13,[r15+10]
       mov       r12d,[r15+8]
       mov       rax,[r14+30]
       mov       rcx,270CC000A08
       cmp       rax,[rcx]
       mov       [rsp+48],rax
       je        near ptr M00_L19
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+64],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,[rsp+48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       mov       ecx,[rsp+64]
       mov       [rax+28],cl
       xor       ecx,ecx
       mov       [rax+18],rcx
       mov       r8,rax
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r14,r8
       mov       r9d,edi
       mov       [rsp+60],r9d
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [r14],rdx
       jne       near ptr M00_L24
       mov       rax,[r14+8]
       mov       [rsp+28],rax
       mov       rdx,270E2000B38
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r9d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+20],rax
       xor       r10d,r10d
       mov       r9,[rsp+28]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+5C],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+5C]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+20]
       jmp       short M00_L03
       nop
M00_L04:
       mov       rax,[rsp+20]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+5C],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+5C]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+5C]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+28]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+20]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,[rsp+60]
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       mov       ebp,[rsp+60]
       cmp       ebp,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E35560]
       vbroadcastss ymm1,dword ptr [7FFC89E35580]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[rbp-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r14]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+30]
       xor       r14d,r14d
       test      r12d,r12d
       jle       short M00_L14
       cmp       edi,r12d
       jl        short M00_L15
       xor       r14d,r14d
M00_L13:
       lea       rcx,[r13+r14*2]
       mov       eax,[rbp+r14+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r14,4
       dec       r12d
       jne       short M00_L13
M00_L14:
       mov       [rsp+50],r15
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L15:
       mov       ecx,r14d
       lea       rcx,[r13+rcx*8]
       cmp       r14d,edi
       jae       near ptr M00_L26
       mov       edx,r14d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r14d
       cmp       r14d,r12d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,270E2000B20
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,270E2000B30
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L18:
       mov       r15,rsi
       jmp       near ptr M00_L14
M00_L19:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,[rsp+38]
       xor       r8d,r8d
       call      qword ptr [7FFC89A0E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rax,[rsp+38]
       mov       [rsp+48],rax
       jmp       near ptr M00_L01
M00_L20:
       mov       rcx,[r14+20]
       mov       rdx,rax
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       r8,r14
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+20]
       jmp       near ptr M00_L06
M00_L22:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r14+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,[rsp+60]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r9d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1219
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L52
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L36
       mov       rcx,rax
       call      qword ptr [7FFC89A88208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L19
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F3B0F0
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L58
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L53
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F3AF88
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F3B0D0
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F3BB98
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F3BC58
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F3BC60
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L43
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L37
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L42
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L41
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L40
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L40
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L40
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L39
       cmp       r8,4000
       jbe       short M01_L17
       mov       rcx,rax
       call      qword ptr [7FFC89E9CC78]
       jmp       short M01_L18
M01_L17:
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L38
M01_L18:
       mov       rax,rbx
M01_L19:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L44
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,270CC000A08
       cmp       r12,[rcx]
       je        near ptr M01_L45
M01_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L46
M01_L21:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,270E2000B38
       cmp       rax,[rdx]
       je        near ptr M01_L48
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L24
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L24
M01_L22:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L26
       mov       rax,[rsp+38]
       jmp       short M01_L22
M01_L23:
       mov       rax,[rsp+38]
M01_L24:
       cmp       r10d,esi
       jae       near ptr M01_L61
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L47
       mov       r8,[rdx+30]
M01_L25:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L23
M01_L26:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L27:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L49
M01_L28:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L30
       vmovups   ymm0,[7FFC89E32040]
       vbroadcastss ymm1,dword ptr [7FFC89E32060]
       lea       rcx,[rdx-20]
M01_L29:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L29
       vmovd     ecx,xmm0
M01_L30:
       cmp       r9,rdx
       jb        near ptr M01_L51
M01_L31:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L33
       cmp       esi,r13d
       jl        short M01_L35
       xor       ebp,ebp
       nop       dword ptr [rax+rax]
M01_L32:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L32
M01_L33:
       mov       rax,r14
M01_L34:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L35:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L61
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L35
       jmp       short M01_L33
M01_L36:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L37:
       mov       rcx,rsi
       mov       r11,7FFC895F0DB0
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L40:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6EE0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L41:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0DB8
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L42:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,270E2000BD8
       mov       rbx,[rdx]
       jmp       near ptr M01_L18
M01_L43:
       mov       rdx,rbx
       mov       rcx,7FFC89F59490
       call      qword ptr [7FFC89E9FDE0]
       jmp       near ptr M01_L19
M01_L44:
       jmp       near ptr M01_L34
M01_L45:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A0E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L20
M01_L46:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L21
M01_L47:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L25
M01_L48:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rdi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L27
M01_L49:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L28
M01_L50:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L28
M01_L51:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L51
       jmp       near ptr M01_L31
M01_L52:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L53:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L54
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rcx,rsi
       mov       rdx,7FFC89F3BC38
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L55:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L56
       jmp       short M01_L57
M01_L56:
       mov       rdx,7FFC89F3BC78
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L57:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L58:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L59
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L59
       jmp       short M01_L60
M01_L59:
       mov       rcx,rbx
       mov       rdx,7FFC89F3B098
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L60:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89E9FDE0]
M01_L61:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1997
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89E9CD38]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89E9E4C0]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       push      rbx
       sub       rsp,20
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],2
       jle       short M05_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M05_L03
M05_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M05_L02
M05_L01:
       mov       rcx,7FFC89F11788
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M05_L02:
       mov       rcx,270CC000110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M05_L05
       mov       rcx,270CC0000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M05_L04
       mov       rcx,7FFC89F11790
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M05_L01
M05_L03:
       mov       ecx,2
       call      qword ptr [7FFC89E9E0A0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M05_L00
M05_L04:
       mov       rcx,7FFC89F1178C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89F11788
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M05_L05:
       mov       rcx,7FFC89F11794
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L01
; Total bytes of code 204
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M06_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,270CC000038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M07_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M07_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M07_L03
M07_L01:
       test      r9d,r9d
       je        short M07_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M07_L00
M07_L02:
       mov       rcx,7FFC89F12CFC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896A6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89F12CF0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89F12CF8
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89F12CF4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,23361800B30
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L18
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E02C10
       call      qword ptr [7FFC89A0CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L19
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r15+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r15,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L24
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,23361800B40
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E55760]
       vbroadcastss ymm1,dword ptr [7FFC89E55780]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r15,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        short M00_L15
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r14+r12*2]
       mov       eax,[r15+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       mov       ecx,r12d
       lea       rcx,[r14+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       mov       eax,[r15+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,23361800B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,23361800B30
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L18:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,23361800BF8
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L19:
       mov       rbp,rsi
       jmp       near ptr M00_L14
M00_L20:
       mov       rcx,[r15+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       rax,r15
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L22:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1128
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L34
       mov       rcx,rax
       call      qword ptr [7FFC89A88208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A090
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F49F28
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A070
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A560
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A620
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A628
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L39
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L38
       cmp       r8,4000
       ja        near ptr M01_L37
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L36
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L43
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L44
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L48
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,23361800B40
       cmp       rax,[rdx]
       je        near ptr M01_L46
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L45
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L47
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E52740]
       vbroadcastss ymm1,dword ptr [7FFC89E52760]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L49
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        short M01_L33
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L33
       jmp       short M01_L31
M01_L34:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC895F0C28
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C6F180]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L39:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07540]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0C30
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,23361800BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L42:
       mov       rdx,rbx
       mov       rcx,7FFC89F67580
       call      qword ptr [7FFC89EBFFC0]
       jmp       near ptr M01_L18
M01_L43:
       jmp       near ptr M01_L32
M01_L44:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L45:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L46:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L47:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L48:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L49:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L49
       jmp       near ptr M01_L29
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A600
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89F4A640
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A038
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89EBFFC0]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1914
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EBCE10]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89EBE6B8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC896A5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,1C082C00B38
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rax,1C06CC00068
       mov       r15,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r15
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E057B0
       call      qword ptr [7FFC89A1CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L18
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r15,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r14+30]
       mov       rcx,1C06CC00A08
       cmp       r12,[rcx]
       je        near ptr M00_L19
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r14,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [r14],rdx
       jne       near ptr M00_L24
       mov       rax,[r14+8]
       mov       [rsp+30],rax
       mov       rdx,1C082C00B40
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E53E80]
       vbroadcastss ymm1,dword ptr [7FFC89E53EA0]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r14]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r14,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        short M00_L15
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r15+r12*2]
       mov       eax,[r14+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       mov       eax,[r14+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,1C082C00B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1C082C00B38
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L18:
       mov       rbp,rsi
       jmp       near ptr M00_L14
M00_L19:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L20:
       mov       rcx,[r14+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       rax,r14
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L22:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r14+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1203
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L52
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L35
       mov       rcx,rax
       call      qword ptr [7FFC89A98208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F59338
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L58
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L53
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F591D0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F59318
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F59908
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F599C8
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F599D0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L43
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L36
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L42
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L41
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L40
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L40
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L40
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L39
       cmp       r8,4000
       ja        near ptr M01_L38
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L37
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L44
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,1C06CC00A08
       cmp       r12,[rcx]
       je        near ptr M01_L45
M01_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L46
M01_L20:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,1C082C00B40
       cmp       rax,[rdx]
       je        near ptr M01_L48
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L23
M01_L21:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L25
       mov       rax,[rsp+38]
       jmp       short M01_L21
M01_L22:
       mov       rax,[rsp+38]
M01_L23:
       cmp       r10d,esi
       jae       near ptr M01_L61
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L47
       mov       r8,[rdx+30]
M01_L24:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L22
M01_L25:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L26:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L49
M01_L27:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L29
       vmovups   ymm0,[7FFC89E50A20]
       vbroadcastss ymm1,dword ptr [7FFC89E50A40]
       lea       rcx,[rdx-20]
M01_L28:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L28
       vmovd     ecx,xmm0
M01_L29:
       cmp       r9,rdx
       jb        near ptr M01_L51
M01_L30:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L32
       cmp       esi,r13d
       jl        short M01_L34
       xor       ebp,ebp
M01_L31:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L31
M01_L32:
       mov       rax,r14
M01_L33:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L34:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L61
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L34
       jmp       short M01_L32
M01_L35:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L36:
       mov       rcx,rsi
       mov       r11,7FFC89600C20
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L37:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC89DCD0B0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L39:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L40:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07138]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600C28
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L42:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1C082C00BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L43:
       mov       rdx,rbx
       mov       rcx,7FFC89F86980
       call      qword ptr [7FFC89EBFF60]
       jmp       near ptr M01_L18
M01_L44:
       jmp       near ptr M01_L33
M01_L45:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L19
M01_L46:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L20
M01_L47:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L24
M01_L48:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rdi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L26
M01_L49:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L50:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L51:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L51
       jmp       near ptr M01_L30
M01_L52:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L53:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L54
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rcx,rsi
       mov       rdx,7FFC89F599A8
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L55:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L56
       jmp       short M01_L57
M01_L56:
       mov       rdx,7FFC89F599E8
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L57:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L58:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L59
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L59
       jmp       short M01_L60
M01_L59:
       mov       rcx,rbx
       mov       rdx,7FFC89F592E0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L60:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89EBFF60]
M01_L61:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1999
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EBCE10]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89EBE640]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       push      rbx
       sub       rsp,20
       mov       rcx,gs:[58]
       mov       rcx,[rcx+38]
       cmp       dword ptr [rcx+238],2
       jle       short M05_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M05_L03
M05_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M05_L02
M05_L01:
       mov       rcx,7FFC89F32488
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M05_L02:
       mov       rcx,1C06CC00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M05_L05
       mov       rcx,1C06CC000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M05_L04
       mov       rcx,7FFC89F32490
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M05_L01
M05_L03:
       mov       ecx,2
       call      qword ptr [7FFC89EBE238]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M05_L00
M05_L04:
       mov       rcx,7FFC89F3248C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89F32488
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M05_L05:
       mov       rcx,7FFC89F32494
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L01
; Total bytes of code 204
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M06_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,1C06CC00038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M07_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M07_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M07_L03
M07_L01:
       test      r9d,r9d
       je        short M07_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M07_L00
M07_L02:
       mov       rcx,7FFC89F339C4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896B6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89F339B8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89F339C0
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89F339BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,1A6A3C02B28
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L17
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L18
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L19
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89DF2360
       call      qword ptr [7FFC899FCBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L20
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r13,[r14+10]
       mov       r12d,[r14+8]
       mov       rax,[r15+30]
       mov       [rsp+48],rax
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+64],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,[rsp+48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       mov       ecx,[rsp+64]
       mov       [rax+28],cl
       xor       ecx,ecx
       mov       [rax+18],rcx
       mov       r8,rax
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L21
M00_L02:
       mov       r15,r8
       mov       r9d,edi
       mov       [rsp+60],r9d
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L25
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,1A6A3C02B38
       cmp       rax,[rdx]
       je        near ptr M00_L23
       mov       edx,r9d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+5C],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+5C]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+5C],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L22
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+5C]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+5C]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L24
M00_L09:
       mov       edx,[rsp+60]
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       mov       ebp,[rsp+60]
       cmp       ebp,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E45C20]
       vbroadcastss ymm1,dword ptr [7FFC89E45C40]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L15
M00_L12:
       lea       r9d,[rbp-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+38]
       xor       r15d,r15d
       test      r12d,r12d
       jle       short M00_L14
       cmp       edi,r12d
       jl        short M00_L16
       nop       dword ptr [rax]
       xor       r15d,r15d
       nop       dword ptr [rax]
M00_L13:
       lea       rcx,[r13+r15*2]
       mov       eax,[rbp+r15+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r15,4
       dec       r12d
       jne       short M00_L13
M00_L14:
       mov       [rsp+50],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L15:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L15
       jmp       near ptr M00_L12
M00_L16:
       mov       ecx,r15d
       lea       rcx,[r13+rcx*8]
       cmp       r15d,edi
       jae       near ptr M00_L26
       mov       edx,r15d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r15d
       cmp       r15d,r12d
       jl        short M00_L16
       jmp       near ptr M00_L14
M00_L17:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,1A6A3C02B20
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1A6A3C02B28
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L18:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L19:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1A6A3C02BF0
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L20:
       mov       r14,rsi
       jmp       near ptr M00_L14
M00_L21:
       mov       rcx,[r15+20]
       mov       rdx,rax
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       r8,r15
       jmp       near ptr M00_L02
M00_L22:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L23:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L24:
       mov       rdx,rsi
       mov       r8d,[rsp+60]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r9d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1153
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L34
       mov       rcx,rax
       call      qword ptr [7FFC89A78208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F3A230
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8980F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F3A0C8
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F3A210
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F3A7B8
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F3A878
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F3A880
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8980F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L39
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L38
       cmp       r8,4000
       ja        near ptr M01_L37
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L36
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L43
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L44
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L48
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,1A6A3C02B38
       cmp       rax,[rdx]
       je        near ptr M01_L46
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L45
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L47
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E42BA0]
       vbroadcastss ymm1,dword ptr [7FFC89E42BC0]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L49
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        short M01_L33
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L33
       jmp       short M01_L31
M01_L34:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC895E0C28
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C5F180]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L39:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7510]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0C30
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1A6A3C02BE8
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L42:
       mov       rdx,rbx
       mov       rcx,7FFC89F66868
       call      qword ptr [7FFC89F54018]
       jmp       near ptr M01_L18
M01_L43:
       jmp       near ptr M01_L32
M01_L44:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L45:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L46:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L47:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L48:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L49:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L49
       jmp       near ptr M01_L29
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F3A858
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89F3A898
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F3A1D8
       call      qword ptr [7FFC898B7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89F54018]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1914
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89E9CE10]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8969D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89E9E6B8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC89695C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,1F8CDC00B38
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L16
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rax,1F8B7C00068
       mov       r15,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r15
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E219C8
       call      qword ptr [7FFC89A2CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L18
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r15,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r14+30]
       mov       rcx,1F8B7C00A08
       cmp       r12,[rcx]
       je        near ptr M00_L19
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L20
M00_L02:
       mov       r14,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [r14],rdx
       jne       near ptr M00_L24
       mov       rax,[r14+8]
       mov       [rsp+30],rax
       mov       rdx,1F8CDC00B40
       cmp       rax,[rdx]
       je        near ptr M00_L22
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L21
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L23
M00_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E73FE0]
       vbroadcastss ymm1,dword ptr [7FFC89E74000]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L25
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r14]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r14,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        short M00_L15
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r15+r12*2]
       mov       eax,[r14+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       mov       eax,[r14+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,1F8CDC00B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1F8CDC00B38
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898E7E58]
       int       3
M00_L18:
       mov       rbp,rsi
       jmp       near ptr M00_L14
M00_L19:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898E5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A2E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L20:
       mov       rcx,[r14+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       rax,r14
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L22:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896C58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r14+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L23:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L24:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L25:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L25
       jmp       near ptr M00_L12
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1203
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L52
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L35
       mov       rcx,rax
       call      qword ptr [7FFC89AA8208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F69FF8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L58
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L53
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F69E90
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F69FD8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F6A5C8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F6A688
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F6A690
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L43
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L36
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L42
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L41
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L40
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L40
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L40
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L39
       cmp       r8,4000
       ja        near ptr M01_L38
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L37
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L44
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,1F8B7C00A08
       cmp       r12,[rcx]
       je        near ptr M01_L45
M01_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L46
M01_L20:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,1F8CDC00B40
       cmp       rax,[rdx]
       je        near ptr M01_L48
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L23
M01_L21:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L25
       mov       rax,[rsp+38]
       jmp       short M01_L21
M01_L22:
       mov       rax,[rsp+38]
M01_L23:
       cmp       r10d,esi
       jae       near ptr M01_L61
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L47
       mov       r8,[rdx+30]
M01_L24:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L22
M01_L25:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L26:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L49
M01_L27:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L29
       vmovups   ymm0,[7FFC89E70BC0]
       vbroadcastss ymm1,dword ptr [7FFC89E70BE0]
       lea       rcx,[rdx-20]
M01_L28:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L28
       vmovd     ecx,xmm0
M01_L29:
       cmp       r9,rdx
       jb        near ptr M01_L51
M01_L30:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L32
       cmp       esi,r13d
       jl        short M01_L34
       xor       ebp,ebp
M01_L31:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L31
M01_L32:
       mov       rax,r14
M01_L33:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L34:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L61
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L61
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L34
       jmp       short M01_L32
M01_L35:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L36:
       mov       rcx,rsi
       mov       r11,7FFC89610C20
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L37:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC89C8F168]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L39:
       mov       rcx,rax
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L40:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D274C8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89610C28
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L42:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1F8CDC00BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L43:
       mov       rdx,rbx
       mov       rcx,7FFC89F96250
       call      qword ptr [7FFC89ECFF18]
       jmp       near ptr M01_L18
M01_L44:
       jmp       near ptr M01_L33
M01_L45:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898E5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A2E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L19
M01_L46:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L20
M01_L47:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L24
M01_L48:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896C58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rdi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L26
M01_L49:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L50:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L51:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L51
       jmp       near ptr M01_L30
M01_L52:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L53:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L54
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rcx,rsi
       mov       rdx,7FFC89F6A668
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L55:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L56
       jmp       short M01_L57
M01_L56:
       mov       rdx,7FFC89F6A6A8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L57:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L58:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L59
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L59
       jmp       short M01_L60
M01_L59:
       mov       rcx,rbx
       mov       rdx,7FFC89F69FA0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L60:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89ECFF18]
M01_L61:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1999
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89ECCDC8]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896CD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89ECE5E0]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       push      rbx
       sub       rsp,20
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       short M05_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M05_L03
M05_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M05_L02
M05_L01:
       mov       rcx,7FFC89F415F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M05_L02:
       mov       rcx,1F8B7C00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M05_L05
       mov       rcx,1F8B7C000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M05_L04
       mov       rcx,7FFC89F415F8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M05_L01
M05_L03:
       mov       ecx,2
       call      qword ptr [7FFC89ECE1D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M05_L00
M05_L04:
       mov       rcx,7FFC89F415F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89F415F0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898E5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M05_L05:
       mov       rcx,7FFC89F415FC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M05_L01
; Total bytes of code 204
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M06_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M06_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,1F8B7C00038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M07_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M07_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M07_L03
M07_L01:
       test      r9d,r9d
       je        short M07_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M07_L00
M07_L02:
       mov       rcx,7FFC89F42B2C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896C6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89F42B20
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89F42B28
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89F42B24
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,17C71400B30
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L19
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L20
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L21
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E02360
       call      qword ptr [7FFC89A0CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L22
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r15+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L23
M00_L02:
       mov       r15,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L25
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,17C71400B40
       cmp       rax,[rdx]
       je        near ptr M00_L15
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L24
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L16
M00_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E552C0]
       vbroadcastss ymm1,dword ptr [7FFC89E552E0]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L17
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r15,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        near ptr M00_L18
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r14+r12*2]
       mov       eax,[r15+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L16:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L17:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L17
       jmp       near ptr M00_L12
M00_L18:
       mov       ecx,r12d
       lea       rcx,[r14+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       mov       eax,[r15+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L18
       jmp       near ptr M00_L14
M00_L19:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,17C71400B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,17C71400B30
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L20:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L21:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,17C71400BF8
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L22:
       mov       rbp,rsi
       jmp       near ptr M00_L14
M00_L23:
       mov       rcx,[r15+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       rax,r15
       jmp       near ptr M00_L02
M00_L24:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L25:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1135
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L37
       mov       rcx,rax
       call      qword ptr [7FFC89A88208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A270
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A108
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A250
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A7F8
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A8B8
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A8C0
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L43
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L42
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L42
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L42
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L41
       cmp       r8,4000
       ja        near ptr M01_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L39
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L46
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L47
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L49
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,17C71400B40
       cmp       rax,[rdx]
       je        near ptr M01_L33
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L48
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L34
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E524E0]
       vbroadcastss ymm1,dword ptr [7FFC89E52500]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L35
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        near ptr M01_L36
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L34:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L35:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L35
       jmp       near ptr M01_L29
M01_L36:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L36
       jmp       near ptr M01_L31
M01_L37:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L38:
       mov       rcx,rsi
       mov       r11,7FFC895F0C20
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C6F180]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L42:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07528]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0C28
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L44:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,17C71400BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L45:
       mov       rdx,rbx
       mov       rcx,7FFC89F76368
       call      qword ptr [7FFC89F64018]
       jmp       near ptr M01_L18
M01_L46:
       jmp       near ptr M01_L32
M01_L47:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L48:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L49:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A898
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89F4A8D8
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A218
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89F64018]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1921
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EACE10]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89EAE6B8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC896A5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,247E6400B38
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L18
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rax,247D0400068
       mov       r15,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L19
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r15
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E02C10
       call      qword ptr [7FFC89A0CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L20
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r15,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r14+30]
       mov       rcx,247D0400A08
       cmp       r12,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L22
M00_L02:
       mov       r14,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [r14],rdx
       jne       near ptr M00_L24
       mov       rax,[r14+8]
       mov       [rsp+30],rax
       mov       rdx,247E6400B40
       cmp       rax,[rdx]
       je        near ptr M00_L15
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L25
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L23
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L14
M00_L08:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89E561C0]
       vbroadcastss ymm1,dword ptr [7FFC89E561E0]
       lea       rcx,[rdx-20]
M00_L09:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L09
       vmovd     ecx,xmm0
M00_L10:
       cmp       r9,rdx
       jb        near ptr M00_L16
M00_L11:
       lea       r9d,[r12-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r14]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r14,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L13
       cmp       edi,r13d
       jl        near ptr M00_L17
       xor       r12d,r12d
M00_L12:
       lea       rcx,[r15+r12*2]
       mov       eax,[r14+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L12
M00_L13:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L14:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L15:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L16:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L16
       jmp       near ptr M00_L11
M00_L17:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L25
       mov       edx,r12d
       mov       eax,[r14+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L17
       jmp       near ptr M00_L13
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,247E6400B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,247E6400B38
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L20:
       mov       rbp,rsi
       jmp       near ptr M00_L13
M00_L21:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A0E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[r14+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       rax,r14
       jmp       near ptr M00_L02
M00_L23:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L24:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1194
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L51
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L36
       mov       rcx,rax
       call      qword ptr [7FFC89A88208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A378
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L57
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L52
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A210
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A358
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A948
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F4AA08
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F4AA10
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8981F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L44
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L37
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L43
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L42
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L41
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L41
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L41
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L40
       cmp       r8,4000
       ja        near ptr M01_L39
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L38
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L45
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,247D0400A08
       cmp       r12,[rcx]
       je        near ptr M01_L46
M01_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L47
M01_L20:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L49
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,247E6400B40
       cmp       rax,[rdx]
       je        near ptr M01_L34
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L23
M01_L21:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L25
       mov       rax,[rsp+38]
       jmp       short M01_L21
M01_L22:
       mov       rax,[rsp+38]
M01_L23:
       cmp       r10d,esi
       jae       near ptr M01_L60
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L48
       mov       r8,[rdx+30]
M01_L24:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L22
M01_L25:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L33
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E52E40]
       vbroadcastss ymm1,dword ptr [7FFC89E52E60]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L50
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        short M01_L35
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L60
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L35:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L60
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L60
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L35
       jmp       short M01_L31
M01_L36:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L37:
       mov       rcx,rsi
       mov       r11,7FFC895F0C28
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L39:
       mov       rcx,rax
       call      qword ptr [7FFC89C6F180]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L41:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07528]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L42:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0C30
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L43:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,247E6400BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L44:
       mov       rdx,rbx
       mov       rcx,7FFC89F66E90
       call      qword ptr [7FFC89EBFFD8]
       jmp       near ptr M01_L18
M01_L45:
       jmp       near ptr M01_L32
M01_L46:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A0E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L19
M01_L47:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L20
M01_L48:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L24
M01_L49:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L50:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L50
       jmp       near ptr M01_L29
M01_L51:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L52:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L53
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L53
       jmp       short M01_L54
M01_L53:
       mov       rcx,rsi
       mov       rdx,7FFC89F4A9E8
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L54:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L55
       jmp       short M01_L56
M01_L55:
       mov       rdx,7FFC89F4AA28
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L56:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L57:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L58
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L58
       jmp       short M01_L59
M01_L58:
       mov       rcx,rbx
       mov       rdx,7FFC89F4A320
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L59:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89EBFFD8]
M01_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1983
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EBCDE0]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M04_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M04_L04
       mov       rax,247D0400038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M04_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M04_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M04_L03
M04_L01:
       test      r9d,r9d
       je        short M04_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M04_L00
M04_L02:
       mov       rcx,7FFC89F2378C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896A6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M04_L03:
       cmp       r9d,[r10]
       jne       short M04_L02
       cmp       r11d,1
       jne       short M04_L02
       mov       rcx,7FFC89F23780
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M04_L05
M04_L04:
       mov       rcx,7FFC89F23788
       call      CORINFO_HELP_COUNTPROFILE32
M04_L05:
       mov       rcx,7FFC89F23784
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M05_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       call      qword ptr [7FFC89EBE688]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       push      rbx
       sub       rsp,20
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       short M06_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M06_L03
M06_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M06_L02
M06_L01:
       mov       rcx,7FFC89F221E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M06_L02:
       mov       rcx,247D0400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M06_L05
       mov       rcx,247D04000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M06_L04
       mov       rcx,7FFC89F221E8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M06_L01
M06_L03:
       mov       ecx,2
       call      qword ptr [7FFC89EBE268]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M06_L00
M06_L04:
       mov       rcx,7FFC89F221E4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89F221E0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M06_L05:
       mov       rcx,7FFC89F221EC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L01
; Total bytes of code 204
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M07_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,205BC000B30
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L19
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L20
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L21
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89DE2C10
       call      qword ptr [7FFC899ECBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L22
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r15+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L23
M00_L02:
       mov       r15,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L25
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,205BC000B40
       cmp       rax,[rdx]
       je        near ptr M00_L15
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L24
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L16
M00_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E35420]
       vbroadcastss ymm1,dword ptr [7FFC89E35440]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L17
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r15,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        near ptr M00_L18
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r14+r12*2]
       mov       eax,[r15+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L16:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L17:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L17
       jmp       near ptr M00_L12
M00_L18:
       mov       ecx,r12d
       lea       rcx,[r14+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       mov       eax,[r15+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L18
       jmp       near ptr M00_L14
M00_L19:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,205BC000B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,205BC000B30
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L20:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L21:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,205BC000BF8
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L22:
       mov       rbp,rsi
       jmp       near ptr M00_L14
M00_L23:
       mov       rcx,[r15+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       rax,r15
       jmp       near ptr M00_L02
M00_L24:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L25:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1135
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L37
       mov       rcx,rax
       call      qword ptr [7FFC89A68208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F29FC8
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC897FF618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F29E60
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F29FA8
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F2A760
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F2A820
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F2A828
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC897FF618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L43
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L42
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L42
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L42
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L41
       cmp       r8,4000
       ja        near ptr M01_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L39
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L46
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L47
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L49
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,205BC000B40
       cmp       rax,[rdx]
       je        near ptr M01_L33
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L48
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L34
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E337A0]
       vbroadcastss ymm1,dword ptr [7FFC89E337C0]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L35
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        near ptr M01_L36
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L34:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L35:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L35
       jmp       near ptr M01_L29
M01_L36:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L36
       jmp       near ptr M01_L31
M01_L37:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L38:
       mov       rcx,rsi
       mov       r11,7FFC895D0C20
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C4F180]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L42:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7570]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D0C28
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L44:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,205BC000BF0
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L45:
       mov       rdx,rbx
       mov       rcx,7FFC89F57400
       call      qword ptr [7FFC89F44048]
       jmp       near ptr M01_L18
M01_L46:
       jmp       near ptr M01_L32
M01_L47:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L48:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L49:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F2A800
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89F2A840
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F29F70
       call      qword ptr [7FFC898A7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89F44048]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1921
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89E9C690]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8968D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89E9E6B8]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC89685C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rcx,20024000B20
       mov       rdi,[rcx]
       test      rdi,rdi
       je        near ptr M00_L19
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rax,2000E000068
       mov       r14,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+10],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       test      rsi,rsi
       je        near ptr M00_L14
       xor       ecx,ecx
       mov       [rbp+20],rcx
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rbp+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+48],0
       mov       rdx,[rbp+18]
       mov       rcx,7FFC89DBDE88
       call      qword ptr [7FFC89A1CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L20
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rbp+30]
       mov       rcx,2000E000A08
       cmp       r12,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rdx,[rbp+28]
       movzx     r8d,byte ptr [rbp+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+38]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+38]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rbp+20],0
       jne       near ptr M00_L22
M00_L02:
       mov       rbp,rax
       mov       r12d,edi
       mov       rax,[rbp]
       mov       [rsp+40],rax
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       rax,rdx
       jne       near ptr M00_L24
       mov       r8,[rbp+8]
       mov       [rsp+28],r8
       mov       rdx,20024000B28
       cmp       r8,[rdx]
       je        near ptr M00_L18
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+20],rax
       xor       r10d,r10d
       mov       r9,[rsp+28]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+20]
       jmp       short M00_L03
       nop       word ptr [rax+rax]
M00_L04:
       mov       rax,[rsp+20]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L25
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L23
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+28]
       jg        short M00_L04
M00_L07:
       lea       rcx,[rbp+20]
       mov       rdx,[rsp+20]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+18]
       test      rcx,rcx
       jne       near ptr M00_L17
M00_L08:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89DE9D00]
       vbroadcastss ymm1,dword ptr [7FFC89DE9D20]
       lea       rcx,[rdx-20]
M00_L09:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L09
       vmovd     ecx,xmm0
M00_L10:
       cmp       r9,rdx
       jb        near ptr M00_L15
M00_L11:
       lea       r9d,[r12-1]
       mov       rcx,rbp
       mov       rdx,rax
       xor       r8d,r8d
       mov       rbp,[rsp+40]
       mov       r10,[rbp+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+30]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L13
       cmp       edi,r13d
       jl        near ptr M00_L16
       xor       r12d,r12d
M00_L12:
       lea       rcx,[r15+r12*2]
       mov       eax,[rbp+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L12
M00_L13:
       mov       [rsp+48],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L14:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L15:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L15
       jmp       near ptr M00_L11
M00_L16:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L25
       mov       edx,r12d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L16
       jmp       near ptr M00_L13
M00_L17:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L18:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L19:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,20024000B10
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,20024000B20
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L20:
       mov       r14,rsi
       jmp       near ptr M00_L13
M00_L21:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[rbp+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       mov       rax,rbp
       jmp       near ptr M00_L02
M00_L23:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+20]
       jmp       near ptr M00_L06
M00_L24:
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rsp+40]
       mov       r10,[rax+40]
       call      qword ptr [r10+20]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1198
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      qword ptr [7FFC896B6850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L51
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC896B6850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L38
       mov       rcx,rax
       call      qword ptr [7FFC89A98208]; System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L19
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89EF02B0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L57
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L52
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89EF0148
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89EF0290
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89EF1D88
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89EF1E48
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89EF1E50
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L39
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L43
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L42
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L42
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L42
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L41
       cmp       r8,4000
       jbe       short M01_L17
       mov       rcx,rax
       call      qword ptr [7FFC89D956F8]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M01_L18
M01_L17:
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L40
M01_L18:
       mov       rax,rbx
M01_L19:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L46
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,2000E000A08
       cmp       r12,[rcx]
       je        near ptr M01_L47
M01_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L48
M01_L21:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,20024000B28
       cmp       rax,[rdx]
       je        near ptr M01_L37
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L24
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L24
M01_L22:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L26
       mov       rax,[rsp+38]
       jmp       short M01_L22
M01_L23:
       mov       rax,[rsp+38]
M01_L24:
       cmp       r10d,esi
       jae       near ptr M01_L60
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L49
       mov       r8,[rdx+30]
M01_L25:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L23
M01_L26:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L36
M01_L27:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L29
       vmovups   ymm0,[7FFC89DE94E0]
       vbroadcastss ymm1,dword ptr [7FFC89DE9500]
       lea       rcx,[rdx-20]
M01_L28:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L28
       vmovd     ecx,xmm0
M01_L29:
       cmp       r9,rdx
       jb        short M01_L34
M01_L30:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L32
       cmp       esi,r13d
       jl        short M01_L35
       xor       ebp,ebp
M01_L31:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L60
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L31
M01_L32:
       mov       rax,r14
M01_L33:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L34:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L34
       jmp       short M01_L30
M01_L35:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L60
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L60
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L35
       jmp       short M01_L32
M01_L36:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L37:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L38:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L39:
       mov       rcx,rsi
       mov       r11,7FFC89600B28
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L40:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L41:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L42:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C7F6F0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600B30
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L44:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC896B5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,20024000B60
       mov       rbx,[rdx]
       jmp       near ptr M01_L18
M01_L45:
       mov       rdx,rbx
       mov       rcx,7FFC89EE9FF0
       call      qword ptr [7FFC89EAC780]
       jmp       near ptr M01_L19
M01_L46:
       jmp       near ptr M01_L33
M01_L47:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L20
M01_L48:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L21
M01_L49:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L25
M01_L50:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L27
M01_L51:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L52:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L53
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L53
       jmp       short M01_L54
M01_L53:
       mov       rcx,rsi
       mov       rdx,7FFC89EF1E28
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L54:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L55
       jmp       short M01_L56
M01_L55:
       mov       rdx,7FFC89EF1E68
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L56:
       mov       rcx,rdx
       call      qword ptr [7FFC896B5728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L57:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L58
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L58
       jmp       short M01_L59
M01_L58:
       mov       rcx,rbx
       mov       rdx,7FFC89EF0258
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L59:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89EAC780]
M01_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1987
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EAC648]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M04_L04
       mov       rdi,[rbx]
       cmp       rdi,rsi
       je        near ptr M04_L04
       call      qword ptr [7FFC82D89C18]
       mov       rdx,[rax]
       add       rdx,10
       mov       rax,rdi
       rol       rax,20
       xor       rax,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rax,r8
       mov       ecx,[rdx]
       shr       rax,cl
       xor       ecx,ecx
M04_L00:
       lea       r8d,[rax+1]
       movsxd    r8,r8d
       lea       r8,[r8+r8*2]
       lea       r8,[rdx+r8*8]
       mov       r10d,[r8]
       and       r10d,0FFFFFFFE
       cmp       [r8+8],rdi
       jne       short M04_L01
       mov       r9,rsi
       xor       r9,[r8+10]
       cmp       r9,1
       jbe       short M04_L03
M04_L01:
       test      r10d,r10d
       je        short M04_L02
       inc       ecx
       add       eax,ecx
       and       eax,[rdx+4]
       cmp       ecx,8
       jl        short M04_L00
M04_L02:
       mov       rdx,rbx
       mov       rcx,rsi
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M04_L03:
       cmp       r10d,[r8]
       jne       short M04_L02
       cmp       r9d,1
       jne       short M04_L02
M04_L04:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 181
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M05_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       call      qword ptr [7FFC89EAD2A8]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       call      qword ptr [7FFC82D8AEB0]
       mov       rax,[rax+10]
       test      rax,rax
       je        short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      qword ptr [7FFC82D897E8]
       mov       rcx,[rax+20]
       test      rcx,rcx
       jne       short M06_L02
       mov       rcx,[rax]
       test      rcx,rcx
       mov       rax,rcx
       jne       short M06_L00
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       jmp       qword ptr [rax]
M06_L02:
       mov       rax,rcx
       jmp       short M06_L00
; Total bytes of code 69
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M07_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,1D98FC02B28
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L19
M00_L00:
       mov       r14,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+10],eax
       lea       rcx,[r15+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L20
       xor       ecx,ecx
       mov       [r15+20],rcx
       lea       rcx,[r15+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       test      rdx,rdx
       je        near ptr M00_L21
M00_L01:
       lea       rcx,[r15+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E090B0
       call      qword ptr [7FFC89A2CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L22
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r15+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r15+28]
       movzx     r8d,byte ptr [r15+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r15+20],0
       jne       near ptr M00_L23
M00_L02:
       mov       r15,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [r15],rdx
       jne       near ptr M00_L25
       mov       rax,[r15+8]
       mov       [rsp+30],rax
       mov       rdx,1D98FC02B38
       cmp       rax,[rdx]
       je        near ptr M00_L17
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L26
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L24
       mov       r8,rdx
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r15+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r15+18]
       test      rcx,rcx
       jne       near ptr M00_L18
M00_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E72A00]
       vbroadcastss ymm1,dword ptr [7FFC89E72A20]
       lea       rcx,[rdx-20]
M00_L10:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L10
       vmovd     ecx,xmm0
M00_L11:
       cmp       r9,rdx
       jb        near ptr M00_L15
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,r15
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r15]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r15,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        short M00_L16
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r14+r12*2]
       mov       eax,[r15+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L15
       jmp       near ptr M00_L12
M00_L16:
       mov       ecx,r12d
       lea       rcx,[r14+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       mov       eax,[r15+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L26
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L16
       jmp       near ptr M00_L14
M00_L17:
       lea       rcx,[r15+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L18:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L19:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,1D98FC02B20
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1D98FC02B28
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L20:
       mov       ecx,11
       call      qword ptr [7FFC898E7E58]
       int       3
M00_L21:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,1D98FC02C28
       mov       rdx,[rcx]
       jmp       near ptr M00_L01
M00_L22:
       mov       rbp,rsi
       jmp       near ptr M00_L14
M00_L23:
       mov       rcx,[r15+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r15,rax
       mov       rax,r15
       jmp       near ptr M00_L02
M00_L24:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L25:
       mov       rcx,r15
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1131
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L37
       mov       rcx,rax
       call      qword ptr [7FFC89AA8208]; Precode of System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F7CE10
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F7CCA8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F7CDF0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F7D300
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F7D3C0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F7D3C8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L43
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L42
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L42
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L42
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L41
       cmp       r8,4000
       ja        near ptr M01_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L39
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L46
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L47
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L49
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,1D98FC02B38
       cmp       rax,[rdx]
       je        near ptr M01_L35
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L48
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L36
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E71D20]
       vbroadcastss ymm1,dword ptr [7FFC89E71D40]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        short M01_L33
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        short M01_L34
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L33
       jmp       short M01_L29
M01_L34:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L34
       jmp       short M01_L31
M01_L35:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L36:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L37:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L38:
       mov       rcx,rsi
       mov       r11,7FFC89610E88
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89D140F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rax
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L42:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C8F6F0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89610E90
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L44:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,1D98FC02C20
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L45:
       mov       rdx,rbx
       mov       rcx,7FFC89FA5B88
       call      qword ptr [7FFC89F94510]
       jmp       near ptr M01_L18
M01_L46:
       jmp       near ptr M01_L32
M01_L47:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L48:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L49:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC89F7D3A0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89EF8DA0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC89F7CDB8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89F94510]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1907
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L03
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L01
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       jmp       short M03_L04
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       call      qword ptr [7FFC89DBE9A0]
       int       3
M03_L04:
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896CD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 96
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89EAE700]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC896C5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rdi,rsi
       mov       rcx,19F3D800B38
       mov       rbp,[rcx]
       test      rbp,rbp
       je        near ptr M00_L18
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rax,19F27800068
       mov       r15,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       je        near ptr M00_L19
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r15
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,rsi
       mov       rcx,7FFC89E13540
       call      qword ptr [7FFC89A1CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L20
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r15,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r14+30]
       mov       rcx,19F27800A08
       cmp       r12,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L22
M00_L02:
       mov       r14,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [r14],rdx
       jne       near ptr M00_L24
       mov       rax,[r14+8]
       mov       [rsp+30],rax
       mov       rdx,19F3D800B40
       cmp       rax,[rdx]
       je        near ptr M00_L15
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L25
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L23
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L14
M00_L08:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89E80280]
       vbroadcastss ymm1,dword ptr [7FFC89E802A0]
       lea       rcx,[rdx-20]
M00_L09:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L09
       vmovd     ecx,xmm0
M00_L10:
       cmp       r9,rdx
       jb        near ptr M00_L16
M00_L11:
       lea       r9d,[r12-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r14]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       r14,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L13
       cmp       edi,r13d
       jl        near ptr M00_L17
       xor       r12d,r12d
M00_L12:
       lea       rcx,[r15+r12*2]
       mov       eax,[r14+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L12
M00_L13:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L14:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L15:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L16:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L16
       jmp       near ptr M00_L11
M00_L17:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L25
       mov       edx,r12d
       mov       eax,[r14+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L17
       jmp       near ptr M00_L13
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,19F3D800B28
       mov       rdx,[rdx]
       mov       rcx,rbp
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,19F3D800B38
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L20:
       mov       rbp,rsi
       jmp       near ptr M00_L13
M00_L21:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[r14+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       rax,r14
       jmp       near ptr M00_L02
M00_L23:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L24:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1194
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L51
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L37
       mov       rcx,rax
       call      qword ptr [7FFC89A98208]; Precode of System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC89F996E0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L57
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L52
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC89F99578
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC89F996C0
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC89F99D60
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC89F99E20
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC89F99E28
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8982F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L43
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L42
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L42
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L42
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L41
       cmp       r8,4000
       ja        near ptr M01_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L39
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L46
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,19F27800A08
       cmp       r12,[rcx]
       je        near ptr M01_L47
M01_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L48
M01_L20:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,19F3D800B40
       cmp       rax,[rdx]
       je        near ptr M01_L34
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L23
M01_L21:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L25
       mov       rax,[rsp+38]
       jmp       short M01_L21
M01_L22:
       mov       rax,[rsp+38]
M01_L23:
       cmp       r10d,esi
       jae       near ptr M01_L60
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L49
       mov       r8,[rdx+30]
M01_L24:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L22
M01_L25:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L33
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89E7FA20]
       vbroadcastss ymm1,dword ptr [7FFC89E7FA40]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jb        near ptr M01_L35
M01_L29:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L31
       cmp       esi,r13d
       jl        near ptr M01_L36
       xor       ebp,ebp
M01_L30:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L60
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L30
M01_L31:
       mov       rax,r14
M01_L32:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L33:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L35:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L35
       jmp       near ptr M01_L29
M01_L36:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L60
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L60
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L36
       jmp       near ptr M01_L31
M01_L37:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L38:
       mov       rcx,rsi
       mov       r11,7FFC89600D38
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F618]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L42:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17510]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600D40
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L44:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,19F3D800C58
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L45:
       mov       rdx,rbx
       mov       rcx,7FFC89FA8B50
       call      qword ptr [7FFC89F74C78]
       jmp       near ptr M01_L18
M01_L46:
       jmp       near ptr M01_L32
M01_L47:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC89A1E160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L19
M01_L48:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L20
M01_L49:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L24
M01_L50:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L51:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L52:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L53
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L53
       jmp       short M01_L54
M01_L53:
       mov       rcx,rsi
       mov       rdx,7FFC89F99E00
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L54:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L55
       jmp       short M01_L56
M01_L55:
       mov       rdx,7FFC89F51198
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L56:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L57:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L58
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L58
       jmp       short M01_L59
M01_L58:
       mov       rcx,rbx
       mov       rdx,7FFC89F99688
       call      qword ptr [7FFC898D7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L59:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89F74C78]
M01_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1990
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L02
       cmp       rdx,[r8]
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       call      qword ptr [7FFC89EBC690]
       int       3
M03_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M03_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M04_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M04_L04
       mov       rax,19F27800038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M04_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M04_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M04_L03
M04_L01:
       test      r9d,r9d
       je        short M04_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M04_L00
M04_L02:
       mov       rcx,7FFC89F324D4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896B6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M04_L03:
       cmp       r9d,[r10]
       jne       short M04_L02
       cmp       r11d,1
       jne       short M04_L02
       mov       rcx,7FFC89F324C8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M04_L05
M04_L04:
       mov       rcx,7FFC89F324D0
       call      CORINFO_HELP_COUNTPROFILE32
M04_L05:
       mov       rcx,7FFC89F324CC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M05_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       call      qword ptr [7FFC89EBE5F8]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       push      rbx
       sub       rsp,20
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],2
       jle       short M06_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M06_L03
M06_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M06_L02
M06_L01:
       mov       rcx,7FFC89F30F60
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M06_L02:
       mov       rcx,19F27800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M06_L05
       mov       rcx,19F278000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M06_L04
       mov       rcx,7FFC89F30F68
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M06_L01
M06_L03:
       mov       ecx,2
       call      qword ptr [7FFC89EBE1F0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M06_L00
M06_L04:
       mov       rcx,7FFC89F30F64
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89F30F60
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M06_L05:
       mov       rcx,7FFC89F30F6C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M06_L01
; Total bytes of code 204
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M07_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rcx,15101C00BE8
       mov       rdi,[rcx]
       test      rdi,rdi
       je        near ptr M00_L21
M00_L00:
       mov       rbp,[rbx+2E8]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r14+10],eax
       lea       rcx,[r14+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       test      rsi,rsi
       je        near ptr M00_L17
       xor       ecx,ecx
       mov       [r14+20],rcx
       lea       rcx,[r14+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       test      rdx,rdx
       jne       short M00_L02
       test      byte ptr [7FFC8A051908],1
       je        near ptr M00_L22
M00_L01:
       mov       rcx,15101C00C60
       mov       rdx,[rcx]
M00_L02:
       lea       rcx,[r14+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+48],0
       mov       rdx,[r14+18]
       mov       rcx,7FFC89F32BF0
       call      qword ptr [7FFC89A2CBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L23
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r15,[rbp+10]
       mov       r13d,[rbp+8]
       mov       r12,[r14+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rdx,[r14+28]
       movzx     r8d,byte ptr [r14+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+38]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+38]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [r14+20],0
       jne       near ptr M00_L24
M00_L03:
       mov       r14,rax
       mov       r12d,edi
       mov       rax,[r14]
       mov       [rsp+40],rax
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       rax,rdx
       jne       near ptr M00_L26
       mov       r8,[r14+8]
       mov       [rsp+28],r8
       mov       rdx,15101C00BF8
       cmp       r8,[rdx]
       je        near ptr M00_L19
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+20],rax
       xor       r10d,r10d
       mov       r9,[rsp+28]
       test      r9,r9
       je        short M00_L06
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L06
M00_L04:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L08
       mov       rax,[rsp+20]
       jmp       short M00_L04
       nop       dword ptr [rax]
M00_L05:
       mov       rax,[rsp+20]
M00_L06:
       cmp       r10d,edi
       jae       near ptr M00_L27
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L25
       mov       r8,rdx
M00_L07:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+28]
       jg        short M00_L05
M00_L08:
       lea       rcx,[r14+20]
       mov       rdx,[rsp+20]
       call      CORINFO_HELP_ASSIGN_REF
M00_L09:
       mov       rcx,[r14+18]
       test      rcx,rcx
       jne       near ptr M00_L20
M00_L10:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L12
       vmovups   ymm0,[7FFC89FA7660]
       vbroadcastss ymm1,dword ptr [7FFC89FA7680]
       lea       rcx,[rdx-20]
M00_L11:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L11
       vmovd     ecx,xmm0
M00_L12:
       cmp       r9,rdx
       jae       short M00_L14
M00_L13:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L13
M00_L14:
       lea       r9d,[r12-1]
       mov       rcx,r14
       mov       rdx,rax
       xor       r8d,r8d
       mov       r14,[rsp+40]
       mov       r10,[r14+40]
       call      qword ptr [r10+30]
       mov       r14,[rsp+30]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L16
       cmp       edi,r13d
       jl        short M00_L18
       xor       r12d,r12d
       xchg      ax,ax
M00_L15:
       lea       rcx,[r15+r12*2]
       mov       eax,[r14+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L27
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L15
M00_L16:
       mov       [rsp+48],rbp
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFC898E7E58]
       int       3
M00_L18:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L27
       mov       edx,r12d
       mov       eax,[r14+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L27
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L18
       jmp       short M00_L16
M00_L19:
       lea       rcx,[r14+20]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L09
M00_L20:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L10
M00_L21:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,15101C00BE0
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,15101C00BE8
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L22:
       mov       rcx,offset MT_System.Collections.Generic.Comparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L23:
       mov       rbp,rsi
       jmp       near ptr M00_L16
M00_L24:
       mov       rcx,[r14+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r14,rax
       mov       rax,r14
       jmp       near ptr M00_L03
M00_L25:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+20]
       jmp       near ptr M00_L07
M00_L26:
       mov       rcx,r14
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rsp+40]
       mov       r10,[rax+40]
       call      qword ptr [r10+20]
       jmp       near ptr M00_L10
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1145
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       [rsp+60],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L50
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rax],rcx
       jne       near ptr M01_L37
       mov       rcx,rax
       call      qword ptr [7FFC89AA8208]; Precode of System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L18
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC8A039AC8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L56
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L51
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC8A039960
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC8A039AA8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC8A03A120
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC8A03A1E0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC8A03A1E8
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L43
       mov       ebp,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L42
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L42
       cmp       ebp,[rbx+8]
       ja        near ptr M01_L42
       mov       r8d,ebp
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L41
       cmp       r8,4000
       ja        near ptr M01_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L39
M01_L17:
       mov       rax,rbx
M01_L18:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L46
       mov       ebp,esi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rdi+30]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rdi+28]
       movzx     r8d,byte ptr [rdi+48]
       mov       [rsp+5C],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+5C]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L47
M01_L19:
       mov       rdi,rax
       mov       r12d,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       cmp       [rdi],rdx
       jne       near ptr M01_L49
       mov       rax,[rdi+8]
       mov       [rsp+40],rax
       mov       rdx,15101C00BF8
       cmp       rax,[rdx]
       je        near ptr M01_L35
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+38],rax
       xor       r10d,r10d
       mov       r9,[rsp+40]
       test      r9,r9
       je        short M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M01_L22
M01_L20:
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       r8,rdx
       mov       [rsp+58],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+58]
       inc       r10d
       cmp       esi,r10d
       jle       short M01_L24
       mov       rax,[rsp+38]
       jmp       short M01_L20
M01_L21:
       mov       rax,[rsp+38]
M01_L22:
       cmp       r10d,esi
       jae       near ptr M01_L59
       mov       [rsp+58],r10d
       mov       edx,r10d
       mov       rdx,[rbx+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M01_L48
       mov       r8,rdx
M01_L23:
       mov       edx,[rsp+58]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+58]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+40]
       jg        short M01_L21
M01_L24:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
M01_L25:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M01_L36
M01_L26:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       lea       rdx,[r9+rbp*4]
       cmp       r12d,8
       jl        short M01_L28
       vmovups   ymm0,[7FFC89FA6E40]
       vbroadcastss ymm1,dword ptr [7FFC89FA6E60]
       lea       rcx,[rdx-20]
M01_L27:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L27
       vmovd     ecx,xmm0
M01_L28:
       cmp       r9,rdx
       jae       short M01_L30
M01_L29:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L29
M01_L30:
       lea       r9d,[r12-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+48]
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L32
       cmp       esi,r13d
       jl        short M01_L34
       xor       ebp,ebp
       nop       word ptr [rax+rax]
M01_L31:
       lea       rcx,[r15+rbp*2]
       mov       r12d,[rdi+rbp+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbp,4
       dec       r13d
       jne       short M01_L31
M01_L32:
       mov       rax,r14
M01_L33:
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L34:
       mov       ecx,ebp
       lea       rcx,[r15+rcx*8]
       cmp       ebp,esi
       jae       near ptr M01_L59
       mov       edx,ebp
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L59
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L34
       jmp       short M01_L32
M01_L35:
       lea       rcx,[rdi+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L25
M01_L36:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L37:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L38:
       mov       rcx,rsi
       mov       r11,7FFC89610F50
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89D14108]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L41:
       mov       rcx,rax
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L42:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C8F708]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89610F58
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L44:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,15101C00C58
       mov       rbx,[rdx]
       jmp       near ptr M01_L17
M01_L45:
       mov       rdx,rbx
       mov       rcx,7FFC8A0515A8
       call      qword ptr [7FFC8A024948]
       jmp       near ptr M01_L18
M01_L46:
       jmp       near ptr M01_L33
M01_L47:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M01_L19
M01_L48:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+38]
       jmp       near ptr M01_L23
M01_L49:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L26
M01_L50:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L51:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L52
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L52
       jmp       short M01_L53
M01_L52:
       mov       rcx,rsi
       mov       rdx,7FFC8A03A1C0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L53:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L54
       jmp       short M01_L55
M01_L54:
       mov       rdx,7FFC89DF32E0
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L55:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L56:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L57
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L57
       jmp       short M01_L58
M01_L57:
       mov       rcx,rbx
       mov       rdx,7FFC8A039A70
       call      qword ptr [7FFC898E7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L58:
       mov       rdx,rsi
       vzeroupper
       add       rsp,68
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8A024948]
M01_L59:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1911
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithComparer>b__2_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,rdx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L02
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L01
       cmp       rdx,[r8]
       je        short M03_L00
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L02:
       call      qword ptr [7FFC89DB51E8]
       int       3
M03_L03:
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896CD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M04_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       call      qword ptr [7FFC89DBFF78]
       int       3
; Total bytes of code 44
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
       jmp       qword ptr [7FFC896C5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       [rsp+48],rax
       mov       rbx,rcx
       mov       rsi,[rbx+2F0]
       mov       rcx,217D0002C20
       mov       rdi,[rcx]
       test      rdi,rdi
       je        near ptr M00_L18
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rax,217D0000068
       mov       r14,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rbp+10],eax
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       test      rsi,rsi
       je        near ptr M00_L19
       xor       ecx,ecx
       mov       [rbp+20],rcx
       lea       rcx,[rbp+28]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rbp+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rbp+48],0
       mov       rdx,[rbp+18]
       mov       rcx,7FFC89F0D7F0
       call      qword ptr [7FFC899FCBB8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       mov       edi,[rsi+8]
       cmp       edi,1
       jle       near ptr M00_L20
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rbp+30]
       mov       rcx,217D0000A08
       cmp       r12,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[rbp+28]
       movzx     r8d,byte ptr [rbp+48]
       mov       [rsp+54],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+40]
       mov       ecx,[rsp+54]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rbp+20],0
       jne       near ptr M00_L22
M00_L02:
       mov       rbp,rax
       mov       r12d,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rbp],rdx
       jne       near ptr M00_L24
       mov       rax,[rbp+8]
       mov       [rsp+30],rax
       mov       rdx,217D0002C28
       cmp       rax,[rdx]
       je        near ptr M00_L17
       mov       edx,r12d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        short M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       r8,[rdx+30]
       mov       [rsp+50],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+50]
       inc       r10d
       cmp       edi,r10d
       jle       short M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,edi
       jae       near ptr M00_L25
       mov       [rsp+50],r10d
       mov       edx,r10d
       mov       rdx,[rsi+rdx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       cmp       [r9+18],rcx
       jne       near ptr M00_L23
       mov       r8,[rdx+30]
M00_L06:
       mov       edx,[rsp+50]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+50]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        short M00_L04
M00_L07:
       lea       rcx,[rbp+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+18]
       test      rcx,rcx
       jne       near ptr M00_L16
M00_L08:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,r12d
       lea       rdx,[r9+rdx*4]
       cmp       r12d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89F8FD20]
       vbroadcastss ymm1,dword ptr [7FFC89F8FD40]
       lea       rcx,[rdx-20]
M00_L09:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M00_L09
       vmovd     ecx,xmm0
M00_L10:
       cmp       r9,rdx
       jae       short M00_L12
M00_L11:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M00_L11
M00_L12:
       lea       r9d,[r12-1]
       mov       rcx,rbp
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rbp]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rbp,[rsp+38]
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M00_L14
       cmp       edi,r13d
       jl        short M00_L15
       xor       r12d,r12d
M00_L13:
       lea       rcx,[r15+r12*2]
       mov       eax,[rbp+r12+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r12,4
       dec       r13d
       jne       short M00_L13
M00_L14:
       mov       [rsp+48],r14
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       vzeroupper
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
M00_L15:
       mov       ecx,r12d
       lea       rcx,[r15+rcx*8]
       cmp       r12d,edi
       jae       near ptr M00_L25
       mov       edx,r12d
       mov       eax,[rbp+rdx*4+10]
       cmp       eax,edi
       jae       near ptr M00_L25
       mov       edx,eax
       mov       rdx,[rsi+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r12d
       cmp       r12d,r13d
       jl        short M00_L15
       jmp       short M00_L14
M00_L16:
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L17:
       mov       rdx,rsi
       mov       rcx,offset MT_System.String[]
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,217D0002C10
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,217D0002C20
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L20:
       mov       r14,rsi
       jmp       near ptr M00_L14
M00_L21:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FFC898B5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r12
       xor       r8d,r8d
       call      qword ptr [7FFC899FE160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[rbp+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       mov       rax,rbp
       jmp       near ptr M00_L02
M00_L23:
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L24:
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8d,r12d
       mov       rax,[rbp]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1162
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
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
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],40
       jle       short M01_L02
       mov       rcx,[rcx+40]
       test      rcx,rcx
       je        short M01_L02
M01_L00:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        short M01_L03
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rdi],rdx
       jne       near ptr M01_L54
       mov       rbx,[rdi+18]
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       [rax],rcx
       jne       near ptr M01_L39
       mov       rcx,rax
       call      qword ptr [7FFC89A78208]; Precode of System.Linq.Enumerable+OrderedIterator`1[[System.__Canon, System.Private.CoreLib]].ToArray()
M01_L01:
       jmp       near ptr M01_L21
M01_L02:
       mov       rcx,rbx
       mov       rdx,7FFC8A019160
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M01_L00
M01_L03:
       mov       rcx,[rbx+18]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        near ptr M01_L10
M01_L04:
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L60
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L11
       mov       rsi,[rcx+38]
       test      rsi,rsi
       je        near ptr M01_L11
M01_L05:
       mov       rcx,[rsi+18]
       mov       r11,[rcx+28]
       test      r11,r11
       je        near ptr M01_L12
M01_L06:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       je        near ptr M01_L55
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],38
       jle       near ptr M01_L13
       mov       rcx,[rcx+38]
       test      rcx,rcx
       je        near ptr M01_L13
M01_L07:
       movsxd    rdx,ebx
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],40
       jle       near ptr M01_L14
       mov       r11,[rcx+40]
       test      r11,r11
       je        near ptr M01_L14
M01_L08:
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [r11]
M01_L09:
       mov       rax,rbx
       vzeroupper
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
M01_L10:
       mov       rcx,rbx
       mov       rdx,7FFC8A018FF8
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L11:
       mov       rcx,rbx
       mov       rdx,7FFC8A019140
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rsi,rax
       jmp       near ptr M01_L05
M01_L12:
       mov       rcx,rsi
       mov       rdx,7FFC8A019BF8
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L06
M01_L13:
       mov       rcx,rsi
       mov       rdx,7FFC8A019CB8
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M01_L07
M01_L14:
       mov       rcx,rsi
       mov       rdx,7FFC8A019CC0
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L08
M01_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M01_L49
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L48
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L47
       mov       ebp,[rsi+8]
       mov       r14,[rsi]
       cmp       dword ptr [r14+4],18
       jne       short M01_L17
       cmp       ebp,[rsi+8]
       ja        short M01_L17
       cmp       ebp,[rbx+8]
       jbe       near ptr M01_L37
M01_L17:
       mov       rcx,[rsi]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       near ptr M01_L33
       xor       r14d,r14d
M01_L18:
       test      r14d,r14d
       jg        near ptr M01_L41
       mov       ecx,r14d
       neg       ecx
       js        near ptr M01_L42
       lea       edx,[rcx+rbp]
       cmp       edx,[rsi+8]
       ja        near ptr M01_L42
       mov       rdx,[rbx]
       mov       edx,[rdx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       jne       near ptr M01_L34
       xor       r14d,r14d
M01_L19:
       test      r14d,r14d
       jg        near ptr M01_L43
       mov       edx,r14d
       neg       edx
       js        near ptr M01_L44
       lea       r8d,[rdx+rbp]
       cmp       r8d,[rbx+8]
       ja        near ptr M01_L44
       mov       r8,[rsi]
       movzx     eax,word ptr [r8]
       mov       r10d,ebp
       imul      r10,rax
       mov       ecx,ecx
       imul      rcx,rax
       lea       r9,[rsi+rcx+10]
       mov       ecx,edx
       imul      rcx,rax
       lea       rcx,[rbx+rcx+10]
       test      dword ptr [r8],1000000
       je        near ptr M01_L35
       cmp       r10,4000
       ja        near ptr M01_L46
       mov       rdx,r9
       mov       r8,r10
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L45
M01_L20:
       mov       rax,rbx
M01_L21:
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M01_L50
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+30]
       mov       rcx,217D0000A08
       cmp       r13,[rcx]
       je        near ptr M01_L51
M01_L22:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+28]
       movzx     eax,byte ptr [rdi+48]
       mov       [rsp+2C],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+2C]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+20],0
       jne       near ptr M01_L52
M01_L23:
       mov       edi,esi
       mov       r12,[r13]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.RefTypes.Person, System.String>
       cmp       r12,rcx
       jne       near ptr M01_L53
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89A7B580]; System.Linq.Enumerable+EnumerableSorter`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].ComputeKeys(System.__Canon[], Int32)
M01_L24:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+20],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,edi
       lea       rdx,[r9+rdx*4]
       cmp       edi,8
       jl        short M01_L26
       vmovups   ymm0,[7FFC89F8F560]
       vbroadcastss ymm1,dword ptr [7FFC89F8F580]
       lea       rcx,[rdx-20]
M01_L25:
       vmovups   [r9],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       r9,20
       cmp       r9,rcx
       jbe       short M01_L25
       vmovd     ecx,xmm0
M01_L26:
       cmp       r9,rdx
       jae       short M01_L28
M01_L27:
       lea       r8d,[rcx+1]
       mov       [r9],ecx
       add       r9,4
       cmp       r9,rdx
       mov       ecx,r8d
       jb        short M01_L27
M01_L28:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[r12+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+20]
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M01_L30
       cmp       esi,r15d
       jl        short M01_L32
       xor       r13d,r13d
       nop       dword ptr [rax]
M01_L29:
       lea       rcx,[r14+r13*2]
       mov       r12d,[rdi+r13+10]
       cmp       r12d,esi
       jae       near ptr M01_L63
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       add       r13,4
       dec       r15d
       jne       short M01_L29
M01_L30:
       mov       rax,rbp
M01_L31:
       vzeroupper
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
M01_L32:
       mov       ecx,r13d
       lea       rcx,[r14+rcx*8]
       cmp       r13d,esi
       jae       near ptr M01_L63
       mov       edx,r13d
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M01_L63
       mov       edx,r12d
       mov       rdx,[rbx+rdx*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       inc       r13d
       cmp       r13d,r15d
       jl        short M01_L32
       jmp       short M01_L30
M01_L33:
       movsxd    rcx,ecx
       mov       r14d,[rsi+rcx*4+10]
       jmp       near ptr M01_L18
M01_L34:
       movsxd    rdx,edx
       mov       r14d,[rbx+rdx*4+10]
       jmp       near ptr M01_L19
M01_L35:
       cmp       r10,40
       je        short M01_L36
       mov       rdx,r9
       mov       r8,r10
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L36:
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymm1,ymmword ptr [r9+20]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymmword ptr [rcx+20],ymm1
       jmp       near ptr M01_L20
M01_L37:
       mov       r8d,ebp
       movzx     ecx,word ptr [r14]
       imul      r8,rcx
       lea       rdx,[rsi+10]
       lea       rcx,[rbx+10]
       test      dword ptr [r14],1000000
       jne       short M01_L38
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L38:
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L39:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L01
M01_L40:
       mov       rcx,rsi
       mov       r11,7FFC895E0F80
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L41:
       mov       ecx,167
       mov       rdx,7FFC895D4000
       call      qword ptr [7FFC898B7798]
       mov       r8,rax
       mov       edx,r14d
       xor       ecx,ecx
       call      qword ptr [7FFC89DBC858]
       int       3
M01_L42:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89DBC8D0]
       mov       rbx,rax
       mov       ecx,12D
       mov       rdx,7FFC895D4000
       call      qword ptr [7FFC898B7798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC899FC378]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L43:
       mov       ecx,17F
       mov       rdx,7FFC895D4000
       call      qword ptr [7FFC898B7798]
       mov       r8,rax
       mov       edx,r14d
       xor       ecx,ecx
       call      qword ptr [7FFC89DBC858]
       int       3
M01_L44:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FFC89DBC8E8]
       mov       rbp,rax
       mov       ecx,145
       mov       rdx,7FFC895D4000
       call      qword ptr [7FFC898B7798]
       mov       r8,rax
       mov       rdx,rbp
       mov       rcx,r14
       call      qword ptr [7FFC899FC378]
       mov       rcx,r14
       call      CORINFO_HELP_THROW
       int       3
M01_L45:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L20
M01_L46:
       mov       rdx,r9
       mov       r8,r10
       call      qword ptr [7FFC89C5F180]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L47:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0F88
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L20
M01_L48:
       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,217D0002C80
       mov       rbx,[rdx]
       jmp       near ptr M01_L20
M01_L49:
       mov       rdx,rbx
       mov       rcx,7FFC8A02C538
       call      qword ptr [7FFC8A0050C8]
       jmp       near ptr M01_L21
M01_L50:
       jmp       near ptr M01_L31
M01_L51:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898B5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC899FE160]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L22
M01_L52:
       mov       rcx,[rdi+20]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L23
M01_L53:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r12+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L24
M01_L54:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L55:
       mov       rcx,[rsi+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L56
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L56
       jmp       short M01_L57
M01_L56:
       mov       rcx,rsi
       mov       rdx,7FFC8A019C98
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L57:
       mov       rdx,[rcx+18]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M01_L58
       jmp       short M01_L59
M01_L58:
       mov       rdx,7FFC89DEFAB0
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rdx,rax
M01_L59:
       mov       rcx,rdx
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rbx,[rax]
       jmp       near ptr M01_L09
M01_L60:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       short M01_L61
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        short M01_L61
       jmp       short M01_L62
M01_L61:
       mov       rcx,rbx
       mov       rdx,7FFC8A019108
       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       rcx,rax
M01_L62:
       mov       rdx,rsi
       vzeroupper
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8A0050C8]
M01_L63:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2106
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
       mov       rax,[rdx+30]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M03_L02
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M03_L01
       cmp       rdx,[r8]
       je        short M03_L00
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       jne       short M03_L03
M03_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M03_L01:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M03_L02:
       call      qword ptr [7FFC89DB5890]
       int       3
M03_L03:
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8969D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       test      rdx,rdx
       je        short M04_L00
       mov       rax,[rdx]
       cmp       rax,rcx
       jne       short M04_L01
M04_L00:
       mov       rax,rdx
       pop       rbx
       pop       rsi
       ret
M04_L01:
       mov       r8,217D0000038
       mov       r8,[r8]
       add       r8,10
       rorx      r10,rax,20
       xor       r10,rcx
       mov       r9,9E3779B97F4A7C15
       imul      r10,r9
       mov       r9d,[r8]
       shrx      r10,r10,r9
       xor       r9d,r9d
M04_L02:
       lea       r11d,[r10+1]
       movsxd    r11,r11d
       lea       r11,[r11+r11*2]
       lea       r11,[r8+r11*8]
       mov       ebx,[r11]
       and       ebx,0FFFFFFFE
       cmp       [r11+8],rax
       jne       short M04_L03
       mov       rsi,rcx
       xor       rsi,[r11+10]
       cmp       rsi,1
       jbe       short M04_L04
M04_L03:
       test      ebx,ebx
       je        short M04_L05
       inc       r9d
       add       r10d,r9d
       and       r10d,[r8+4]
       cmp       r9d,8
       jl        short M04_L02
       jmp       short M04_L05
M04_L04:
       cmp       ebx,[r11]
       jne       short M04_L05
       cmp       esi,1
       je        near ptr M04_L00
M04_L05:
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89696340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
; Total bytes of code 156
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M05_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L00:
       call      qword ptr [7FFC89DB75E8]
       int       3
; Total bytes of code 44
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],2
       jle       short M06_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M06_L02
M06_L00:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M06_L01
       mov       rax,217D0000110
       mov       rax,[rax]
       test      rax,rax
       jne       short M06_L01
       mov       rax,217D00000F0
       mov       rax,[rax]
       test      rax,rax
       je        short M06_L03
M06_L01:
       add       rsp,28
       ret
M06_L02:
       mov       ecx,2
       call      qword ptr [7FFC89DB71E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M06_L00
M06_L03:
       add       rsp,28
       jmp       qword ptr [7FFC898B5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
; Total bytes of code 115
```
```assembly
; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,r8d
       lea       rcx,[rbx+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       test      esi,0DFFFFFC0
       jne       short M07_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC82D93550]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E1A8]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 87
```

