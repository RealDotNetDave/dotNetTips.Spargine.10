## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,237C9C01F90
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L15
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,237C9C01FA0
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CFC168]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L16
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L17
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L20
       mov       r12,[r13+8]
       mov       rcx,237C9C01F90
       cmp       r12,[rcx]
       jne       near ptr M00_L12
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L19
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89DE4240]
       vbroadcastss ymm1,dword ptr [7FFC89DE4260]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L21
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,237C9C01FA0
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D28D88
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A1D080]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        near ptr M00_L14
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
M00_L13:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L18
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L14:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L14
       jmp       near ptr M00_L10
M00_L15:
       mov       ecx,11
       call      qword ptr [7FFC898BC6F0]
       int       3
M00_L16:
       mov       rax,rbx
       jmp       near ptr M00_L11
M00_L17:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L18:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
       jmp       near ptr M00_L13
M00_L19:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L20:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L21
       jmp       near ptr M00_L05
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89CF9200
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CF9218
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1330
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L14
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CFC168]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L22
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L23
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L28
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,237C9C01F90
       cmp       rax,[rdx]
       jne       near ptr M01_L24
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L27
M01_L04:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L06
       vmovups   ymm0,[7FFC89DE3CA0]
       vbroadcastss ymm1,dword ptr [7FFC89DE3CC0]
       lea       rdx,[r8-20]
       xchg      ax,ax
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L29
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,237C9C01FA0
       cmp       rcx,[rdx]
       je        near ptr M01_L30
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D28D88
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L09:
       mov       rsi,[rsp+48]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A1D080]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L21
       xor       ebp,ebp
M01_L11:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L11
M01_L12:
       mov       rax,r14
M01_L13:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L14:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L15:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L16
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L34
M01_L16:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rbx,[rsi]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L35
       mov       edi,[rsi+8]
M01_L17:
       test      edi,edi
       je        near ptr M01_L40
       movsxd    rdx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L39
       mov       ebp,[rsi+8]
       cmp       dword ptr [rbx+4],18
       jne       near ptr M01_L38
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L38
       cmp       ebp,[rdi+8]
       ja        near ptr M01_L38
       mov       r8d,ebp
       movzx     ecx,word ptr [MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]]
       imul      r8,rcx
       lea       rdx,[rsi+10]
       lea       rcx,[rdi+10]
       test      dword ptr [rbx],1000000
       je        near ptr M01_L37
       cmp       r8,4000
       jbe       short M01_L18
       call      qword ptr [7FFC89C5F6D8]
       jmp       short M01_L19
M01_L18:
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L36
M01_L19:
       mov       rax,rdi
M01_L20:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L21:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L42
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L21
       jmp       near ptr M01_L12
M01_L22:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L23:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
M01_L24:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L26
M01_L25:
       mov       [rsp+60],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+40]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+60]
       mov       rcx,r10
       add       rcx,[rsp+38]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+60]
       add       r10,50
       mov       r8d,[rsp+5C]
M01_L26:
       dec       r8d
       mov       [rsp+5C],r8d
       test      r8d,r8d
       jne       near ptr M01_L25
       mov       rax,[rsp+38]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L03
M01_L27:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L28:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L29:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L29
       jmp       near ptr M01_L07
M01_L30:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CF9200
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L31:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CF9218
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L32:
       mov       rax,[rsp+48]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+48]
       jmp       near ptr M01_L10
M01_L33:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC895E0AC8
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L17
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L19
M01_L37:
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L19
M01_L38:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7960]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L19
M01_L39:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC895E0AD0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L19
M01_L40:
       mov       rax,2785ED07140
       jmp       near ptr M01_L20
M01_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CFCD50]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1741
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,237C9C00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8980FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A1D0B0]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D7EFD0]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D7EFE8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C5F6D8]
; Total bytes of code 49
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
       call      qword ptr [7FFC89C5F660]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,1B1D7401F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L26
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1B1D7400068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L28
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,1B1D7401FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L27
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D48CE0
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       xor       esi,esi
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L38
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D07720]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L29
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1B1D7400A08
       cmp       r13,[rcx]
       je        near ptr M00_L30
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L31
       mov       rdx,r12
       call      qword ptr [7FFC89D48810]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L35
       mov       r12,[r13+8]
       mov       rdx,1B1D7401F78
       cmp       r12,[rdx]
       je        near ptr M00_L33
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L13
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L15
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L39
M00_L08:
       test      rsi,rsi
       je        near ptr M00_L47
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L40
       mov       ebx,[rsi+8]
M00_L09:
       test      ebx,ebx
       je        near ptr M00_L46
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L45
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L44
       cmp       edi,[rsi+8]
       ja        near ptr M00_L44
       cmp       edi,[rbx+8]
       ja        near ptr M00_L44
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L43
       cmp       r8,4000
       ja        near ptr M00_L42
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L41
M00_L10:
       mov       rax,rbx
M00_L11:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       mov       rax,[rsp+40]
M00_L13:
       cmp       r10d,edi
       jae       near ptr M00_L48
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L32
M00_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L12
M00_L15:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L16:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L17
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L34
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D49520]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L17:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L19
       vmovups   ymm0,[7FFC89DF8700]
       lea       rax,[rdx-20]
M00_L18:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89DF8720]
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L18
       vmovd     eax,xmm0
M00_L19:
       cmp       rcx,rdx
       jb        near ptr M00_L36
M00_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L37
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D2FA50
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L21:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L23
       cmp       edi,r15d
       jl        short M00_L25
       xor       esi,esi
M00_L22:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L48
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L22
M00_L23:
       mov       rax,rbp
M00_L24:
       jmp       near ptr M00_L11
M00_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L48
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L48
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L25
       jmp       short M00_L23
M00_L26:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1B1D7401F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1B1D7401F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1B1D7401F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1B1D7401FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L28:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L29:
       mov       rax,rbx
       jmp       near ptr M00_L24
M00_L30:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L31:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L32:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L14
M00_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L16
M00_L34:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L35:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L36:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L36
       jmp       near ptr M00_L20
M00_L37:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L21
M00_L38:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L39:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L08
M00_L40:
       mov       rcx,rsi
       mov       r11,7FFC895F09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L41:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L10
M00_L42:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]
       jmp       near ptr M00_L10
M00_L43:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L44:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D06F88]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L10
M00_L45:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L46:
       mov       rax,1F26C3B7140
       jmp       near ptr M00_L11
M00_L47:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D0C318]
M00_L48:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2184
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,1B1D7400A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8981FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M02_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L04
       xor       esi,esi
M02_L01:
       test      rsi,rsi
       je        near ptr M02_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M02_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D07720]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M02_L24
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1B1D7400A08
       cmp       r13,[rcx]
       je        near ptr M02_L25
M02_L02:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M02_L03
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L26
       mov       rdx,r12
       call      qword ptr [7FFC89D48810]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M02_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M02_L29
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+38],rax
       mov       rdx,1B1D7401F78
       cmp       rax,[rdx]
       je        near ptr M02_L27
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       jmp       near ptr M02_L12
M02_L04:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L01
M02_L05:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L06
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L33
M02_L06:
       test      rsi,rsi
       je        near ptr M02_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L34
       mov       ebx,[rsi+8]
M02_L07:
       test      ebx,ebx
       je        near ptr M02_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M02_L38
       cmp       edi,[rsi+8]
       ja        near ptr M02_L38
       cmp       edi,[rbx+8]
       ja        near ptr M02_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M02_L37
       cmp       r8,4000
       ja        near ptr M02_L36
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M02_L35
M02_L08:
       mov       rax,rbx
M02_L09:
       vzeroupper
       add       rsp,0B8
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
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
M02_L11:
       movsxd    rdx,dword ptr [rsp+40]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rcx,[rsp+40]
       inc       ecx
       cmp       edi,ecx
       mov       rax,rcx
       jle       short M02_L13
M02_L12:
       mov       [rsp+40],rax
       imul      rdx,rax,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       r10,[rsp+38]
       cmp       [r10+18],rdx
       jne       short M02_L10
       jmp       short M02_L11
M02_L13:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M02_L14:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M02_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L28
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D49520]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M02_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M02_L17
       vmovups   ymm0,[7FFC89DF78C0]
       lea       rax,[rdx-20]
M02_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89DF78E0]
       add       rcx,20
       cmp       rcx,rax
       jbe       short M02_L16
       vmovd     eax,xmm0
M02_L17:
       cmp       rcx,rdx
       jb        near ptr M02_L30
M02_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M02_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D2FA50
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+30]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+30]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M02_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M02_L21
       cmp       edi,r15d
       jl        short M02_L23
       xor       esi,esi
M02_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M02_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M02_L20
M02_L21:
       mov       rax,rbp
M02_L22:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L23:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M02_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M02_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M02_L23
       jmp       short M02_L21
M02_L24:
       mov       rax,rbx
       jmp       short M02_L22
M02_L25:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M02_L02
M02_L26:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M02_L03
M02_L27:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M02_L14
M02_L28:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L15
M02_L29:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L15
M02_L30:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M02_L30
       jmp       near ptr M02_L18
M02_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M02_L19
M02_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M02_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L06
M02_L34:
       mov       rcx,rsi
       mov       r11,7FFC895F09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M02_L07
M02_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M02_L08
M02_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]
       jmp       near ptr M02_L08
M02_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L08
M02_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D06F88]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L08
M02_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M02_L08
M02_L40:
       mov       rax,1F26C3B7140
       jmp       near ptr M02_L09
M02_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D0C318]
M02_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1670
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M03_L01
       mov       rcx,1B1D7400A08
       cmp       rdi,[rcx]
       je        near ptr M03_L07
M03_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M03_L06
M03_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M03_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L12
       mov       rdi,[rsi+78]
       mov       rcx,1B1D7400A08
       cmp       rdi,[rcx]
       je        near ptr M03_L10
M03_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M03_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D48810]
       mov       rbp,rax
M03_L04:
       mov       rax,rbp
M03_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D33FF0
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L02
M03_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M03_L08
       jmp       short M03_L09
M03_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D34008
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M03_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M03_L01
M03_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L03
M03_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M03_L04
M03_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M03_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M05_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M05_L02
       cmp       rdx,[r8]
       jne       short M05_L03
M05_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M05_L01:
       call      qword ptr [7FFC89D85908]
       int       3
M05_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M05_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M05_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M06_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M06_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
M06_L00:
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       jne       short M06_L03
M06_L01:
       xor       edx,edx
M06_L02:
       mov       rax,rdx
       ret
M06_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       jmp       short M06_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,1B1D7401F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L06
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L07
       test      rbp,rbp
       je        near ptr M07_L07
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L07
       cmp       [rbx+8],r13d
       jl        near ptr M07_L07
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L13
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D49520]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rdx,7FFC89D34140
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L07:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L14
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L09
M07_L08:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L07
       jmp       near ptr M07_L03
M07_L09:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L08
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L11
       jmp       short M07_L12
M07_L11:
       mov       rdx,7FFC89D34140
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L12:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L04
M07_L13:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 563
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A2C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87918]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D87930]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C6ECA0]
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M11_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M11_L00:
       call      qword ptr [7FFC89D87558]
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
       jle       short M12_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M12_L03
M12_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M12_L02
M12_L01:
       mov       rcx,7FFC89DBB6E8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,1B1D7400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,1B1D74000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DBB6F0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D86C40]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DBB6EC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DBB6E8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DBB6F4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M12_L01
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
       jne       short M13_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M13_L00:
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
       je        near ptr M14_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M14_L04
       mov       rax,1B1D7400038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M14_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M14_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M14_L03
M14_L01:
       test      r9d,r9d
       je        short M14_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M14_L00
M14_L02:
       mov       rcx,7FFC89DCA51C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896A6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M14_L03:
       cmp       r9d,[r10]
       jne       short M14_L02
       cmp       r11d,1
       jne       short M14_L02
       mov       rcx,7FFC89DCA510
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DCA518
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DCA514
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A2DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M16_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M16_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M16_L02
       test      r8b,18
       je        short M16_L00
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M16_L05
M16_L00:
       test      r8b,4
       je        short M16_L01
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M16_L05
M16_L01:
       test      r8,r8
       je        short M16_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M16_L05
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       short M16_L05
M16_L02:
       cmp       r8,40
       ja        short M16_L06
M16_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        near ptr M16_L10
M16_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M16_L05:
       vzeroupper
       ret
M16_L06:
       cmp       r8,800
       ja        near ptr M16_L12
       cmp       r8,100
       jae       short M16_L09
M16_L07:
       mov       r9,r8
       shr       r9,6
M16_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M16_L08
       and       r8,3F
       cmp       r8,10
       ja        short M16_L03
       jmp       short M16_L04
M16_L09:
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
       jmp       short M16_L07
M16_L10:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M16_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M16_L04
M16_L11:
       cmp       rcx,rdx
       jne       short M16_L12
       cmp       [rdx],dl
       jmp       near ptr M16_L05
M16_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 329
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
       je        near ptr M17_L09
       test      rsi,rsi
       je        near ptr M17_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M17_L00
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
       jne       near ptr M17_L10
M17_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M17_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M17_L07
       sub       edi,eax
       js        near ptr M17_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M17_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M17_L06
       sub       ebp,eax
       js        near ptr M17_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M17_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M17_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M17_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M17_L16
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
M17_L01:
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
       jne       short M17_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M17_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M17_L15
M17_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M17_L04:
       cmp       r8,4000
       jbe       short M17_L05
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
M17_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M17_L02
       jmp       near ptr M17_L14
M17_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M17_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M17_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M17_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M17_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M17_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M17_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M17_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M17_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M17_L02
M17_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M17_L03
M17_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1EEAFC01F78
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L13
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,1EEAFC01F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE7828]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L14
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L15
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L20
       mov       r12,[r13+8]
       mov       rcx,1EEAFC01F78
       cmp       r12,[rcx]
       jne       near ptr M00_L16
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L19
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89DDBFC0]
       vbroadcastss ymm1,dword ptr [7FFC89DDBFE0]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L21
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,1EEAFC01F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        short M00_L12
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L12
       jmp       short M00_L10
M00_L13:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L14:
       mov       rax,rbx
       jmp       short M00_L11
M00_L15:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L16:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L18
M00_L17:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L18:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L17
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L19:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L20:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L21
       jmp       near ptr M00_L05
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89CE88D0
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CE88E8
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1314
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L14
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7828]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L20
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L21
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L26
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,1EEAFC01F78
       cmp       rax,[rdx]
       jne       near ptr M01_L22
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L25
M01_L04:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L06
       vmovups   ymm0,[7FFC89DDBA20]
       vbroadcastss ymm1,dword ptr [7FFC89DDBA40]
       lea       rdx,[r8-20]
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L27
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L30
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,1EEAFC01F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L09:
       mov       rsi,[rsp+48]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L19
       xor       ebp,ebp
M01_L11:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L11
M01_L12:
       mov       rax,r14
M01_L13:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L14:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L15
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L32
M01_L15:
       test      rsi,rsi
       je        near ptr M01_L40
       mov       rbx,[rsi]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L33
       mov       edi,[rsi+8]
M01_L16:
       test      edi,edi
       je        near ptr M01_L39
       movsxd    rdx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L38
       mov       ebp,[rsi+8]
       cmp       dword ptr [rbx+4],18
       jne       near ptr M01_L37
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L37
       cmp       ebp,[rdi+8]
       ja        near ptr M01_L37
       mov       r8d,ebp
       movzx     ecx,word ptr [MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]]
       imul      r8,rcx
       lea       rdx,[rsi+10]
       lea       rcx,[rdi+10]
       test      dword ptr [rbx],1000000
       je        near ptr M01_L36
       cmp       r8,4000
       ja        near ptr M01_L35
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L34
M01_L17:
       mov       rax,rdi
M01_L18:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L19:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L41
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L19
       jmp       near ptr M01_L12
M01_L20:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L21:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
M01_L22:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L24
M01_L23:
       mov       [rsp+60],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+40]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+60]
       mov       rcx,r10
       add       rcx,[rsp+38]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+60]
       add       r10,50
       mov       r8d,[rsp+5C]
M01_L24:
       dec       r8d
       mov       [rsp+5C],r8d
       test      r8d,r8d
       jne       near ptr M01_L23
       mov       rax,[rsp+38]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L03
M01_L25:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L26:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L27:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L27
       jmp       near ptr M01_L07
M01_L28:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L29
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE88D0
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE88E8
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rax,[rsp+48]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+48]
       jmp       near ptr M01_L10
M01_L31:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L32:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L15
M01_L33:
       mov       rcx,rsi
       mov       r11,7FFC895D0A18
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L16
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L35:
       call      qword ptr [7FFC89C4ECA0]
       jmp       near ptr M01_L17
M01_L36:
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L37:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC895D0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L39:
       mov       rax,22F44B37140
       jmp       near ptr M01_L18
M01_L40:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CEC420]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1732
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,1EEAFC00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC897FFFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A0C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67F78]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67F90]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C4ECA0]
; Total bytes of code 49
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
       call      qword ptr [7FFC89D67BB8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,1E4F5C01F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L25
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1E4F5C00068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L27
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,1E4F5C01FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L26
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D2C540
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M00_L02
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L37
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF73C0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L28
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1E4F5C00A08
       cmp       r13,[rcx]
       je        near ptr M00_L29
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,r12
       call      qword ptr [7FFC89D2C070]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L34
       mov       r12,[r13+8]
       mov       rdx,1E4F5C01F78
       cmp       r12,[rdx]
       je        near ptr M00_L32
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L12
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L14
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L38
M00_L07:
       test      rsi,rsi
       je        near ptr M00_L46
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L39
       mov       ebx,[rsi+8]
M00_L08:
       test      ebx,ebx
       je        near ptr M00_L45
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L44
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L43
       cmp       edi,[rsi+8]
       ja        near ptr M00_L43
       cmp       edi,[rbx+8]
       ja        near ptr M00_L43
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L42
       cmp       r8,4000
       ja        near ptr M00_L41
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L40
M00_L09:
       mov       rax,rbx
M00_L10:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L11:
       mov       rax,[rsp+40]
M00_L12:
       cmp       r10d,edi
       jae       near ptr M00_L47
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L31
M00_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L11
M00_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L15:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L16
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L33
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2CD80]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L16:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L18
       vmovups   ymm0,[7FFC89DEB0C0]
       vbroadcastss ymm1,dword ptr [7FFC89DEB0E0]
       lea       rax,[rdx-20]
M00_L17:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L17
       vmovd     eax,xmm0
M00_L18:
       cmp       rcx,rdx
       jb        near ptr M00_L35
M00_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L36
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D23350
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L20:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L22
       cmp       edi,r15d
       jl        short M00_L24
       xor       esi,esi
M00_L21:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L47
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896A57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L21
M00_L22:
       mov       rax,rbp
M00_L23:
       jmp       near ptr M00_L10
M00_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L47
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L47
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896A57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L24
       jmp       short M00_L22
M00_L25:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1E4F5C01F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E4F5C01F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1E4F5C01F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E4F5C01FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L28:
       mov       rax,rbx
       jmp       near ptr M00_L23
M00_L29:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L30:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L31:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L13
M00_L32:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L15
M00_L33:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L34:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L35:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L35
       jmp       near ptr M00_L19
M00_L36:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L20
M00_L37:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L38:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L07
M00_L39:
       mov       rcx,rsi
       mov       r11,7FFC895F09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L08
M00_L40:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L09
M00_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89D858A8]
       jmp       near ptr M00_L09
M00_L42:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L43:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6BE0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L09
M00_L44:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L09
M00_L45:
       mov       rax,2258ABE7140
       jmp       near ptr M00_L10
M00_L46:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CF7FA8]
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2166
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,1E4F5C00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8981FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M02_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
M02_L00:
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       jne       short M02_L03
M02_L01:
       xor       edx,edx
M02_L02:
       mov       rax,rdx
       ret
M02_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       jmp       short M02_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L15
       xor       esi,esi
M03_L01:
       test      rsi,rsi
       je        near ptr M03_L16
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF73C0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L25
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1E4F5C00A08
       cmp       r13,[rcx]
       je        near ptr M03_L26
M03_L02:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M03_L03
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L27
       mov       rdx,r12
       call      qword ptr [7FFC89D2C070]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L30
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,1E4F5C01F78
       cmp       rax,[rdx]
       je        near ptr M03_L28
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M03_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M03_L23
M03_L04:
       mov       edx,eax
       imul      rdx,50
       lea       r10,[rbx+rdx+10]
       mov       r8,[r10+28]
       vmovdqu   ymm0,ymmword ptr [r10]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r10+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r10+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],eax
       movsxd    rdx,eax
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rsp+0B0]
       inc       eax
       cmp       edi,eax
       jg        short M03_L04
M03_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L07
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L29
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2CD80]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L09
       vmovups   ymm0,[7FFC89DEA2C0]
       vbroadcastss ymm1,dword ptr [7FFC89DEA2E0]
       lea       rax,[rdx-20]
M03_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L08
       vmovd     eax,xmm0
M03_L09:
       cmp       rcx,rdx
       jb        near ptr M03_L31
M03_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D23350
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M03_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L13
       cmp       edi,r15d
       jl        near ptr M03_L24
       xor       esi,esi
M03_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896A57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L12
M03_L13:
       mov       rax,rbp
M03_L14:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L15:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L01
M03_L16:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L17
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L34
M03_L17:
       test      rsi,rsi
       je        near ptr M03_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L35
       mov       ebx,[rsi+8]
M03_L18:
       test      ebx,ebx
       je        near ptr M03_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L38
       cmp       edi,[rsi+8]
       ja        near ptr M03_L38
       cmp       edi,[rbx+8]
       ja        near ptr M03_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L37
       cmp       r8,4000
       jbe       short M03_L19
       mov       rcx,rax
       call      qword ptr [7FFC89D858A8]
       jmp       short M03_L20
M03_L19:
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L36
M03_L20:
       mov       rax,rbx
M03_L21:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jle       near ptr M03_L05
M03_L23:
       cmp       eax,edi
       jae       near ptr M03_L42
       mov       [rsp+0B0],eax
       mov       edx,eax
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       je        short M03_L22
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M03_L22
M03_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896A57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M03_L24
       jmp       near ptr M03_L13
M03_L25:
       mov       rax,rbx
       jmp       near ptr M03_L14
M03_L26:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L02
M03_L27:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L03
M03_L28:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M03_L06
M03_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L07
M03_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L07
M03_L31:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L31
       jmp       near ptr M03_L10
M03_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L11
M03_L33:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M03_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L17
M03_L35:
       mov       rcx,rsi
       mov       r11,7FFC895F09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L18
M03_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L20
M03_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L20
M03_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6BE0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L20
M03_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L20
M03_L40:
       mov       rax,2258ABE7140
       jmp       near ptr M03_L21
M03_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CF7FA8]
M03_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1818
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M04_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M04_L01
       mov       rcx,1E4F5C00A08
       cmp       rdi,[rcx]
       je        near ptr M04_L07
M04_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M04_L06
M04_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M04_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M04_L12
       mov       rdi,[rsi+78]
       mov       rcx,1E4F5C00A08
       cmp       rdi,[rcx]
       je        near ptr M04_L10
M04_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M04_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M04_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D2C070]
       mov       rbp,rax
M04_L04:
       mov       rax,rbp
M04_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M04_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D0B9C8
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M04_L02
M04_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M04_L08
       jmp       short M04_L09
M04_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D0B9E0
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M04_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M04_L01
M04_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M04_L03
M04_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
M04_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M06_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M06_L02
       cmp       rdx,[r8]
       jne       short M06_L03
M06_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M06_L01:
       call      qword ptr [7FFC89D85968]
       int       3
M06_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M06_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M06_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,1E4F5C01F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L06
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L07
       test      rbp,rbp
       je        near ptr M07_L07
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L07
       cmp       [rbx+8],r13d
       jl        near ptr M07_L07
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L13
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D2CD80]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rdx,7FFC89D0BB18
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L07:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L14
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L09
M07_L08:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L07
       jmp       near ptr M07_L03
M07_L09:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L08
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L11
       jmp       short M07_L12
M07_L11:
       mov       rdx,7FFC89D0BB18
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L12:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L04
M07_L13:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 563
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A2C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87F48]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D87F60]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89D858A8]
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M11_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M11_L00:
       call      qword ptr [7FFC89D87B88]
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
       jle       short M12_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M12_L03
M12_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M12_L02
M12_L01:
       mov       rcx,7FFC89DC4290
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,1E4F5C00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,1E4F5C000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DC4298
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D87288]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DC4294
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DC4290
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DC429C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M12_L01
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
       jne       short M13_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M13_L00:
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
       je        near ptr M14_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M14_L04
       mov       rax,1E4F5C00038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M14_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M14_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M14_L03
M14_L01:
       test      r9d,r9d
       je        short M14_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M14_L00
M14_L02:
       mov       rcx,7FFC89DD304C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896A6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M14_L03:
       cmp       r9d,[r10]
       jne       short M14_L02
       cmp       r11d,1
       jne       short M14_L02
       mov       rcx,7FFC89DD3040
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DD3048
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DD3044
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A2DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M16_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M16_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M16_L02
       test      r8b,18
       je        short M16_L00
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M16_L05
M16_L00:
       test      r8b,4
       je        short M16_L01
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M16_L05
M16_L01:
       test      r8,r8
       je        short M16_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M16_L05
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       short M16_L05
M16_L02:
       cmp       r8,40
       ja        short M16_L06
M16_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        near ptr M16_L10
M16_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M16_L05:
       vzeroupper
       ret
M16_L06:
       cmp       r8,800
       ja        near ptr M16_L12
       cmp       r8,100
       jae       short M16_L09
M16_L07:
       mov       r9,r8
       shr       r9,6
M16_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M16_L08
       and       r8,3F
       cmp       r8,10
       ja        short M16_L03
       jmp       short M16_L04
M16_L09:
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
       jmp       short M16_L07
M16_L10:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       near ptr M16_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M16_L04
M16_L11:
       cmp       rcx,rdx
       jne       short M16_L12
       cmp       [rdx],dl
       jmp       near ptr M16_L05
M16_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 329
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
       je        near ptr M17_L09
       test      rsi,rsi
       je        near ptr M17_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M17_L00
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
       jne       near ptr M17_L10
M17_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M17_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M17_L07
       sub       edi,eax
       js        near ptr M17_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M17_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M17_L06
       sub       ebp,eax
       js        near ptr M17_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M17_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M17_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M17_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M17_L16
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
M17_L01:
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
       jne       short M17_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M17_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M17_L15
M17_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M17_L04:
       cmp       r8,4000
       jbe       short M17_L05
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
M17_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M17_L02
       jmp       near ptr M17_L14
M17_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M17_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M17_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M17_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M17_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M17_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M17_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M17_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M17_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M17_L02
M17_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M17_L03
M17_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,24FA1C01F78
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L13
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,24FA1C01F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE77B0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L14
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L15
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L20
       mov       r12,[r13+8]
       mov       rcx,24FA1C01F78
       cmp       r12,[rcx]
       jne       near ptr M00_L16
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L19
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89DDB1E0]
       vbroadcastss ymm1,dword ptr [7FFC89DDB200]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L21
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,24FA1C01F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10958
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        short M00_L12
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L12
       jmp       short M00_L10
M00_L13:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L14:
       mov       rax,rbx
       jmp       short M00_L11
M00_L15:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L16:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L18
M00_L17:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L18:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L17
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L19:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L20:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L21
       jmp       near ptr M00_L05
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89CE8858
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CE8870
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1314
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L14
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE77B0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L20
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rax,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       [rsp+60],rax
       mov       rcx,rax
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+48],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+48]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+48]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L21
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rax,[rsp+60]
       cmp       [rsi],rax
       jne       near ptr M01_L26
       mov       rcx,rsi
       mov       r8,[rcx+8]
       mov       [rsp+38],r8
       mov       rdx,24FA1C01F78
       cmp       r8,[rdx]
       jne       near ptr M01_L22
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L25
M01_L04:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L06
       vmovups   ymm0,[7FFC89DDAC40]
       vbroadcastss ymm1,dword ptr [7FFC89DDAC60]
       lea       rdx,[r8-20]
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L27
M01_L07:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L30
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,24FA1C01F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10958
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L09:
       mov       rsi,[rsp+40]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L19
       xor       ebp,ebp
M01_L11:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L11
M01_L12:
       mov       rax,r14
M01_L13:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L14:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L15
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L32
M01_L15:
       test      rsi,rsi
       je        near ptr M01_L40
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       ebx,[rsi+8]
M01_L16:
       test      ebx,ebx
       je        near ptr M01_L39
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L37
       cmp       edi,[rsi+8]
       ja        near ptr M01_L37
       cmp       edi,[rbx+8]
       ja        near ptr M01_L37
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L36
       cmp       r8,4000
       ja        near ptr M01_L35
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L34
M01_L17:
       mov       rax,rbx
M01_L18:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L19:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L41
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L19
       jmp       near ptr M01_L12
M01_L20:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L21:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
M01_L22:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L24
M01_L23:
       mov       [rsp+58],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+38]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+58]
       mov       rcx,r10
       add       rcx,[rsp+30]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+58]
       add       r10,50
       mov       r8d,[rsp+54]
M01_L24:
       dec       r8d
       mov       [rsp+54],r8d
       test      r8d,r8d
       jne       near ptr M01_L23
       mov       rax,[rsp+30]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L03
M01_L25:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L26:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+20]
       jmp       near ptr M01_L04
M01_L27:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L27
       jmp       near ptr M01_L07
M01_L28:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L29
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE8858
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE8870
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rax,[rsp+40]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+40]
       jmp       near ptr M01_L10
M01_L31:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L32:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L15
M01_L33:
       mov       rcx,rsi
       mov       r11,7FFC895D0A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C4EC88]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE6FE8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L39:
       mov       rax,29036D67140
       jmp       near ptr M01_L18
M01_L40:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CEC3A8]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1736
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,24FA1C00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC897FFFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A0C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67EE8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67F00]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C4EC88]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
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
       call      qword ptr [7FFC89D67BA0]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,24B50401F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L25
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,24B50400068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L27
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,24B50401FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L26
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D49428
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M00_L02
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L37
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D077E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L28
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,24B50400A08
       cmp       r13,[rcx]
       je        near ptr M00_L29
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L30
       mov       rdx,r12
       call      qword ptr [7FFC89D48F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L34
       mov       r12,[r13+8]
       mov       rdx,24B50401F78
       cmp       r12,[rdx]
       je        near ptr M00_L32
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L12
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L14
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L38
M00_L07:
       test      rsi,rsi
       je        near ptr M00_L46
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L39
       mov       ebx,[rsi+8]
M00_L08:
       test      ebx,ebx
       je        near ptr M00_L45
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L44
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L43
       cmp       edi,[rsi+8]
       ja        near ptr M00_L43
       cmp       edi,[rbx+8]
       ja        near ptr M00_L43
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L42
       cmp       r8,4000
       ja        near ptr M00_L41
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L40
M00_L09:
       mov       rax,rbx
M00_L10:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L11:
       mov       rax,[rsp+40]
M00_L12:
       cmp       r10d,edi
       jae       near ptr M00_L47
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L31
M00_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L11
M00_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L15:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L16
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L33
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D49C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L16:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L18
       vmovups   ymm0,[7FFC89DFC020]
       vbroadcastss ymm1,dword ptr [7FFC89DFC040]
       lea       rax,[rdx-20]
M00_L17:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L17
       vmovd     eax,xmm0
M00_L18:
       cmp       rcx,rdx
       jb        near ptr M00_L35
M00_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L36
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L20:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L22
       cmp       edi,r15d
       jl        short M00_L24
       xor       esi,esi
M00_L21:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L47
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L21
M00_L22:
       mov       rax,rbp
M00_L23:
       jmp       near ptr M00_L10
M00_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L47
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L47
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L24
       jmp       short M00_L22
M00_L25:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,24B50401F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,24B50401F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L26:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,24B50401F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,24B50401FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L27:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L28:
       mov       rax,rbx
       jmp       near ptr M00_L23
M00_L29:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L30:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L31:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L13
M00_L32:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L15
M00_L33:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L34:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L35:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L35
       jmp       near ptr M00_L19
M00_L36:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L20
M00_L37:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L38:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L07
M00_L39:
       mov       rcx,rsi
       mov       r11,7FFC895F09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L08
M00_L40:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L09
M00_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L42:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L43:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L09
M00_L44:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L09
M00_L45:
       mov       rax,28BE54A7140
       jmp       near ptr M00_L10
M00_L46:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D0C3D8]
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2164
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,24B50400A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8981FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M02_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
M02_L00:
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       jne       short M02_L03
M02_L01:
       xor       edx,edx
M02_L02:
       mov       rax,rdx
       ret
M02_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       jmp       short M02_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L23
       xor       esi,esi
M03_L01:
       test      rsi,rsi
       je        near ptr M03_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D077E0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L24
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,24B50400A08
       cmp       r13,[rcx]
       je        near ptr M03_L25
M03_L02:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M03_L03
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L26
       mov       rdx,r12
       call      qword ptr [7FFC89D48F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L29
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,24B50401F78
       cmp       rax,[rdx]
       je        near ptr M03_L27
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M03_L21
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M03_L21
M03_L04:
       mov       edx,eax
       imul      rdx,50
       lea       r10,[rbx+rdx+10]
       mov       r8,[r10+28]
       vmovdqu   ymm0,ymmword ptr [r10]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r10+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r10+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],eax
       movsxd    rdx,eax
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rsp+0B0]
       inc       eax
       cmp       edi,eax
       jg        short M03_L04
M03_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L07
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L28
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D49C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L09
       vmovups   ymm0,[7FFC89DFB220]
       vbroadcastss ymm1,dword ptr [7FFC89DFB240]
       lea       rax,[rdx-20]
M03_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L08
       vmovd     eax,xmm0
M03_L09:
       cmp       rcx,rdx
       jb        near ptr M03_L30
M03_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M03_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L13
       cmp       edi,r15d
       jl        near ptr M03_L22
       xor       esi,esi
M03_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L12
M03_L13:
       mov       rax,rbp
M03_L14:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L15:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L16
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L33
M03_L16:
       test      rsi,rsi
       je        near ptr M03_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L34
       mov       ebx,[rsi+8]
M03_L17:
       test      ebx,ebx
       je        near ptr M03_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L38
       cmp       edi,[rsi+8]
       ja        near ptr M03_L38
       cmp       edi,[rbx+8]
       ja        near ptr M03_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L37
       cmp       r8,4000
       ja        near ptr M03_L36
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L35
M03_L18:
       mov       rax,rbx
M03_L19:
       vzeroupper
       add       rsp,0B8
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
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jle       near ptr M03_L05
M03_L21:
       cmp       eax,edi
       jae       near ptr M03_L42
       mov       [rsp+0B0],eax
       mov       edx,eax
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       je        short M03_L20
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M03_L20
M03_L22:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M03_L22
       jmp       near ptr M03_L13
M03_L23:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L01
M03_L24:
       mov       rax,rbx
       jmp       near ptr M03_L14
M03_L25:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L02
M03_L26:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L03
M03_L27:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M03_L06
M03_L28:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L07
M03_L29:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L07
M03_L30:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L30
       jmp       near ptr M03_L10
M03_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L11
M03_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M03_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L16
M03_L34:
       mov       rcx,rsi
       mov       r11,7FFC895F09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L17
M03_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L18
M03_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L18
M03_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L18
M03_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L18
M03_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L18
M03_L40:
       mov       rax,28BE54A7140
       jmp       near ptr M03_L19
M03_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D0C3D8]
M03_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1823
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M04_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M04_L01
       mov       rcx,24B50400A08
       cmp       rdi,[rcx]
       je        near ptr M04_L07
M04_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M04_L06
M04_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M04_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M04_L12
       mov       rdi,[rsi+78]
       mov       rcx,24B50400A08
       cmp       rdi,[rcx]
       je        near ptr M04_L10
M04_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M04_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M04_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D48F58]
       mov       rbp,rax
M04_L04:
       mov       rax,rbp
M04_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M04_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D34550
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M04_L02
M04_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M04_L08
       jmp       short M04_L09
M04_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D34568
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M04_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M04_L01
M04_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M04_L03
M04_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
M04_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M06_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M06_L02
       cmp       rdx,[r8]
       jne       short M06_L03
M06_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M06_L01:
       call      qword ptr [7FFC89D858F0]
       int       3
M06_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M06_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M06_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,24B50401F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L06
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L07
       test      rbp,rbp
       je        near ptr M07_L07
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L07
       cmp       [rbx+8],r13d
       jl        near ptr M07_L07
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L13
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D49C68]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rdx,7FFC89D346A0
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L07:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L14
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L09
M07_L08:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L07
       jmp       near ptr M07_L03
M07_L09:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L08
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L11
       jmp       short M07_L12
M07_L11:
       mov       rdx,7FFC89D346A0
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L12:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L04
M07_L13:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 563
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A2C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87F30]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D87F48]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M11_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M11_L00:
       call      qword ptr [7FFC89D87BE8]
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
       jle       short M12_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M12_L03
M12_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M12_L02
M12_L01:
       mov       rcx,7FFC89DC3858
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,24B50400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,24B504000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DC3860
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D87270]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DC385C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DC3858
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DC3864
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M12_L01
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
       jne       short M13_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M13_L00:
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
       je        near ptr M14_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M14_L04
       mov       rax,24B50400038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M14_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M14_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M14_L03
M14_L01:
       test      r9d,r9d
       je        short M14_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M14_L00
M14_L02:
       mov       rcx,7FFC89DD25BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896A6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M14_L03:
       cmp       r9d,[r10]
       jne       short M14_L02
       cmp       r11d,1
       jne       short M14_L02
       mov       rcx,7FFC89DD25B0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DD25B8
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DD25B4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A2DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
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
       je        short M16_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M16_L06
M16_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFCE92B06F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L04
M16_L01:
       cmp       rdi,4000
       ja        short M16_L00
M16_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L05
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M16_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L01
M16_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L03
M16_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M16_L07
       call      CORINFO_HELP_POLL_GC
M16_L07:
       cmp       rdi,4000
       ja        short M16_L06
       jmp       short M16_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M17_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M17_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M17_L02
       test      r8b,18
       je        short M17_L00
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M17_L05
M17_L00:
       test      r8b,4
       je        short M17_L01
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M17_L05
M17_L01:
       test      r8,r8
       je        short M17_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M17_L05
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       short M17_L05
M17_L02:
       cmp       r8,40
       ja        short M17_L06
M17_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M17_L09
M17_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M17_L05:
       vzeroupper
       ret
M17_L06:
       cmp       r8,800
       ja        near ptr M17_L12
       cmp       r8,100
       jae       short M17_L10
M17_L07:
       mov       r9,r8
       shr       r9,6
M17_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M17_L08
       and       r8,3F
       cmp       r8,10
       ja        short M17_L03
       jmp       short M17_L04
M17_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M17_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M17_L04
M17_L10:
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
       jmp       short M17_L07
M17_L11:
       cmp       rcx,rdx
       jne       short M17_L12
       cmp       [rdx],dl
       jmp       near ptr M17_L05
M17_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M18_L09
       test      rsi,rsi
       je        near ptr M18_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L00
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
       jne       near ptr M18_L10
M18_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M18_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M18_L07
       sub       edi,eax
       js        near ptr M18_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M18_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M18_L06
       sub       ebp,eax
       js        near ptr M18_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M18_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M18_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M18_L16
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
M18_L01:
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
       jne       short M18_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M18_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M18_L15
M18_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M18_L04:
       cmp       r8,4000
       jbe       short M18_L05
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
M18_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M18_L02
       jmp       near ptr M18_L14
M18_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M18_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L02
M18_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L03
M18_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,2500A801F78
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L14
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,2500A801F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D073C0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L15
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L16
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L21
       mov       r12,[r13+8]
       mov       rcx,2500A801F78
       cmp       r12,[rcx]
       jne       near ptr M00_L17
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L20
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89E0AEE0]
       vbroadcastss ymm1,dword ptr [7FFC89E0AF00]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L12
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,2500A801F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D330A0
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        short M00_L13
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896B57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L12
       jmp       near ptr M00_L05
M00_L13:
       mov       ecx,edi
       imul      rdx,rcx,50
       add       rdx,r14
       cmp       [rdx],dl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       r13d,[r12+rcx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       ecx,r13d
       imul      rcx,50
       lea       r8,[rbx+rcx+10]
       cmp       [r8],r8b
       mov       rcx,rdx
       mov       rdx,r8
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896B57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L13
       jmp       short M00_L10
M00_L14:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L15:
       mov       rax,rbx
       jmp       near ptr M00_L11
M00_L16:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L17:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L19
M00_L18:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896B57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L19:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L18
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L20:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89D08480
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D08498
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1325
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L14
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D073C0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L22
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L23
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L28
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,2500A801F78
       cmp       rax,[rdx]
       jne       near ptr M01_L24
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L27
M01_L04:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L06
       vmovups   ymm0,[7FFC89E0A940]
       vbroadcastss ymm1,dword ptr [7FFC89E0A960]
       lea       rdx,[r8-20]
       xchg      ax,ax
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L29
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,2500A801F88
       cmp       rcx,[rdx]
       je        near ptr M01_L30
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D330A0
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L09:
       mov       rsi,[rsp+48]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L21
       xor       ebp,ebp
M01_L11:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896B57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L11
M01_L12:
       mov       rax,r14
M01_L13:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L14:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L15:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L16
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L34
M01_L16:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rbx,[rsi]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L35
       mov       edi,[rsi+8]
M01_L17:
       test      edi,edi
       je        near ptr M01_L40
       movsxd    rdx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L39
       mov       ebp,[rsi+8]
       cmp       dword ptr [rbx+4],18
       jne       near ptr M01_L38
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L38
       cmp       ebp,[rdi+8]
       ja        near ptr M01_L38
       mov       r8d,ebp
       movzx     ecx,word ptr [MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]]
       imul      r8,rcx
       lea       rdx,[rsi+10]
       lea       rcx,[rdi+10]
       test      dword ptr [rbx],1000000
       je        near ptr M01_L37
       cmp       r8,4000
       jbe       short M01_L18
       call      qword ptr [7FFC89D0C210]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M01_L19
M01_L18:
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L36
M01_L19:
       mov       rax,rdi
M01_L20:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L21:
       mov       ecx,ebp
       imul      rdx,rcx,50
       add       rdx,r15
       cmp       [rdx],dl
       cmp       ebp,edi
       jae       near ptr M01_L42
       mov       r12d,[rsi+rcx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       ecx,r12d
       imul      rcx,50
       lea       r8,[rbx+rcx+10]
       cmp       [r8],r8b
       mov       rcx,rdx
       mov       rdx,r8
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896B57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L21
       jmp       near ptr M01_L12
M01_L22:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L23:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
M01_L24:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L26
M01_L25:
       mov       [rsp+60],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+40]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+60]
       mov       rcx,r10
       add       rcx,[rsp+38]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      qword ptr [7FFC896B57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+60]
       add       r10,50
       mov       r8d,[rsp+5C]
M01_L26:
       dec       r8d
       mov       [rsp+5C],r8d
       test      r8d,r8d
       jne       near ptr M01_L25
       mov       rax,[rsp+38]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L03
M01_L27:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L28:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L29:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L29
       jmp       near ptr M01_L07
M01_L30:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D08480
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L31:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D08498
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L32:
       mov       rax,[rsp+48]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+48]
       jmp       near ptr M01_L10
M01_L33:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L17
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L19
M01_L37:
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L19
M01_L38:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D06BC8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L19
M01_L39:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC89600A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L19
M01_L40:
       mov       rax,2909F5D7140
       jmp       near ptr M01_L20
M01_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D07FA8]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1746
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,2500A800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8982FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A3C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87F60]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D87F78]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89D0C210]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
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
       call      qword ptr [7FFC89D87C18]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,1BDD9801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1BDD9800068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L29
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,1BDD9801FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D49428
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       xor       esi,esi
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L38
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D177E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L30
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1BDD9800A08
       cmp       r13,[rcx]
       je        near ptr M00_L31
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L32
       mov       rdx,r12
       call      qword ptr [7FFC89D48F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L36
       mov       r12,[r13+8]
       mov       rdx,1BDD9801F78
       cmp       r12,[rdx]
       je        near ptr M00_L34
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L13
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L15
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L02
       nop       dword ptr [rax+rax]
M00_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L39
M00_L08:
       test      rsi,rsi
       je        near ptr M00_L47
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L40
       mov       ebx,[rsi+8]
M00_L09:
       test      ebx,ebx
       je        near ptr M00_L46
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L45
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L44
       cmp       edi,[rsi+8]
       ja        near ptr M00_L44
       cmp       edi,[rbx+8]
       ja        near ptr M00_L44
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L43
       cmp       r8,4000
       ja        near ptr M00_L42
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L41
M00_L10:
       mov       rax,rbx
M00_L11:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       mov       rax,[rsp+40]
M00_L13:
       cmp       r10d,edi
       jae       near ptr M00_L48
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L33
M00_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L12
M00_L15:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L16:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L17
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L35
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D49C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L17:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L19
       vmovups   ymm0,[7FFC89E0C0C0]
       vbroadcastss ymm1,dword ptr [7FFC89E0C0E0]
       lea       rax,[rdx-20]
M00_L18:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L18
       vmovd     eax,xmm0
M00_L19:
       cmp       rcx,rdx
       jb        near ptr M00_L25
M00_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L37
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L21:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L23
       cmp       edi,r15d
       jl        short M00_L26
       xor       esi,esi
M00_L22:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L48
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L22
M00_L23:
       mov       rax,rbp
M00_L24:
       jmp       near ptr M00_L11
M00_L25:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L25
       jmp       near ptr M00_L20
M00_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L48
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L48
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L26
       jmp       short M00_L23
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1BDD9801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1BDD9801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1BDD9801F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1BDD9801FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L24
M00_L31:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A3C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L32:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L33:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L14
M00_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L16
M00_L35:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L36:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L37:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L21
M00_L38:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L39:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L08
M00_L40:
       mov       rcx,rsi
       mov       r11,7FFC896009C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L41:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L10
M00_L42:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L43:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L44:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L10
M00_L45:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC896009D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L46:
       mov       rax,1FE6E807140
       jmp       near ptr M00_L11
M00_L47:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D1C3D8]
M00_L48:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2180
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,1BDD9800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8982FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M02_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L17
       xor       esi,esi
M02_L01:
       test      rsi,rsi
       je        near ptr M02_L18
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M02_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D177E0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M02_L25
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1BDD9800A08
       cmp       r13,[rcx]
       je        near ptr M02_L26
M02_L02:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M02_L03
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L27
       mov       rdx,r12
       call      qword ptr [7FFC89D48F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M02_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M02_L31
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,1BDD9801F78
       cmp       rax,[rdx]
       je        near ptr M02_L29
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M02_L23
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M02_L23
M02_L04:
       mov       edx,eax
       imul      rdx,50
       lea       r10,[rbx+rdx+10]
       mov       r8,[r10+28]
       vmovdqu   ymm0,ymmword ptr [r10]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r10+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r10+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],eax
       movsxd    rdx,eax
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rsp+0B0]
       inc       eax
       cmp       edi,eax
       jg        short M02_L04
M02_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M02_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M02_L07
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L30
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D49C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M02_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M02_L09
       vmovups   ymm0,[7FFC89E0B2A0]
       vbroadcastss ymm1,dword ptr [7FFC89E0B2C0]
       lea       rax,[rdx-20]
M02_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M02_L08
       vmovd     eax,xmm0
M02_L09:
       cmp       rcx,rdx
       jb        near ptr M02_L15
M02_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M02_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M02_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M02_L13
       cmp       edi,r15d
       jl        short M02_L16
       xor       esi,esi
M02_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M02_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M02_L12
M02_L13:
       mov       rax,rbp
M02_L14:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L15:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M02_L15
       jmp       near ptr M02_L10
M02_L16:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M02_L43
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M02_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M02_L16
       jmp       short M02_L13
M02_L17:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L01
M02_L18:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L19
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L34
M02_L19:
       test      rsi,rsi
       je        near ptr M02_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L35
       mov       ebx,[rsi+8]
M02_L20:
       test      ebx,ebx
       je        near ptr M02_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L40
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M02_L39
       cmp       edi,[rsi+8]
       ja        near ptr M02_L39
       cmp       edi,[rbx+8]
       ja        near ptr M02_L39
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M02_L38
       cmp       r8,4000
       ja        near ptr M02_L37
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M02_L36
M02_L21:
       mov       rax,rbx
M02_L22:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L23:
       cmp       eax,edi
       jae       near ptr M02_L43
       mov       [rsp+0B0],eax
       mov       edx,eax
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M02_L28
M02_L24:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        short M02_L23
       jmp       near ptr M02_L05
M02_L25:
       mov       rax,rbx
       jmp       near ptr M02_L14
M02_L26:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A3C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M02_L02
M02_L27:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M02_L03
M02_L28:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M02_L24
M02_L29:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M02_L06
M02_L30:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L07
M02_L31:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L07
M02_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M02_L11
M02_L33:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M02_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L19
M02_L35:
       mov       rcx,rsi
       mov       r11,7FFC896009B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M02_L20
M02_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M02_L21
M02_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L21
M02_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L21
M02_L39:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L21
M02_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC896009C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M02_L21
M02_L41:
       mov       rax,1FE6E807140
       jmp       near ptr M02_L22
M02_L42:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D1C3D8]
M02_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1821
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M03_L01
       mov       rcx,1BDD9800A08
       cmp       rdi,[rcx]
       je        near ptr M03_L07
M03_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M03_L06
M03_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M03_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L12
       mov       rdi,[rsi+78]
       mov       rcx,1BDD9800A08
       cmp       rdi,[rcx]
       je        near ptr M03_L10
M03_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M03_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D48F58]
       mov       rbp,rax
M03_L04:
       mov       rax,rbp
M03_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D53FF0
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L02
M03_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A3C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M03_L08
       jmp       short M03_L09
M03_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D54008
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M03_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M03_L01
M03_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A3C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L03
M03_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M03_L04
M03_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M03_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M05_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M05_L02
       cmp       rdx,[r8]
       jne       short M05_L03
M05_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M05_L01:
       call      qword ptr [7FFC89D958F0]
       int       3
M05_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M05_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M05_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M06_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M06_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
M06_L00:
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       jne       short M06_L03
M06_L01:
       xor       edx,edx
M06_L02:
       mov       rax,rdx
       ret
M06_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       jmp       short M06_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,1BDD9801F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L06
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L07
       test      rbp,rbp
       je        near ptr M07_L07
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L07
       cmp       [rbx+8],r13d
       jl        near ptr M07_L07
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L13
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D49C68]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rdx,7FFC89D54140
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L07:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L14
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L09
M07_L08:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L07
       jmp       near ptr M07_L03
M07_L09:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L08
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L11
       jmp       short M07_L12
M07_L11:
       mov       rdx,7FFC89D54140
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L12:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L04
M07_L13:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 563
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A3C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D97F30]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97F48]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M11_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M11_L00:
       call      qword ptr [7FFC89D97BE8]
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
       jle       short M12_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M12_L03
M12_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M12_L02
M12_L01:
       mov       rcx,7FFC89DD3858
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,1BDD9800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,1BDD98000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DD3860
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D97270]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DD385C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DD3858
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DD3864
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M12_L01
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
       jne       short M13_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M13_L00:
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
       je        near ptr M14_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M14_L04
       mov       rax,1BDD9800038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M14_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M14_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M14_L03
M14_L01:
       test      r9d,r9d
       je        short M14_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M14_L00
M14_L02:
       mov       rcx,7FFC89DF25BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896B6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M14_L03:
       cmp       r9d,[r10]
       jne       short M14_L02
       cmp       r11d,1
       jne       short M14_L02
       mov       rcx,7FFC89DF25B0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DF25B8
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DF25B4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A3DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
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
       je        short M16_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M16_L06
M16_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFCE92B06F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L04
M16_L01:
       cmp       rdi,4000
       ja        short M16_L00
M16_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L05
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M16_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L01
M16_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L03
M16_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M16_L07
       call      CORINFO_HELP_POLL_GC
M16_L07:
       cmp       rdi,4000
       ja        short M16_L06
       jmp       short M16_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M17_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M17_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M17_L02
       test      r8b,18
       jne       short M17_L01
       test      r8b,4
       je        short M17_L00
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M17_L05
M17_L00:
       test      r8,r8
       je        short M17_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M17_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M17_L05
M17_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M17_L05
M17_L02:
       cmp       r8,40
       ja        short M17_L06
M17_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M17_L09
M17_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M17_L05:
       vzeroupper
       ret
M17_L06:
       cmp       r8,800
       ja        near ptr M17_L12
       cmp       r8,100
       jae       short M17_L10
M17_L07:
       mov       r9,r8
       shr       r9,6
M17_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M17_L08
       and       r8,3F
       cmp       r8,10
       ja        short M17_L03
       jmp       short M17_L04
M17_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M17_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M17_L04
M17_L10:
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
       jmp       short M17_L07
M17_L11:
       cmp       rcx,rdx
       jne       short M17_L12
       cmp       [rdx],dl
       jmp       near ptr M17_L05
M17_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896B66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M18_L09
       test      rsi,rsi
       je        near ptr M18_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L00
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
       jne       near ptr M18_L10
M18_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M18_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M18_L07
       sub       edi,eax
       js        near ptr M18_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M18_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M18_L06
       sub       ebp,eax
       js        near ptr M18_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M18_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M18_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M18_L16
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
M18_L01:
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
       jne       short M18_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M18_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M18_L15
M18_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M18_L04:
       cmp       r8,4000
       jbe       short M18_L05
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
M18_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M18_L02
       jmp       near ptr M18_L14
M18_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M18_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L02
M18_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L03
M18_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,24A4EC01F50
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L14
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,24A4EC01F60
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89C8FBA0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L15
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L16
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L21
       mov       r12,[r13+8]
       mov       rcx,24A4EC01F50
       cmp       r12,[rcx]
       jne       near ptr M00_L17
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L20
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC8976A300]
       vbroadcastss ymm1,dword ptr [7FFC8976A320]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L12
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,24A4EC01F60
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CFA710
       call      qword ptr [7FFC896C5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A4C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        short M00_L13
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L12
       jmp       near ptr M00_L05
M00_L13:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L13
       jmp       short M00_L10
M00_L14:
       mov       ecx,11
       call      qword ptr [7FFC898E7E58]
       int       3
M00_L15:
       mov       rax,rbx
       jmp       near ptr M00_L11
M00_L16:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L17:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L19
M00_L18:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L19:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L18
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L20:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89D00C60
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D00C78
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1318
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L14
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89C8FBA0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L22
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L23
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L28
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,24A4EC01F50
       cmp       rax,[rdx]
       jne       near ptr M01_L24
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L27
M01_L04:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L06
       vmovups   ymm0,[7FFC89769AA0]
       vbroadcastss ymm1,dword ptr [7FFC89769AC0]
       lea       rdx,[r8-20]
       xchg      ax,ax
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L20
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,24A4EC01F60
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CFA710
       call      qword ptr [7FFC896C5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L09:
       mov       rsi,[rsp+48]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A4C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L21
       xor       ebp,ebp
M01_L11:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L11
M01_L12:
       mov       rax,r14
M01_L13:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L14:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L15:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L16
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L33
M01_L16:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rbx,[rsi]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L34
       mov       edi,[rsi+8]
M01_L17:
       test      edi,edi
       je        near ptr M01_L40
       movsxd    rdx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L39
       mov       ebp,[rsi+8]
       cmp       dword ptr [rbx+4],18
       jne       near ptr M01_L38
       cmp       ebp,[rsi+8]
       ja        near ptr M01_L38
       cmp       ebp,[rdi+8]
       ja        near ptr M01_L38
       mov       r8d,ebp
       movzx     ecx,word ptr [MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]]
       imul      r8,rcx
       lea       rdx,[rsi+10]
       lea       rcx,[rdi+10]
       test      dword ptr [rbx],1000000
       je        near ptr M01_L37
       cmp       r8,4000
       ja        near ptr M01_L36
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L35
M01_L18:
       mov       rax,rdi
M01_L19:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L20:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L20
       jmp       near ptr M01_L07
M01_L21:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L42
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L21
       jmp       near ptr M01_L12
M01_L22:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L23:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
M01_L24:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L26
M01_L25:
       mov       [rsp+60],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+40]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+60]
       mov       rcx,r10
       add       rcx,[rsp+38]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+60]
       add       r10,50
       mov       r8d,[rsp+5C]
M01_L26:
       dec       r8d
       mov       [rsp+5C],r8d
       test      r8d,r8d
       jne       near ptr M01_L25
       mov       rax,[rsp+38]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L03
M01_L27:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L28:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L29:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L30
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D00C60
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D00C78
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L31:
       mov       rax,[rsp+48]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+48]
       jmp       near ptr M01_L10
M01_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      qword ptr [7FFC8983F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC89610958
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       call      qword ptr [7FFC89D049F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L37:
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L38:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C8F318]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC89610960
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,28AE3BB7140
       jmp       near ptr M01_L19
M01_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D04798]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1747
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,24A4EC00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8983FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A4C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D85278]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D85290]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89D049F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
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
       call      qword ptr [7FFC89D85218]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,19535801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L26
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,19535800068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L28
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,19535801FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L27
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D19428
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M00_L02
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L36
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L29
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,19535800A08
       cmp       r13,[rcx]
       je        near ptr M00_L30
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L31
       mov       rdx,r12
       call      qword ptr [7FFC89D18F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L34
       mov       r12,[r13+8]
       mov       rdx,19535801F78
       cmp       r12,[rdx]
       je        near ptr M00_L23
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L12
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L14
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L37
M00_L07:
       test      rsi,rsi
       je        near ptr M00_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L38
       mov       ebx,[rsi+8]
M00_L08:
       test      ebx,ebx
       je        near ptr M00_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L43
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L42
       cmp       edi,[rsi+8]
       ja        near ptr M00_L42
       cmp       edi,[rbx+8]
       ja        near ptr M00_L42
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L41
       cmp       r8,4000
       ja        near ptr M00_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L39
M00_L09:
       mov       rax,rbx
M00_L10:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L11:
       mov       rax,[rsp+40]
M00_L12:
       cmp       r10d,edi
       jae       near ptr M00_L46
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L32
M00_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L11
M00_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L33
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D19C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L17
       vmovups   ymm0,[7FFC89DDC1E0]
       vbroadcastss ymm1,dword ptr [7FFC89DDC200]
       lea       rax,[rdx-20]
M00_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L16
       vmovd     eax,xmm0
M00_L17:
       cmp       rcx,rdx
       jb        near ptr M00_L24
M00_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L35
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L21
       cmp       edi,r15d
       jl        short M00_L25
       xor       esi,esi
M00_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L20
M00_L21:
       mov       rax,rbp
M00_L22:
       jmp       near ptr M00_L10
M00_L23:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L24:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L24
       jmp       near ptr M00_L18
M00_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L46
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L25
       jmp       short M00_L21
M00_L26:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,19535801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,19535801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,19535801F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,19535801FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L28:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L29:
       mov       rax,rbx
       jmp       near ptr M00_L22
M00_L30:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L31:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L32:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L13
M00_L33:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L15
M00_L34:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L15
M00_L35:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L19
M00_L36:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L37:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L07
M00_L38:
       mov       rcx,rsi
       mov       r11,7FFC895D09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L08
M00_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L09
M00_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C4ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L42:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7090]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L09
M00_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L09
M00_L44:
       mov       rax,1D5CA7D7140
       jmp       near ptr M00_L10
M00_L45:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CEC408]
M00_L46:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2148
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,19535800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC897FFFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M02_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
M02_L00:
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       jne       short M02_L03
M02_L01:
       xor       edx,edx
M02_L02:
       mov       rax,rdx
       ret
M02_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       jmp       short M02_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M03_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M03_L01:
       test      rsi,rsi
       je        near ptr M03_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L25
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,19535800A08
       cmp       r13,[rcx]
       je        near ptr M03_L26
M03_L02:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M03_L03
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L27
       mov       rdx,r12
       call      qword ptr [7FFC89D18F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L30
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,19535801F78
       cmp       r12,[rdx]
       je        near ptr M03_L22
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M03_L11
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L11
M03_L04:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M03_L13
       mov       rax,[rsp+40]
       jmp       short M03_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M03_L05:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L06
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L33
M03_L06:
       test      rsi,rsi
       je        near ptr M03_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L34
       mov       ebx,[rsi+8]
M03_L07:
       test      ebx,ebx
       je        near ptr M03_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L38
       cmp       edi,[rsi+8]
       ja        near ptr M03_L38
       cmp       edi,[rbx+8]
       ja        near ptr M03_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L37
       cmp       r8,4000
       ja        near ptr M03_L36
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L35
M03_L08:
       mov       rax,rbx
M03_L09:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L10:
       mov       rax,[rsp+40]
M03_L11:
       cmp       r10d,edi
       jae       near ptr M03_L42
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L28
M03_L12:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M03_L10
M03_L13:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L14
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L29
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D19C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L14:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L16
       vmovups   ymm0,[7FFC89DDB160]
       vbroadcastss ymm1,dword ptr [7FFC89DDB180]
       lea       rax,[rdx-20]
M03_L15:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L15
       vmovd     eax,xmm0
M03_L16:
       cmp       rcx,rdx
       jb        near ptr M03_L23
M03_L17:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10238
       call      qword ptr [7FFC89685920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M03_L18:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L20
       cmp       edi,r15d
       jl        near ptr M03_L24
       xor       esi,esi
M03_L19:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L19
M03_L20:
       mov       rax,rbp
M03_L21:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M03_L23:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L23
       jmp       near ptr M03_L17
M03_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M03_L24
       jmp       near ptr M03_L20
M03_L25:
       mov       rax,rbx
       jmp       near ptr M03_L21
M03_L26:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L02
M03_L27:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L03
M03_L28:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M03_L12
M03_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L14
M03_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L14
M03_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L18
M03_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M03_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L06
M03_L34:
       mov       rcx,rsi
       mov       r11,7FFC895D09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L07
M03_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L08
M03_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C4ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L08
M03_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L08
M03_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7090]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L08
M03_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L08
M03_L40:
       mov       rax,1D5CA7D7140
       jmp       near ptr M03_L09
M03_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CEC408]
M03_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1840
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M04_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M04_L01
       mov       rcx,19535800A08
       cmp       rdi,[rcx]
       je        near ptr M04_L07
M04_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M04_L06
M04_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M04_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M04_L12
       mov       rdi,[rsi+78]
       mov       rcx,19535800A08
       cmp       rdi,[rcx]
       je        near ptr M04_L10
M04_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M04_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M04_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D18F58]
       mov       rbp,rax
M04_L04:
       mov       rax,rbp
M04_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M04_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D24000
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M04_L02
M04_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M04_L08
       jmp       short M04_L09
M04_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D24018
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M04_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M04_L01
M04_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M04_L03
M04_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
M04_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M06_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M06_L02
       cmp       rdx,[r8]
       jne       short M06_L03
M06_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M06_L01:
       call      qword ptr [7FFC89D659B0]
       int       3
M06_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M06_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M06_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8968D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,19535801F78
       cmp       rbp,[rcx]
       je        near ptr M07_L06
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L09
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L10
       test      rbp,rbp
       je        near ptr M07_L10
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L10
       cmp       [rbx+8],r13d
       jl        near ptr M07_L10
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L15
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D19C68]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L13
       mov       rcx,rax
M07_L07:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L08
       cmp       [rdx],rcx
       jne       near ptr M07_L14
M07_L08:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M07_L04
M07_L09:
       mov       rdx,7FFC89D24150
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L10:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L16
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L12
M07_L11:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L10
       jmp       near ptr M07_L03
M07_L12:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L11
M07_L13:
       mov       rdx,7FFC89D24150
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L07
M07_L14:
       mov       rdx,rbx
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       near ptr M07_L08
M07_L15:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 589
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A0C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67FD8]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D6C000]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C4ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,19535800038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M10_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M10_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M10_L03
M10_L01:
       test      r9d,r9d
       je        short M10_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M10_L00
M10_L02:
       mov       rcx,7FFC89DB3354
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89686340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M10_L03:
       cmp       r9d,[r10]
       jne       short M10_L02
       cmp       r11d,1
       jne       short M10_L02
       mov       rcx,7FFC89DB3348
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DB3350
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DB334C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M12_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L00:
       call      qword ptr [7FFC89D67CA8]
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
       jle       short M13_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M13_L03
M13_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M13_L02
M13_L01:
       mov       rcx,7FFC89DA3C40
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M13_L02:
       mov       rcx,19535800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,195358000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DA3C48
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D672E8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M13_L00
M13_L04:
       mov       rcx,7FFC89DA3C44
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DA3C40
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898A5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M13_L05:
       mov       rcx,7FFC89DA3C4C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M13_L01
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
       jne       short M14_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M14_L00:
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
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A0DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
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
       je        short M16_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M16_L06
M16_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFCE92B06F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L04
M16_L01:
       cmp       rdi,4000
       ja        short M16_L00
M16_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L05
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M16_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L01
M16_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L03
M16_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M16_L07
       call      CORINFO_HELP_POLL_GC
M16_L07:
       cmp       rdi,4000
       ja        short M16_L06
       jmp       short M16_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M17_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M17_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M17_L02
       test      r8b,18
       jne       short M17_L01
       test      r8b,4
       je        short M17_L00
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M17_L05
M17_L00:
       test      r8,r8
       je        short M17_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M17_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M17_L05
M17_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M17_L05
M17_L02:
       cmp       r8,40
       ja        short M17_L06
M17_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M17_L09
M17_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M17_L05:
       vzeroupper
       ret
M17_L06:
       cmp       r8,800
       ja        near ptr M17_L12
       cmp       r8,100
       jae       short M17_L10
M17_L07:
       mov       r9,r8
       shr       r9,6
M17_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M17_L08
       and       r8,3F
       cmp       r8,10
       ja        short M17_L03
       jmp       short M17_L04
M17_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M17_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M17_L04
M17_L10:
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
       jmp       short M17_L07
M17_L11:
       cmp       rcx,rdx
       jne       short M17_L12
       cmp       [rdx],dl
       jmp       near ptr M17_L05
M17_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M18_L09
       test      rsi,rsi
       je        near ptr M18_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L00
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
       jne       near ptr M18_L10
M18_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M18_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M18_L07
       sub       edi,eax
       js        near ptr M18_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M18_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M18_L06
       sub       ebp,eax
       js        near ptr M18_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M18_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M18_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M18_L16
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
M18_L01:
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
       jne       short M18_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M18_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M18_L15
M18_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M18_L04:
       cmp       r8,4000
       jbe       short M18_L05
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
M18_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M18_L02
       jmp       near ptr M18_L14
M18_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M18_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L02
M18_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L03
M18_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,15EF6401F78
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L14
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,15EF6401F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D07810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L15
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L16
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L21
       mov       r12,[r13+8]
       mov       rcx,15EF6401F78
       cmp       r12,[rcx]
       jne       near ptr M00_L17
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L20
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89DFC400]
       vbroadcastss ymm1,dword ptr [7FFC89DFC420]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L12
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,15EF6401F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        short M00_L13
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L12
       jmp       near ptr M00_L05
M00_L13:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L13
       jmp       short M00_L10
M00_L14:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L15:
       mov       rax,rbx
       jmp       near ptr M00_L11
M00_L16:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L17:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L19
M00_L18:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L19:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L18
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L20:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1317
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L14
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D07810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L22
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rax,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       [rsp+60],rax
       mov       rcx,rax
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+48],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+48]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+48]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L23
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rax,[rsp+60]
       cmp       [rsi],rax
       jne       near ptr M01_L28
       mov       rcx,rsi
       mov       r8,[rcx+8]
       mov       [rsp+38],r8
       mov       rdx,15EF6401F78
       cmp       r8,[rdx]
       jne       near ptr M01_L24
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L27
M01_L04:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L06
       vmovups   ymm0,[7FFC89DFBAC0]
       vbroadcastss ymm1,dword ptr [7FFC89DFBAE0]
       lea       rdx,[r8-20]
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L20
M01_L07:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,15EF6401F88
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L09:
       mov       rsi,[rsp+40]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L21
       xor       ebp,ebp
M01_L11:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L11
M01_L12:
       mov       rax,r14
M01_L13:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L14:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L15:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L16
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L33
M01_L16:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L34
       mov       ebx,[rsi+8]
M01_L17:
       test      ebx,ebx
       je        near ptr M01_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L38
       cmp       edi,[rsi+8]
       ja        near ptr M01_L38
       cmp       edi,[rbx+8]
       ja        near ptr M01_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L37
       cmp       r8,4000
       ja        near ptr M01_L36
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L35
M01_L18:
       mov       rax,rbx
M01_L19:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L20:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L20
       jmp       near ptr M01_L07
M01_L21:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L42
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L42
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L21
       jmp       near ptr M01_L12
M01_L22:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L23:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
M01_L24:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L26
M01_L25:
       mov       [rsp+58],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+38]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+58]
       mov       rcx,r10
       add       rcx,[rsp+30]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+58]
       add       r10,50
       mov       r8d,[rsp+54]
M01_L26:
       dec       r8d
       mov       [rsp+54],r8d
       test      r8d,r8d
       jne       near ptr M01_L25
       mov       rax,[rsp+30]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L03
M01_L27:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L28:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+20]
       jmp       near ptr M01_L04
M01_L29:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L30
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L31:
       mov       rax,[rsp+40]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+40]
       jmp       near ptr M01_L10
M01_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895F0A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,19F8B277140
       jmp       near ptr M01_L19
M01_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D0C408]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1747
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,15EF6400A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8981FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A2C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87FD8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D8C000]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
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
       call      qword ptr [7FFC89D87CA8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,1C2FD801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L26
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1C2FD800068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L28
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,1C2FD801FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L27
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D19B88
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M00_L02
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L36
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L29
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1C2FD800A08
       cmp       r13,[rcx]
       je        near ptr M00_L30
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L31
       mov       rdx,r12
       call      qword ptr [7FFC89D196B8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L34
       mov       r12,[r13+8]
       mov       rdx,1C2FD801F78
       cmp       r12,[rdx]
       je        near ptr M00_L23
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L12
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L14
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L37
M00_L07:
       test      rsi,rsi
       je        near ptr M00_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L38
       mov       ebx,[rsi+8]
M00_L08:
       test      ebx,ebx
       je        near ptr M00_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L43
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L42
       cmp       edi,[rsi+8]
       ja        near ptr M00_L42
       cmp       edi,[rbx+8]
       ja        near ptr M00_L42
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L41
       cmp       r8,4000
       ja        near ptr M00_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L39
M00_L09:
       mov       rax,rbx
M00_L10:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L11:
       mov       rax,[rsp+40]
M00_L12:
       cmp       r10d,edi
       jae       near ptr M00_L46
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L32
M00_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L11
M00_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L33
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D1A3C8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L17
       vmovups   ymm0,[7FFC89DDC8A0]
       vbroadcastss ymm1,dword ptr [7FFC89DDC8C0]
       lea       rax,[rdx-20]
M00_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L16
       vmovd     eax,xmm0
M00_L17:
       cmp       rcx,rdx
       jb        near ptr M00_L24
M00_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L35
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10998
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L21
       cmp       edi,r15d
       jl        short M00_L25
       xor       esi,esi
M00_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L20
M00_L21:
       mov       rax,rbp
M00_L22:
       jmp       near ptr M00_L10
M00_L23:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L24:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L24
       jmp       near ptr M00_L18
M00_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L46
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L25
       jmp       short M00_L21
M00_L26:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1C2FD801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1C2FD801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1C2FD801F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1C2FD801FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L28:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L29:
       mov       rax,rbx
       jmp       near ptr M00_L22
M00_L30:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L31:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L32:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L13
M00_L33:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L15
M00_L34:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L15
M00_L35:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L19
M00_L36:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L37:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L07
M00_L38:
       mov       rcx,rsi
       mov       r11,7FFC895D09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L08
M00_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L09
M00_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C4F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L42:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L09
M00_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L09
M00_L44:
       mov       rax,20392877140
       jmp       near ptr M00_L10
M00_L45:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CEC408]
M00_L46:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2148
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,1C2FD800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC897FFFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M02_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
M02_L00:
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       jne       short M02_L03
M02_L01:
       xor       edx,edx
M02_L02:
       mov       rax,rdx
       ret
M02_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       jmp       short M02_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M03_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M03_L01:
       test      rsi,rsi
       jne       near ptr M03_L06
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L33
M03_L02:
       test      rsi,rsi
       je        near ptr M03_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L34
       mov       ebx,[rsi+8]
M03_L03:
       test      ebx,ebx
       je        near ptr M03_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L38
       cmp       edi,[rsi+8]
       ja        near ptr M03_L38
       cmp       edi,[rbx+8]
       ja        near ptr M03_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L37
       cmp       r8,4000
       ja        near ptr M03_L36
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L35
M03_L04:
       mov       rax,rbx
M03_L05:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L25
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1C2FD800A08
       cmp       r13,[rcx]
       je        near ptr M03_L26
M03_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M03_L08
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L27
       mov       rdx,r12
       call      qword ptr [7FFC89D196B8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L08:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L30
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,1C2FD801F78
       cmp       r12,[rdx]
       je        near ptr M03_L22
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M03_L11
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L11
M03_L09:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M03_L13
       mov       rax,[rsp+40]
       jmp       short M03_L09
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M03_L10:
       mov       rax,[rsp+40]
M03_L11:
       cmp       r10d,edi
       jae       near ptr M03_L42
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L28
M03_L12:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M03_L10
M03_L13:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L14
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L29
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D1A3C8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L14:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L16
       vmovups   ymm0,[7FFC89DDB6E0]
       vbroadcastss ymm1,dword ptr [7FFC89DDB700]
       lea       rax,[rdx-20]
M03_L15:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L15
       vmovd     eax,xmm0
M03_L16:
       cmp       rcx,rdx
       jb        near ptr M03_L23
M03_L17:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10998
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M03_L18:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L20
       cmp       edi,r15d
       jl        near ptr M03_L24
       xor       esi,esi
M03_L19:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L19
M03_L20:
       mov       rax,rbp
M03_L21:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M03_L23:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L23
       jmp       near ptr M03_L17
M03_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M03_L24
       jmp       near ptr M03_L20
M03_L25:
       mov       rax,rbx
       jmp       near ptr M03_L21
M03_L26:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L07
M03_L27:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L08
M03_L28:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M03_L12
M03_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L14
M03_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L14
M03_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L18
M03_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M03_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L02
M03_L34:
       mov       rcx,rsi
       mov       r11,7FFC895D09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L03
M03_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L04
M03_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C4F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L04
M03_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L04
M03_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L04
M03_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L04
M03_L40:
       mov       rax,20392877140
       jmp       near ptr M03_L05
M03_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CEC408]
M03_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1839
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M04_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M04_L01
       mov       rcx,1C2FD800A08
       cmp       rdi,[rcx]
       je        near ptr M04_L07
M04_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M04_L06
M04_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M04_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M04_L12
       mov       rdi,[rsi+78]
       mov       rcx,1C2FD800A08
       cmp       rdi,[rcx]
       je        near ptr M04_L10
M04_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M04_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M04_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D196B8]
       mov       rbp,rax
M04_L04:
       mov       rax,rbp
M04_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M04_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D24000
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M04_L02
M04_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M04_L08
       jmp       short M04_L09
M04_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D24018
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M04_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M04_L01
M04_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898A5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A0C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M04_L03
M04_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
M04_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M06_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M06_L02
       cmp       rdx,[r8]
       jne       short M06_L03
M06_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M06_L01:
       call      qword ptr [7FFC89D659F8]
       int       3
M06_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M06_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M06_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8968D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,1C2FD801F78
       cmp       rbp,[rcx]
       je        near ptr M07_L06
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L09
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L10
       test      rbp,rbp
       je        near ptr M07_L10
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L10
       cmp       [rbx+8],r13d
       jl        near ptr M07_L10
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L15
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D1A3C8]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L13
       mov       rcx,rax
M07_L07:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L08
       cmp       [rdx],rcx
       jne       near ptr M07_L14
M07_L08:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M07_L04
M07_L09:
       mov       rdx,7FFC89D24150
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L10:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L16
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L12
M07_L11:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L10
       jmp       near ptr M07_L03
M07_L12:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L11
M07_L13:
       mov       rdx,7FFC89D24150
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L07
M07_L14:
       mov       rdx,rbx
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       near ptr M07_L08
M07_L15:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 589
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A0C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67FD8]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D6C000]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C4F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,1C2FD800038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M10_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M10_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M10_L03
M10_L01:
       test      r9d,r9d
       je        short M10_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M10_L00
M10_L02:
       mov       rcx,7FFC89DB44AC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89686340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M10_L03:
       cmp       r9d,[r10]
       jne       short M10_L02
       cmp       r11d,1
       jne       short M10_L02
       mov       rcx,7FFC89DB44A0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DB44A8
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DB44A4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M12_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L00:
       call      qword ptr [7FFC89D67CA8]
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
       jle       short M13_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M13_L03
M13_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M13_L02
M13_L01:
       mov       rcx,7FFC89DA4D28
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M13_L02:
       mov       rcx,1C2FD800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,1C2FD8000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DA4D30
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D672E8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M13_L00
M13_L04:
       mov       rcx,7FFC89DA4D2C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DA4D28
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898A5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M13_L05:
       mov       rcx,7FFC89DA4D34
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M13_L01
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
       jne       short M14_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M14_L00:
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
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A0DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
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
       je        short M16_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M16_L06
M16_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFCE92B06F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L04
M16_L01:
       cmp       rdi,4000
       ja        short M16_L00
M16_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L05
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M16_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L01
M16_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L03
M16_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M16_L07
       call      CORINFO_HELP_POLL_GC
M16_L07:
       cmp       rdi,4000
       ja        short M16_L06
       jmp       short M16_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M17_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M17_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M17_L02
       test      r8b,18
       jne       short M17_L01
       test      r8b,4
       je        short M17_L00
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M17_L05
M17_L00:
       test      r8,r8
       je        short M17_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M17_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M17_L05
M17_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M17_L05
M17_L02:
       cmp       r8,40
       ja        short M17_L06
M17_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M17_L09
M17_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M17_L05:
       vzeroupper
       ret
M17_L06:
       cmp       r8,800
       ja        near ptr M17_L12
       cmp       r8,100
       jae       short M17_L10
M17_L07:
       mov       r9,r8
       shr       r9,6
M17_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M17_L08
       and       r8,3F
       cmp       r8,10
       ja        short M17_L03
       jmp       short M17_L04
M17_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M17_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M17_L04
M17_L10:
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
       jmp       short M17_L07
M17_L11:
       cmp       rcx,rdx
       jne       short M17_L12
       cmp       [rdx],dl
       jmp       near ptr M17_L05
M17_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M18_L09
       test      rsi,rsi
       je        near ptr M18_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L00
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
       jne       near ptr M18_L10
M18_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M18_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M18_L07
       sub       edi,eax
       js        near ptr M18_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M18_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M18_L06
       sub       ebp,eax
       js        near ptr M18_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M18_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M18_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M18_L16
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
M18_L01:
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
       jne       short M18_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M18_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M18_L15
M18_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M18_L04:
       cmp       r8,4000
       jbe       short M18_L05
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
M18_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M18_L02
       jmp       near ptr M18_L14
M18_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M18_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L02
M18_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L03
M18_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,16D31001F78
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L14
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,16D31001F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D07810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L15
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L16
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L21
       mov       r12,[r13+8]
       mov       rcx,16D31001F78
       cmp       r12,[rcx]
       jne       near ptr M00_L17
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L20
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89DFC5C0]
       vbroadcastss ymm1,dword ptr [7FFC89DFC5E0]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jb        near ptr M00_L12
M00_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L06
       mov       rcx,[r13+10]
       mov       rax,16D31001F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L07:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L08:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L10
       cmp       esi,r15d
       jl        short M00_L13
       xor       edi,edi
M00_L09:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L09
M00_L10:
       mov       rax,rbp
M00_L11:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L12
       jmp       near ptr M00_L05
M00_L13:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L13
       jmp       short M00_L10
M00_L14:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L15:
       mov       rax,rbx
       jmp       near ptr M00_L11
M00_L16:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L17:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L19
M00_L18:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L19:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L18
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L20:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L07
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L08
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1317
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       jne       near ptr M01_L06
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L32
M01_L02:
       test      rsi,rsi
       je        near ptr M01_L40
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       ebx,[rsi+8]
M01_L03:
       test      ebx,ebx
       je        near ptr M01_L39
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L37
       cmp       edi,[rsi+8]
       ja        near ptr M01_L37
       cmp       edi,[rbx+8]
       ja        near ptr M01_L37
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L36
       cmp       r8,4000
       ja        near ptr M01_L35
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L34
M01_L04:
       mov       rax,rbx
M01_L05:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D07810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L21
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rax,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       [rsp+60],rax
       mov       rcx,rax
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+48],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+48]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+48]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L22
M01_L07:
       mov       rsi,rax
       mov       r12d,edi
       mov       rax,[rsp+60]
       cmp       [rsi],rax
       jne       near ptr M01_L27
       mov       rcx,rsi
       mov       r8,[rcx+8]
       mov       [rsp+38],r8
       mov       rdx,16D31001F78
       cmp       r8,[rdx]
       jne       near ptr M01_L23
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L08:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L26
M01_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L11
       vmovups   ymm0,[7FFC89DFBA60]
       vbroadcastss ymm1,dword ptr [7FFC89DFBA80]
       lea       rdx,[r8-20]
       nop       word ptr [rax+rax]
M01_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L10
       vmovd     edx,xmm0
M01_L11:
       cmp       rcx,r8
       jb        near ptr M01_L19
M01_L12:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L30
       cmp       qword ptr [rsi+18],0
       jne       short M01_L13
       mov       rcx,[rsi+10]
       mov       rdx,16D31001F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L13:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30238
       call      qword ptr [7FFC896A5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L14:
       mov       rsi,[rsp+40]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L15:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L17
       cmp       edi,r13d
       jl        short M01_L20
       xor       ebp,ebp
M01_L16:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L16
M01_L17:
       mov       rax,r14
M01_L18:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L19:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L19
       jmp       near ptr M01_L12
M01_L20:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L41
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L20
       jmp       short M01_L17
M01_L21:
       mov       rax,rbx
       jmp       short M01_L18
M01_L22:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L07
M01_L23:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+30],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L25
M01_L24:
       mov       [rsp+58],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+38]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+58]
       mov       rcx,r10
       add       rcx,[rsp+30]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+58]
       add       r10,50
       mov       r8d,[rsp+54]
M01_L25:
       dec       r8d
       mov       [rsp+54],r8d
       test      r8d,r8d
       jne       near ptr M01_L24
       mov       rax,[rsp+30]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L08
M01_L26:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L09
M01_L27:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+20]
       jmp       near ptr M01_L09
M01_L28:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L29
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L14
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L14
M01_L30:
       mov       rax,[rsp+40]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+40]
       jmp       near ptr M01_L15
M01_L31:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L32:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L02
M01_L33:
       mov       rcx,rsi
       mov       r11,7FFC895F0A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L03
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,1ADC5F67140
       jmp       near ptr M01_L05
M01_L40:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89D0C408]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1737
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,16D31000A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8981FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A2C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87FD8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D8C000]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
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
       call      qword ptr [7FFC89D87CA8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,26659801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L26
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,26659800068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L28
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,26659801FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L27
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D29F88
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M00_L02
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L36
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L29
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,26659800A08
       cmp       r13,[rcx]
       je        near ptr M00_L30
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L31
       mov       rdx,r12
       call      qword ptr [7FFC89D29AB8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L34
       mov       r12,[r13+8]
       mov       rdx,26659801F78
       cmp       r12,[rdx]
       je        near ptr M00_L25
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L12
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L14
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L37
M00_L07:
       test      rsi,rsi
       je        near ptr M00_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L38
       mov       ebx,[rsi+8]
M00_L08:
       test      ebx,ebx
       je        near ptr M00_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L43
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L42
       cmp       edi,[rsi+8]
       ja        near ptr M00_L42
       cmp       edi,[rbx+8]
       ja        near ptr M00_L42
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L41
       cmp       r8,4000
       ja        near ptr M00_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L39
M00_L09:
       mov       rax,rbx
M00_L10:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L11:
       mov       rax,[rsp+40]
M00_L12:
       cmp       r10d,edi
       jae       near ptr M00_L46
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L32
M00_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L11
M00_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L33
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2A7C8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L17
       vmovups   ymm0,[7FFC89DEC260]
       vbroadcastss ymm1,dword ptr [7FFC89DEC280]
       lea       rax,[rdx-20]
M00_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L16
       vmovd     eax,xmm0
M00_L17:
       cmp       rcx,rdx
       jb        near ptr M00_L23
M00_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L35
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20D98
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L21
       cmp       edi,r15d
       jl        short M00_L24
       xor       esi,esi
M00_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L20
M00_L21:
       mov       rax,rbp
M00_L22:
       jmp       near ptr M00_L10
M00_L23:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L23
       jmp       near ptr M00_L18
M00_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L46
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L24
       jmp       short M00_L21
M00_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L26:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,26659801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,26659801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,26659801F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,26659801FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L28:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L29:
       mov       rax,rbx
       jmp       near ptr M00_L22
M00_L30:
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
       call      qword ptr [7FFC89A1C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L31:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L32:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L13
M00_L33:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L15
M00_L34:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L15
M00_L35:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L19
M00_L36:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L37:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L07
M00_L38:
       mov       rcx,rsi
       mov       r11,7FFC895E09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L08
M00_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L09
M00_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L09
M00_L42:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L09
M00_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L09
M00_L44:
       mov       rax,2A6EE637140
       jmp       near ptr M00_L10
M00_L45:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CFC408]
M00_L46:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2148
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,26659800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8980FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M02_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
M02_L00:
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       jne       short M02_L03
M02_L01:
       xor       edx,edx
M02_L02:
       mov       rax,rdx
       ret
M02_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       test      rax,rax
       je        short M02_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M02_L02
       jmp       short M02_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M03_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M03_L01:
       test      rsi,rsi
       jne       near ptr M03_L06
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L33
M03_L02:
       test      rsi,rsi
       je        near ptr M03_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L34
       mov       ebx,[rsi+8]
M03_L03:
       test      ebx,ebx
       je        near ptr M03_L40
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L39
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L38
       cmp       edi,[rsi+8]
       ja        near ptr M03_L38
       cmp       edi,[rbx+8]
       ja        near ptr M03_L38
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L37
       cmp       r8,4000
       ja        near ptr M03_L36
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L35
M03_L04:
       mov       rax,rbx
M03_L05:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L25
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,26659800A08
       cmp       r13,[rcx]
       je        near ptr M03_L26
M03_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M03_L08
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L27
       mov       rdx,r12
       call      qword ptr [7FFC89D29AB8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L08:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L30
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,26659801F78
       cmp       r12,[rdx]
       je        near ptr M03_L24
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M03_L11
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L11
M03_L09:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M03_L13
       mov       rax,[rsp+40]
       jmp       short M03_L09
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M03_L10:
       mov       rax,[rsp+40]
M03_L11:
       cmp       r10d,edi
       jae       near ptr M03_L42
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L28
M03_L12:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M03_L10
M03_L13:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L14
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L29
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2A7C8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L14:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L16
       vmovups   ymm0,[7FFC89DEADA0]
       vbroadcastss ymm1,dword ptr [7FFC89DEADC0]
       lea       rax,[rdx-20]
M03_L15:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L15
       vmovd     eax,xmm0
M03_L16:
       cmp       rcx,rdx
       jb        near ptr M03_L22
M03_L17:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20D98
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M03_L18:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L20
       cmp       edi,r15d
       jl        short M03_L23
       xor       esi,esi
M03_L19:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L19
M03_L20:
       mov       rax,rbp
M03_L21:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L22:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L22
       jmp       near ptr M03_L17
M03_L23:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M03_L23
       jmp       short M03_L20
M03_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M03_L25:
       mov       rax,rbx
       jmp       near ptr M03_L21
M03_L26:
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
       call      qword ptr [7FFC89A1C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L07
M03_L27:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L08
M03_L28:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M03_L12
M03_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L14
M03_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L14
M03_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L18
M03_L32:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M03_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L02
M03_L34:
       mov       rcx,rsi
       mov       r11,7FFC895E09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L03
M03_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L04
M03_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L04
M03_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L04
M03_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L04
M03_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L04
M03_L40:
       mov       rax,2A6EE637140
       jmp       near ptr M03_L05
M03_L41:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CFC408]
M03_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1832
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M04_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M04_L01
       mov       rcx,26659800A08
       cmp       rdi,[rcx]
       je        near ptr M04_L07
M04_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M04_L06
M04_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M04_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M04_L12
       mov       rdi,[rsi+78]
       mov       rcx,26659800A08
       cmp       rdi,[rcx]
       je        near ptr M04_L10
M04_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M04_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M04_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D29AB8]
       mov       rbp,rax
M04_L04:
       mov       rax,rbp
M04_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M04_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D34000
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M04_L02
M04_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898B5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A1C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M04_L08
       jmp       short M04_L09
M04_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D34018
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M04_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M04_L01
M04_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898B5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A1C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M04_L03
M04_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
M04_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M04_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M06_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M06_L02
       cmp       rdx,[r8]
       jne       short M06_L03
M06_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M06_L01:
       call      qword ptr [7FFC89D759C8]
       int       3
M06_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M06_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M06_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC8969D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,26659801F78
       cmp       rbp,[rcx]
       je        near ptr M07_L06
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L09
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L10
       test      rbp,rbp
       je        near ptr M07_L10
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L10
       cmp       [rbx+8],r13d
       jl        near ptr M07_L10
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L15
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D2A7C8]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L13
       mov       rcx,rax
M07_L07:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L08
       cmp       [rdx],rcx
       jne       near ptr M07_L14
M07_L08:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M07_L04
M07_L09:
       mov       rdx,7FFC89D34150
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L10:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L16
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L12
M07_L11:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L10
       jmp       near ptr M07_L03
M07_L12:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L11
M07_L13:
       mov       rdx,7FFC89D34150
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L07
M07_L14:
       mov       rdx,rbx
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       near ptr M07_L08
M07_L15:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 589
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A1C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D7C000]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D7C018]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,26659800038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M10_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M10_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M10_L03
M10_L01:
       test      r9d,r9d
       je        short M10_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M10_L00
M10_L02:
       mov       rcx,7FFC89DC3984
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89696340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M10_L03:
       cmp       r9d,[r10]
       jne       short M10_L02
       cmp       r11d,1
       jne       short M10_L02
       mov       rcx,7FFC89DC3978
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DC3980
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DC397C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M12_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L00:
       call      qword ptr [7FFC89D77CC0]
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
       jle       short M13_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M13_L03
M13_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M13_L02
M13_L01:
       mov       rcx,7FFC89DB4170
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M13_L02:
       mov       rcx,26659800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,266598000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DB4178
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D77300]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M13_L00
M13_L04:
       mov       rcx,7FFC89DB4174
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DB4170
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898B5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M13_L05:
       mov       rcx,7FFC89DB417C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M13_L01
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
       jne       short M14_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M14_L00:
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
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A1DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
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
       je        short M16_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M16_L06
M16_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFCE92B06F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L04
M16_L01:
       cmp       rdi,4000
       ja        short M16_L00
M16_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L05
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M16_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L01
M16_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L03
M16_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M16_L07
       call      CORINFO_HELP_POLL_GC
M16_L07:
       cmp       rdi,4000
       ja        short M16_L06
       jmp       short M16_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M17_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M17_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M17_L02
       test      r8b,18
       jne       short M17_L01
       test      r8b,4
       je        short M17_L00
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M17_L05
M17_L00:
       test      r8,r8
       je        short M17_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M17_L05
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M17_L05
M17_L01:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M17_L05
M17_L02:
       cmp       r8,40
       ja        short M17_L06
M17_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M17_L09
M17_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M17_L05:
       vzeroupper
       ret
M17_L06:
       cmp       r8,800
       ja        near ptr M17_L12
       cmp       r8,100
       jae       short M17_L10
M17_L07:
       mov       r9,r8
       shr       r9,6
M17_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M17_L08
       and       r8,3F
       cmp       r8,10
       ja        short M17_L03
       jmp       short M17_L04
M17_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M17_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M17_L04
M17_L10:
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
       jmp       short M17_L07
M17_L11:
       cmp       rcx,rdx
       jne       short M17_L12
       cmp       [rdx],dl
       jmp       near ptr M17_L05
M17_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M18_L09
       test      rsi,rsi
       je        near ptr M18_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L00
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
       jne       near ptr M18_L10
M18_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M18_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M18_L07
       sub       edi,eax
       js        near ptr M18_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M18_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M18_L06
       sub       ebp,eax
       js        near ptr M18_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M18_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M18_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M18_L16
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
M18_L01:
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
       jne       short M18_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M18_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M18_L15
M18_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M18_L04:
       cmp       r8,4000
       jbe       short M18_L05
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
M18_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M18_L02
       jmp       near ptr M18_L14
M18_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M18_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L02
M18_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L03
M18_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderWithComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,118
       xor       eax,eax
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqu   ymmword ptr [rsp+0A0],ymm4
       vmovdqu   ymmword ptr [rsp+0C0],ymm4
       vmovdqu   ymmword ptr [rsp+0E0],ymm4
       vmovdqa   xmmword ptr [rsp+100],xmm4
       mov       rbx,[rcx+1B8]
       mov       rsi,[rcx+1B0]
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,167F6801F78
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L14
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rsi
       mov       rcx,167F6801F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CF77E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L15
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+114],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+114]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L16
M00_L00:
       mov       edi,esi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L21
       mov       r12,[r13+8]
       mov       rcx,167F6801F78
       cmp       r12,[rcx]
       jne       near ptr M00_L17
       lea       rcx,[r13+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L20
M00_L02:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L04
       vmovups   ymm0,[7FFC89DEB100]
       vbroadcastss ymm1,dword ptr [7FFC89DEB120]
       lea       rax,[rdx-20]
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L03
       vmovd     eax,xmm0
M00_L04:
       cmp       rcx,rdx
       jae       short M00_L06
M00_L05:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L05
M00_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [r13],rcx
       jne       near ptr M00_L24
       cmp       qword ptr [r13+18],0
       jne       short M00_L07
       mov       rcx,[r13+10]
       mov       rax,167F6801F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L07:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30030
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0B8],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+0B8]
       mov       [r13+18],rcx
M00_L08:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L09:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L11
       cmp       esi,r15d
       jl        short M00_L13
       xor       edi,edi
M00_L10:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L10
M00_L11:
       mov       rax,rbp
M00_L12:
       vzeroupper
       add       rsp,118
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L13:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L25
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L25
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L13
       jmp       short M00_L11
M00_L14:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L15:
       mov       rax,rbx
       jmp       short M00_L12
M00_L16:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L17:
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       mov       r10d,10
       lea       r8d,[rsi+1]
       jmp       short M00_L19
M00_L18:
       mov       [rsp+50],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+68],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+88],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0A8],xmm0
       lea       r8,[rsp+68]
       lea       rdx,[rsp+0C0]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r10,[rsp+50]
       mov       rcx,r10
       add       rcx,[rsp+40]
       cmp       [rcx],cl
       lea       rdx,[rsp+0C0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+50]
       add       r10,50
       mov       r8d,[rsp+4C]
M00_L19:
       dec       r8d
       mov       [rsp+4C],r8d
       test      r8d,r8d
       jne       near ptr M00_L18
       mov       rax,[rsp+40]
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L20:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L21:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L02
M00_L22:
       cmp       byte ptr [r13+28],0
       jne       short M00_L23
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdx,rax
       mov       [rsp+28],rdx
       mov       rcx,rdx
       mov       rdx,r13
       mov       r8,7FFC89CF8888
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L08
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CF88A0
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+30]
       jmp       near ptr M00_L08
M00_L24:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L09
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1305
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M01_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,128
       xor       eax,eax
       mov       [rsp+68],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       vmovdqu   ymmword ptr [rsp+0B0],ymm4
       vmovdqu   ymmword ptr [rsp+0D0],ymm4
       vmovdqu   ymmword ptr [rsp+0F0],ymm4
       vmovdqa   xmmword ptr [rsp+110],xmm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       jne       near ptr M01_L06
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L32
M01_L02:
       test      rsi,rsi
       je        near ptr M01_L40
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       ebx,[rsi+8]
M01_L03:
       test      ebx,ebx
       je        near ptr M01_L39
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L38
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L37
       cmp       edi,[rsi+8]
       ja        near ptr M01_L37
       cmp       edi,[rbx+8]
       ja        near ptr M01_L37
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L36
       cmp       r8,4000
       ja        near ptr M01_L35
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L34
M01_L04:
       mov       rax,rbx
M01_L05:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF77E0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L21
       mov       ebp,edi
       mov       rdx,rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       lea       r15,[r14+10]
       mov       r13d,[r14+8]
       mov       r12,[rsi+78]
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+50],rax
       mov       rdx,[rsi+70]
       movzx     r8d,byte ptr [rsi+90]
       mov       [rsp+124],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+50]
       lea       rcx,[rax+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       r12,[rsp+50]
       mov       ecx,[rsp+124]
       mov       [r12+28],cl
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       rax,r12
       cmp       qword ptr [rsi+68],0
       jne       near ptr M01_L22
M01_L07:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L27
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,167F6801F78
       cmp       rax,[rdx]
       jne       near ptr M01_L23
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L08:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L26
M01_L09:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+48],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L11
       vmovups   ymm0,[7FFC89DEA9C0]
       vbroadcastss ymm1,dword ptr [7FFC89DEA9E0]
       lea       rdx,[r8-20]
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M01_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L10
       vmovd     edx,xmm0
M01_L11:
       cmp       rcx,r8
       jae       short M01_L13
M01_L12:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L12
M01_L13:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L30
       cmp       qword ptr [rsi+18],0
       jne       short M01_L14
       mov       rcx,[rsi+10]
       mov       rdx,167F6801F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L14:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30030
       call      qword ptr [7FFC89695920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L15:
       mov       rsi,[rsp+48]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L16:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L18
       cmp       edi,r13d
       jl        short M01_L20
       xor       ebp,ebp
M01_L17:
       imul      rcx,rbp,14
       add       rcx,r15
       cmp       [rcx],cl
       mov       r12d,[rsi+rbp+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rbp,4
       dec       r13d
       jne       short M01_L17
M01_L18:
       mov       rax,r14
M01_L19:
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L20:
       mov       ecx,ebp
       imul      rcx,50
       add       rcx,r15
       cmp       [rcx],cl
       cmp       ebp,edi
       jae       near ptr M01_L41
       mov       edx,ebp
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L20
       jmp       short M01_L18
M01_L21:
       mov       rax,rbx
       jmp       short M01_L19
M01_L22:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L07
M01_L23:
       mov       edx,r12d
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       mov       r10d,10
       lea       r8d,[rdi+1]
       jmp       near ptr M01_L25
M01_L24:
       mov       [rsp+60],r10
       vmovdqu   ymm0,ymmword ptr [rbx+r10]
       vmovdqu   ymmword ptr [rsp+78],ymm0
       vmovdqu   ymm0,ymmword ptr [rbx+r10+20]
       vmovdqu   ymmword ptr [rsp+98],ymm0
       vmovdqu   xmm0,xmmword ptr [rbx+r10+40]
       vmovdqu   xmmword ptr [rsp+0B8],xmm0
       lea       r8,[rsp+78]
       lea       rdx,[rsp+0D0]
       mov       r9,[rsp+40]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r10,[rsp+60]
       mov       rcx,r10
       add       rcx,[rsp+38]
       cmp       [rcx],cl
       lea       rdx,[rsp+0D0]
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10,[rsp+60]
       add       r10,50
       mov       r8d,[rsp+5C]
M01_L25:
       dec       r8d
       mov       [rsp+5C],r8d
       test      r8d,r8d
       jne       near ptr M01_L24
       mov       rax,[rsp+38]
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L08
M01_L26:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L09
M01_L27:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L09
M01_L28:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L29
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CF8888
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L15
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CF88A0
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L15
M01_L30:
       mov       rax,[rsp+48]
       lea       r9d,[r12-1]
       mov       rcx,rsi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rsi,[rsp+48]
       jmp       near ptr M01_L16
M01_L31:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M01_L32:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L02
M01_L33:
       mov       rcx,rsi
       mov       r11,7FFC895E0A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L03
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6FE8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,1A88B6D7140
       jmp       near ptr M01_L05
M01_L40:
       mov       rcx,rbx
       vzeroupper
       add       rsp,128
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CFC3D8]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1732
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,167F6800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M02_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M02_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M02_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M02_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L01:
       test      edi,edi
       je        short M02_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M02_L00
M02_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8980FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M03_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A1C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D77FA8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D77FC0]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M04_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M04_L01
M04_L00:
       add       rsp,28
       ret
M04_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M04_L00
M04_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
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
       call      qword ptr [7FFC89D77C48]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,2362BC01F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,2362BC00068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L29
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,2362BC01FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D48400
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L06
       xor       esi,esi
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L37
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7720]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L30
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,2362BC00A08
       cmp       r13,[rcx]
       je        near ptr M00_L31
M00_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L32
       mov       rdx,r12
       call      qword ptr [7FFC89D47F30]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L35
       mov       r12,[r13+8]
       mov       rdx,2362BC01F78
       cmp       r12,[rdx]
       je        near ptr M00_L26
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L13
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L15
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L06:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L02
       nop       dword ptr [rax+rax]
M00_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L38
M00_L08:
       test      rsi,rsi
       je        near ptr M00_L46
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L39
       mov       ebx,[rsi+8]
M00_L09:
       test      ebx,ebx
       je        near ptr M00_L45
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L44
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L43
       cmp       edi,[rsi+8]
       ja        near ptr M00_L43
       cmp       edi,[rbx+8]
       ja        near ptr M00_L43
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L42
       cmp       r8,4000
       ja        near ptr M00_L41
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L40
M00_L10:
       mov       rax,rbx
M00_L11:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L12:
       mov       rax,[rsp+40]
M00_L13:
       cmp       r10d,edi
       jae       near ptr M00_L47
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L33
M00_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M00_L12
M00_L15:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L16
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L34
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D48C40]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L16:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L18
       vmovups   ymm0,[7FFC89DF7FC0]
       vbroadcastss ymm1,dword ptr [7FFC89DF7FE0]
       lea       rax,[rdx-20]
M00_L17:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L17
       vmovd     eax,xmm0
M00_L18:
       cmp       rcx,rdx
       jae       short M00_L20
M00_L19:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L19
M00_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L36
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D2F1C0
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L21:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L23
       cmp       edi,r15d
       jl        short M00_L25
       xor       esi,esi
M00_L22:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L47
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L22
M00_L23:
       mov       rax,rbp
M00_L24:
       jmp       near ptr M00_L11
M00_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L47
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L47
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L25
       jmp       short M00_L23
M00_L26:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,2362BC01F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2362BC01F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,2362BC01F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2362BC01FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L24
M00_L31:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L03
M00_L32:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L33:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L14
M00_L34:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L35:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L36:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L21
M00_L37:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M00_L38:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L08
M00_L39:
       mov       rcx,rsi
       mov       r11,7FFC895F09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L40:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L10
M00_L41:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L42:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L43:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6F70]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L10
M00_L44:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L45:
       mov       rax,276C09E7140
       jmp       near ptr M00_L11
M00_L46:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CFC318]
M00_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2155
```
```assembly
; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       mov       rax,[rcx]
       mov       r10d,edx
       rol       r10d,5
       add       r10d,eax
       mov       r9d,r8d
       ror       r9d,5
       add       r10d,r9d
       mov       r9,2362BC00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M01_L00:
       lea       esi,[r11+1]
       movsxd    rsi,esi
       imul      rsi,30
       lea       rsi,[r9+rsi+10]
       mov       edi,[rsi]
       mov       ebp,[rsi+8]
       mov       r14,[rsi+10]
       mov       r15,[rsi+18]
       mov       r13,[rsi+20]
       cmp       r10d,ebp
       jne       short M01_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M01_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M01_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L01:
       test      edi,edi
       je        short M01_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M01_L00
M01_L02:
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC8981FFA8]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointerSlow(System.Object, IntPtr, IntPtr)
; Total bytes of code 205
```
```assembly
; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M02_L00:
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0B8
       xor       eax,eax
       mov       [rsp+48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       mov       rbx,rcx
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L05
       xor       esi,esi
M02_L01:
       test      rsi,rsi
       je        near ptr M02_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M02_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7720]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M02_L26
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,2362BC00A08
       cmp       r13,[rcx]
       je        near ptr M02_L27
M02_L02:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+0B4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0B4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M02_L03
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L28
       mov       rdx,r12
       call      qword ptr [7FFC89D47F30]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M02_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M02_L31
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,2362BC01F78
       cmp       r12,[rdx]
       je        near ptr M02_L25
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M02_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M02_L12
M02_L04:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M02_L14
       mov       rax,[rsp+40]
       jmp       short M02_L04
M02_L05:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L01
       nop       dword ptr [rax]
M02_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L34
M02_L07:
       test      rsi,rsi
       je        near ptr M02_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L35
       mov       ebx,[rsi+8]
M02_L08:
       test      ebx,ebx
       je        near ptr M02_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L40
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M02_L39
       cmp       edi,[rsi+8]
       ja        near ptr M02_L39
       cmp       edi,[rbx+8]
       ja        near ptr M02_L39
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M02_L38
       cmp       r8,4000
       ja        near ptr M02_L37
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M02_L36
M02_L09:
       mov       rax,rbx
M02_L10:
       vzeroupper
       add       rsp,0B8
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
       mov       rax,[rsp+40]
M02_L12:
       cmp       r10d,edi
       jae       near ptr M02_L43
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M02_L29
M02_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M02_L11
M02_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M02_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L30
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D48C40]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M02_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M02_L17
       vmovups   ymm0,[7FFC89DF5760]
       vbroadcastss ymm1,dword ptr [7FFC89DF5780]
       lea       rax,[rdx-20]
M02_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M02_L16
       vmovd     eax,xmm0
M02_L17:
       cmp       rcx,rdx
       jae       short M02_L19
M02_L18:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M02_L18
M02_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M02_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D2F1C0
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       mov       r8,[rsp+38]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+38]
       mov       rcx,[rsp+58]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],esi
       lea       rcx,[rsp+48]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M02_L20:
       xor       esi,esi
       test      r15d,r15d
       jle       short M02_L22
       cmp       edi,r15d
       jl        short M02_L24
       xor       esi,esi
M02_L21:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M02_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M02_L21
M02_L22:
       mov       rax,rbp
M02_L23:
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M02_L43
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M02_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M02_L24
       jmp       short M02_L22
M02_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M02_L26:
       mov       rax,rbx
       jmp       short M02_L23
M02_L27:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M02_L02
M02_L28:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M02_L03
M02_L29:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M02_L13
M02_L30:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L15
M02_L31:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L15
M02_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M02_L20
M02_L33:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M02_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L07
M02_L35:
       mov       rcx,rsi
       mov       r11,7FFC895F08F8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M02_L08
M02_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M02_L09
M02_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L09
M02_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L09
M02_L39:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6F70]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L09
M02_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0900
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M02_L09
M02_L41:
       mov       rax,276C09E7140
       jmp       near ptr M02_L10
M02_L42:
       mov       rcx,rbx
       vzeroupper
       add       rsp,0B8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CFC318]
M02_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1820
```
```assembly
; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
M03_L00:
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+78]
       mov       rbp,[rbx]
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.String
       cmp       [rcx+8],rax
       jne       short M03_L01
       mov       rcx,2362BC00A08
       cmp       rdi,[rcx]
       je        near ptr M03_L07
M03_L01:
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+20]
       test      rcx,rcx
       je        near ptr M03_L06
M03_L02:
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rdx,[rbx+70]
       movzx     r14d,byte ptr [rbx+90]
       lea       rcx,[rbp+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbp+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp+28],r14b
       lea       rcx,[rbp+18]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbp
       mov       rsi,[rbx+68]
       test      rsi,rsi
       je        near ptr M03_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L12
       mov       rdi,[rsi+78]
       mov       rcx,2362BC00A08
       cmp       rdi,[rcx]
       je        near ptr M03_L10
M03_L03:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,[rsi+70]
       movzx     r15d,byte ptr [rsi+90]
       lea       rcx,[r14+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       [r14+28],r15b
       lea       rcx,[r14+18]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbp,r14
       cmp       qword ptr [rsi+68],0
       je        short M03_L04
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L11
       mov       rdx,r14
       call      qword ptr [7FFC89D47F30]
       mov       rbp,rax
M03_L04:
       mov       rax,rbp
M03_L05:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L06:
       mov       rcx,rbp
       mov       rdx,7FFC89D34010
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L02
M03_L07:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       mov       rcx,[rbp+30]
       mov       rcx,[rcx+10]
       mov       rcx,[rcx+28]
       test      rcx,rcx
       je        short M03_L08
       jmp       short M03_L09
M03_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D34028
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M03_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M03_L01
M03_L10:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,rdi
       xor       r8d,r8d
       call      qword ptr [7FFC89A2C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M03_L03
M03_L11:
       mov       rdx,r14
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M03_L04
M03_L12:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       rax,[rsi]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rbp,rax
       jmp       near ptr M03_L04
; Total bytes of code 576
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       ret
; Total bytes of code 5
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       rax,rdx
       jbe       short M05_L01
       lea       rax,[rcx+rdx*8+10]
       mov       rdx,[rcx]
       mov       rdx,[rdx+30]
       test      r8,r8
       je        short M05_L02
       cmp       rdx,[r8]
       jne       short M05_L03
M05_L00:
       mov       rcx,rax
       mov       rdx,r8
       add       rsp,28
       jmp       near ptr 00007FFCE9333B20
M05_L01:
       call      qword ptr [7FFC89D85998]
       int       3
M05_L02:
       xor       ecx,ecx
       mov       [rax],rcx
       add       rsp,28
       ret
M05_L03:
       mov       r10,offset MT_System.Object[]
       cmp       [rcx],r10
       je        short M05_L00
       mov       rcx,rax
       add       rsp,28
       jmp       qword ptr [7FFC896AD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M06_L02
       mov       rax,[rdx]
       cmp       rax,rcx
       je        short M06_L02
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
M06_L00:
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       jne       short M06_L03
M06_L01:
       xor       edx,edx
M06_L02:
       mov       rax,rdx
       ret
M06_L03:
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       test      rax,rax
       je        short M06_L01
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M06_L02
       jmp       short M06_L00
; Total bytes of code 86
```
```assembly
; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M07_L00:
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,80
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       mov       [rsp+70],rax
       mov       [rsp+78],rcx
       mov       rsi,rcx
       mov       rbx,rdx
       mov       edi,r8d
       mov       rbp,[rsi+8]
       mov       rcx,2362BC01F78
       cmp       rbp,[rcx]
       je        near ptr M07_L06
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L09
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       short M07_L03
       test      rbx,rbx
       je        near ptr M07_L10
       test      rbp,rbp
       je        near ptr M07_L10
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L10
       cmp       [rbx+8],r13d
       jl        near ptr M07_L10
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+28]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L03:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L04:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L05
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L15
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D48C40]
M07_L05:
       nop
       vzeroupper
       add       rsp,80
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M07_L06:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L13
       mov       rcx,rax
M07_L07:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L08
       cmp       [rdx],rcx
       jne       near ptr M07_L14
M07_L08:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M07_L04
M07_L09:
       mov       rdx,7FFC89D34160
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L10:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L16
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L12
M07_L11:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L10
       jmp       near ptr M07_L03
M07_L12:
       mov       [rsp+50],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L11
M07_L13:
       mov       rdx,7FFC89D34160
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L07
M07_L14:
       mov       rdx,rbx
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       near ptr M07_L08
M07_L15:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L05
M07_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 589
```
```assembly
; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp+18],rdx
       mov       r8,rdx
       mov       rdx,[rcx]
       mov       eax,[rcx+8]
       cmp       eax,1
       jle       short M08_L00
       mov       [rbp-10],rdx
       mov       [rbp-8],eax
       lea       rcx,[rbp-10]
       or        eax,1
       xor       edx,edx
       lzcnt     edx,eax
       xor       edx,1F
       lea       edx,[rdx*2+2]
       call      qword ptr [7FFC89A2C828]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M08_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87990]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D879A8]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M09_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M09_L00
M09_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,2362BC00038
       mov       rax,[rax]
       add       rax,10
       rorx      rdx,rcx,20
       xor       rdx,rsi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rax]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M10_L00:
       lea       r10d,[rdx+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r9d,[r10]
       and       r9d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M10_L01
       mov       r11,rsi
       xor       r11,[r10+10]
       cmp       r11,1
       jbe       short M10_L03
M10_L01:
       test      r9d,r9d
       je        short M10_L02
       inc       r8d
       add       edx,r8d
       and       edx,[rax+4]
       cmp       r8d,8
       jl        short M10_L00
M10_L02:
       mov       rcx,7FFC89DCAF74
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896A6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M10_L03:
       cmp       r9d,[r10]
       jne       short M10_L02
       cmp       r11d,1
       jne       short M10_L02
       mov       rcx,7FFC89DCAF68
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DCAF70
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DCAF6C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByIdThenLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+20]
       ret
; Total bytes of code 5
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M12_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L00:
       call      qword ptr [7FFC89D87660]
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
       jle       short M13_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M13_L03
M13_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M13_L02
M13_L01:
       mov       rcx,7FFC89DBB298
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M13_L02:
       mov       rcx,2362BC00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,2362BC000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DBB2A0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D86C88]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M13_L00
M13_L04:
       mov       rcx,7FFC89DBB29C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DBB298
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M13_L05:
       mov       rcx,7FFC89DBB2A4
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M13_L01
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
       jne       short M14_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M14_L00:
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
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M15_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M15_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M15_L01
       cmp       [r10],rcx
       je        short M15_L06
M15_L00:
       cmp       [r10+8],rcx
       je        short M15_L06
       cmp       [r10+10],rcx
       je        short M15_L06
       cmp       [r10+18],rcx
       je        short M15_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M15_L04
       test      r8,r8
       je        short M15_L03
M15_L01:
       cmp       [r10],rcx
       je        short M15_L06
M15_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M15_L03
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L02
M15_L03:
       test      dword ptr [rax],500C0000
       je        short M15_L05
       jmp       qword ptr [7FFC89A2DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M15_L04:
       cmp       [r10],rcx
       je        short M15_L06
       jmp       short M15_L00
M15_L05:
       xor       edx,edx
M15_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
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
       je        short M16_L03
       mov       rcx,rbx
       sub       rcx,rsi
       cmp       rcx,rdi
       jb        short M16_L06
M16_L00:
       add       rdi,0FFFFFFFFFFFFC000
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,4000
       call      00007FFCE92B06F0
       add       rbx,4000
       add       rsi,4000
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L04
M16_L01:
       cmp       rdi,4000
       ja        short M16_L00
M16_L02:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M16_L05
M16_L03:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M16_L04:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L01
M16_L05:
       call      CORINFO_HELP_POLL_GC
       jmp       short M16_L03
M16_L06:
       add       rdi,0FFFFFFFFFFFFC000
       lea       rcx,[rbx+rdi]
       lea       rdx,[rsi+rdi]
       mov       r8d,4000
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M16_L07
       call      CORINFO_HELP_POLL_GC
M16_L07:
       cmp       rdi,4000
       ja        short M16_L06
       jmp       short M16_L02
; Total bytes of code 184
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M17_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M17_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M17_L02
       test      r8b,18
       je        short M17_L00
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
       jmp       short M17_L05
M17_L00:
       test      r8b,4
       je        short M17_L01
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M17_L05
M17_L01:
       test      r8,r8
       je        short M17_L05
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M17_L05
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       short M17_L05
M17_L02:
       cmp       r8,40
       ja        short M17_L06
M17_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M17_L09
M17_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M17_L05:
       vzeroupper
       ret
M17_L06:
       cmp       r8,800
       ja        near ptr M17_L12
       cmp       r8,100
       jae       short M17_L10
M17_L07:
       mov       r9,r8
       shr       r9,6
M17_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M17_L08
       and       r8,3F
       cmp       r8,10
       ja        short M17_L03
       jmp       short M17_L04
M17_L09:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M17_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M17_L04
M17_L10:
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
       jmp       short M17_L07
M17_L11:
       cmp       rcx,rdx
       jne       short M17_L12
       cmp       [rdx],dl
       jmp       near ptr M17_L05
M17_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M18_L09
       test      rsi,rsi
       je        near ptr M18_L08
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L00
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
       jne       near ptr M18_L10
M18_L00:
       mov       r14d,[rsp+70]
       test      r14d,r14d
       jl        near ptr M18_L11
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       edi,eax
       jl        near ptr M18_L07
       sub       edi,eax
       js        near ptr M18_L12
       lea       ecx,[rdi+r14]
       cmp       ecx,[rbx+8]
       ja        near ptr M18_L12
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC82D9A390]; Precode of System.Array.GetLowerBound(Int32)
       cmp       ebp,eax
       jl        near ptr M18_L06
       sub       ebp,eax
       js        near ptr M18_L13
       lea       ecx,[r14+rbp]
       cmp       ecx,[rsi+8]
       ja        near ptr M18_L13
       mov       rcx,[rbx]
       cmp       rcx,[rsi]
       je        short M18_L01
       mov       rcx,rbx
       mov       rdx,rsi
       call      qword ptr [7FFC82D9A2B0]; Precode of System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       je        short M18_L01
       cmp       byte ptr [rsp+78],0
       jne       near ptr M18_L16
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
M18_L01:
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
       jne       short M18_L04
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M18_L02:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M18_L15
M18_L03:
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M18_L04:
       cmp       r8,4000
       jbe       short M18_L05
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
M18_L05:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFC82D9A630]
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       je        short M18_L02
       jmp       near ptr M18_L14
M18_L06:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,ebp
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L07:
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       ecx,edi
       mov       edx,eax
       call      qword ptr [7FFC82DB1928]
       int       3
M18_L08:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L09:
       mov       rcx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rcx]
       call      qword ptr [7FFC82D9C210]
       int       3
M18_L10:
       call      qword ptr [7FFC82D93788]
       mov       rbx,rax
       call      qword ptr [7FFC82D9ED60]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D7C0]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L11:
       mov       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rdx,[rdx]
       mov       ecx,r14d
       call      qword ptr [7FFC82DB1910]
       int       3
M18_L12:
       call      qword ptr [7FFC82D93550]
       mov       rdi,rax
       call      qword ptr [7FFC82D9DC18]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rdi
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rdi
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L13:
       call      qword ptr [7FFC82D93550]
       mov       rbp,rax
       call      qword ptr [7FFC82D9DC10]
       mov       rdx,rax
       mov       r8,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       r8,[r8]
       mov       rcx,rbp
       call      qword ptr [7FFC82D9C1C0]
       mov       rcx,rbp
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
M18_L14:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L02
M18_L15:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M18_L03
M18_L16:
       call      qword ptr [7FFC82D93578]
       mov       rbx,rax
       call      qword ptr [7FFC82D9E6E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9C240]
       mov       rcx,rbx
       call      qword ptr [7FFC82D88FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 734
```

